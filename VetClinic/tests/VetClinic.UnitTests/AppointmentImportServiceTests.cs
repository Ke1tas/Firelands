using System.ComponentModel.DataAnnotations;
using VetClinic.Application.Dto;
using VetClinic.Application.Exceptions;
using VetClinic.Application.Services;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Interfaces;

namespace VetClinic.UnitTests;

/// <summary>
/// Тесты правил импорта записей на приём
/// </summary>
public sealed class AppointmentImportServiceTests
{
    /// <summary>
    /// Проверяет повторы внутри потока и среди сохранённых записей
    /// </summary>
    [Fact]
    public async Task ImportAsync_SavesOnlyFirstNewAppointmentForEachImportId()
    {
        var existingId = Guid.NewGuid();
        var newId = Guid.NewGuid();
        var repository = new ImportRepository(existingId);
        var service = new AppointmentImportService(repository, maxBatchSize: 10);

        var result = await service.ImportAsync(
            Stream(CreateDto(existingId), CreateDto(newId), CreateDto(newId, roomNumber: 13)),
            CancellationToken.None);

        Assert.Equal((1, 2), result);
        Assert.Equivalent(new[] { existingId, newId }, repository.RequestedIds, strict: true);
        var appointment = Assert.Single(repository.SavedAppointments);
        Assert.Equal(newId, appointment.ImportId);
        Assert.Equal(12, appointment.RoomNumber);
    }

    /// <summary>
    /// Проверяет, что некорректный повтор отклоняет весь пакет
    /// </summary>
    [Fact]
    public async Task ImportAsync_InvalidDuplicateRejectsWholeBatch()
    {
        var importId = Guid.NewGuid();
        var repository = new ImportRepository();
        var service = new AppointmentImportService(repository, maxBatchSize: 10);

        await Assert.ThrowsAsync<ValidationException>(() => service.ImportAsync(
            Stream(CreateDto(importId), CreateDto(importId, roomNumber: 0)), CancellationToken.None));

        Assert.Empty(repository.RequestedIds);
        Assert.Empty(repository.SavedAppointments);
    }

    /// <summary>
    /// Проверяет, что повторы учитываются при проверке размера пакета
    /// </summary>
    [Fact]
    public async Task ImportAsync_CountsDuplicatesTowardsBatchLimit()
    {
        var dto = CreateDto(Guid.NewGuid());
        var repository = new ImportRepository();
        var service = new AppointmentImportService(repository, maxBatchSize: 1);

        await Assert.ThrowsAsync<AppointmentImportLimitExceededException>(
            () => service.ImportAsync(Stream(dto, dto), CancellationToken.None));

        Assert.Empty(repository.RequestedIds);
        Assert.Empty(repository.SavedAppointments);
    }

    private static AppointmentImportDto CreateDto(Guid id, int roomNumber = 12) => new()
    {
        SourceId = id.ToString("D"),
        DateTime = new DateTime(2026, 12, 16, 10, 0, 0, DateTimeKind.Utc),
        RoomNumber = roomNumber,
        PetId = 1,
        VeterinarianId = 1
    };

    private static IAsyncEnumerable<AppointmentImportDto> Stream(params AppointmentImportDto[] requests) =>
        requests.ToAsyncEnumerable();

    private sealed class ImportRepository(params Guid[] existingIds) : IAppointmentImportRepository
    {
        public Guid[] RequestedIds { get; private set; } = [];
        public List<Appointment> SavedAppointments { get; } = [];

        public Task<Appointment[]> GetRecentImportsAsync(int limit, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<int[]> GetPetIdsAsync(CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<int[]> GetVeterinarianIdsAsync(CancellationToken cancellationToken) => throw new NotSupportedException();

        public Task<Guid[]> GetExistingImportIdsAsync(Guid[] importIds, CancellationToken cancellationToken)
        {
            RequestedIds = importIds;
            return Task.FromResult(existingIds);
        }

        public Task AddRangeAsync(IReadOnlyCollection<Appointment> appointments, CancellationToken cancellationToken)
        {
            SavedAppointments.AddRange(appointments);
            return Task.CompletedTask;
        }
    }
}
