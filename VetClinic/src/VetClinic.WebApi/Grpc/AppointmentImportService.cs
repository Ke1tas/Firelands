using System.ComponentModel.DataAnnotations;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VetClinic.Application.Dto;
using VetClinic.Contracts;
using VetClinic.Domain.Entities;
using VetClinic.Infrastructure.SqlServer;

namespace VetClinic.WebApi.Grpc;

/// <summary>
/// Сервис gRPC для приёма сгенерированных записей и сохранения их в SQL Server
/// </summary>
/// <param name="db">Контекст базы данных ветеринарной клиники</param>
public sealed class AppointmentImportService(VetClinicDbContext db) : AppointmentImport.AppointmentImportBase
{
    private const int ForeignKeyViolation = 547;
    private const int UniqueIndexViolation = 2601;
    private const int UniqueConstraintViolation = 2627;

    /// <summary>
    /// Возвращает идентификаторы питомцев и ветеринаров для генерации приёмов
    /// </summary>
    /// <param name="request">Пустой запрос без параметров</param>
    /// <param name="context">Контекст вызова gRPC</param>
    /// <returns>Списки идентификаторов питомцев и ветеринаров</returns>
    public override async Task<AppointmentReferences> GetReferences(Empty request, ServerCallContext context)
    {
        var references = new AppointmentReferences();
        references.PetIds.AddRange(await db.Pets.Select(pet => pet.Id).ToListAsync(context.CancellationToken));
        references.VeterinarianIds.AddRange(await db.Veterinarians.Select(vet => vet.Id).ToListAsync(context.CancellationToken));
        return references;
    }

    /// <summary>
    /// Читает пакет из клиентского потока и сохраняет новые приёмы после проверки всего пакета
    /// </summary>
    /// <param name="requestStream">Поток записей на приём</param>
    /// <param name="context">Контекст вызова gRPC</param>
    /// <returns>Количество сохранённых записей и пропущенных повторов</returns>
    public override async Task<ImportResult> Import(
        IAsyncStreamReader<AppointmentContract> requestStream, ServerCallContext context)
    {
        var appointments = new Dictionary<Guid, Appointment>();
        var received = 0;

        await foreach (var contract in requestStream.ReadAllAsync(context.CancellationToken))
        {
            if (++received > AppointmentImportLimits.MaxBatchSize)
            {
                throw new RpcException(new Status(StatusCode.ResourceExhausted, "Превышен размер пакета"));
            }

            var (importId, appointment) = MapAppointment(contract);
            appointments.TryAdd(importId, appointment);
        }

        var importIds = appointments.Keys.ToArray();
        var savedIds = await db.Appointments
            .Where(a => a.ImportId.HasValue && importIds.Contains(a.ImportId.Value))
            .Select(a => a.ImportId!.Value)
            .ToListAsync(context.CancellationToken);

        foreach (var id in savedIds)
        {
            appointments.Remove(id);
        }

        db.Appointments.AddRange(appointments.Values);

        try
        {
            await db.SaveChangesAsync(context.CancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: ForeignKeyViolation })
        {
            throw new RpcException(new Status(StatusCode.FailedPrecondition, "Питомец или ветеринар из пакета не найден"));
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: UniqueIndexViolation or UniqueConstraintViolation })
        {
            throw new RpcException(new Status(StatusCode.Aborted, "Пакет пересёкся с параллельным импортом. Повторите отправку"));
        }

        return new ImportResult
        {
            InsertedCount = appointments.Count,
            DuplicateCount = received - appointments.Count
        };
    }

    private static (Guid ImportId, Appointment Appointment) MapAppointment(AppointmentContract contract)
    {
        if (!Guid.TryParseExact(contract.SourceId, "D", out var importId) || importId == Guid.Empty)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Для записи требуется непустой идентификатор UUID"));
        }

        DateTime? startsAt;
        try
        {
            startsAt = contract.StartsAt?.ToDateTime();
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректная дата приёма"));
        }

        var dto = new CreateAppointmentDto
        {
            DateTime = startsAt,
            RoomNumber = contract.RoomNumber,
            IsFollowUp = contract.IsFollowUp,
            PetId = contract.PetId,
            VeterinarianId = contract.VeterinarianId
        };

        var validationErrors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(dto, new ValidationContext(dto), validationErrors, validateAllProperties: true))
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument,
                string.Join(", ", validationErrors.Select(error => error.ErrorMessage))));
        }

        return (importId, new Appointment
        {
            ImportId = importId,
            DateTime = dto.DateTime!.Value,
            RoomNumber = dto.RoomNumber,
            IsFollowUp = dto.IsFollowUp,
            PetId = dto.PetId,
            VeterinarianId = dto.VeterinarianId
        });
    }
}
