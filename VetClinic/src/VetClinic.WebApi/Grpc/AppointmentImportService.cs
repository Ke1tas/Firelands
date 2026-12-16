using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using VetClinic.Application.Dto;
using VetClinic.Application.Exceptions;
using VetClinic.Application.Services;
using VetClinic.Contracts;
using VetClinic.Domain.Exceptions;

namespace VetClinic.WebApi.Grpc;

/// <summary>
/// Адаптер gRPC для импорта записей на приём
/// </summary>
/// <param name="service">Сервис импорта записей на приём</param>
public sealed class AppointmentImportService(IAppointmentImportService service) : AppointmentImport.AppointmentImportBase
{
    /// <summary>
    /// Возвращает идентификаторы питомцев и ветеринаров для генерации приёмов
    /// </summary>
    /// <param name="request">Пустой запрос без параметров</param>
    /// <param name="context">Контекст вызова gRPC</param>
    /// <returns>Списки идентификаторов питомцев и ветеринаров</returns>
    public override async Task<AppointmentReferences> GetReferences(Empty request, ServerCallContext context)
    {
        var (petIds, veterinarianIds) = await service.GetReferencesAsync(context.CancellationToken);
        var references = new AppointmentReferences();
        references.PetIds.AddRange(petIds);
        references.VeterinarianIds.AddRange(veterinarianIds);
        return references;
    }

    /// <summary>
    /// Передаёт клиентский поток сервису импорта и возвращает результат
    /// </summary>
    /// <param name="requestStream">Поток записей на приём</param>
    /// <param name="context">Контекст вызова gRPC</param>
    /// <returns>Количество сохранённых записей и пропущенных повторов</returns>
    public override async Task<ImportResult> Import(
        IAsyncStreamReader<AppointmentContract> requestStream, ServerCallContext context)
    {
        try
        {
            var (insertedCount, duplicateCount) = await service.ImportAsync(
                ReadAppointments(requestStream), context.CancellationToken);

            return new ImportResult
            {
                InsertedCount = insertedCount,
                DuplicateCount = duplicateCount
            };
        }
        catch (AppointmentImportLimitExceededException ex)
        {
            throw new RpcException(new Status(StatusCode.ResourceExhausted, ex.Message));
        }
        catch (ValidationException ex)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, ex.Message));
        }
        catch (AppointmentReferencesNotFoundException ex)
        {
            throw new RpcException(new Status(StatusCode.FailedPrecondition, ex.Message));
        }
        catch (DuplicateEntityException)
        {
            throw new RpcException(new Status(StatusCode.Aborted, "Пакет пересёкся с параллельным импортом. Повторите отправку"));
        }
    }

    private static async IAsyncEnumerable<AppointmentImportDto> ReadAppointments(
        IAsyncStreamReader<AppointmentContract> requestStream,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await foreach (var contract in requestStream.ReadAllAsync(cancellationToken))
        {
            DateTime? startsAt = null;
            var hasInvalidDateTime = false;
            try
            {
                startsAt = contract.StartsAt?.ToDateTime();
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
            {
                hasInvalidDateTime = true;
            }

            yield return new AppointmentImportDto
            {
                SourceId = contract.SourceId,
                DateTime = startsAt,
                HasInvalidDateTime = hasInvalidDateTime,
                RoomNumber = contract.RoomNumber,
                IsFollowUp = contract.IsFollowUp,
                PetId = contract.PetId,
                VeterinarianId = contract.VeterinarianId
            };
        }
    }
}
