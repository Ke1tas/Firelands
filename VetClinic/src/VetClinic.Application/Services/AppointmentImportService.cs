using System.ComponentModel.DataAnnotations;
using VetClinic.Application.Dto;
using VetClinic.Application.Exceptions;
using VetClinic.Application.Mapping;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Application.Services;

/// <summary>
/// Проверяет и импортирует сгенерированные записи на приём
/// </summary>
/// <param name="repository">Репозиторий импорта записей на приём</param>
/// <param name="maxBatchSize">Максимальное количество входящих записей в пакете</param>
public sealed class AppointmentImportService(IAppointmentImportRepository repository, int maxBatchSize)
    : IAppointmentImportService
{
    private const int RecentImportLimit = 20;

    /// <inheritdoc />
    public async Task<AppointmentDto[]> GetRecentImportsAsync(CancellationToken cancellationToken)
    {
        var appointments = await repository.GetRecentImportsAsync(RecentImportLimit, cancellationToken);
        return appointments.Select(appointment => appointment.ToDto()).ToArray();
    }

    /// <inheritdoc />
    public async Task<(int[] PetIds, int[] VeterinarianIds)> GetReferencesAsync(CancellationToken cancellationToken)
    {
        var petIds = await repository.GetPetIdsAsync(cancellationToken);
        var veterinarianIds = await repository.GetVeterinarianIdsAsync(cancellationToken);
        return (petIds, veterinarianIds);
    }

    /// <inheritdoc />
    public async Task<(int InsertedCount, int DuplicateCount)> ImportAsync(
        IAsyncEnumerable<AppointmentImportDto> requests, CancellationToken cancellationToken)
    {
        var appointments = new Dictionary<Guid, Appointment>();
        var received = 0;

        await foreach (var dto in requests.WithCancellation(cancellationToken))
        {
            if (++received > maxBatchSize)
            {
                throw new AppointmentImportLimitExceededException();
            }

            var (importId, appointment) = CreateAppointment(dto);
            appointments.TryAdd(importId, appointment);
        }

        var savedIds = await repository.GetExistingImportIdsAsync(appointments.Keys.ToArray(), cancellationToken);
        foreach (var id in savedIds)
        {
            appointments.Remove(id);
        }

        await repository.AddRangeAsync(appointments.Values, cancellationToken);
        return (appointments.Count, received - appointments.Count);
    }

    private static (Guid ImportId, Appointment Appointment) CreateAppointment(AppointmentImportDto dto)
    {
        if (!Guid.TryParseExact(dto.SourceId, "D", out var importId) || importId == Guid.Empty)
        {
            throw new ValidationException("Для записи требуется непустой идентификатор UUID");
        }

        if (dto.HasInvalidDateTime)
        {
            throw new ValidationException("Некорректная дата приёма");
        }

        var validationErrors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(dto, new ValidationContext(dto), validationErrors, validateAllProperties: true))
        {
            throw new ValidationException(string.Join(", ", validationErrors.Select(error => error.ErrorMessage)));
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
