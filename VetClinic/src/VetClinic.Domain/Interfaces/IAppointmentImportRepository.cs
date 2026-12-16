using VetClinic.Domain.Entities;

namespace VetClinic.Domain.Interfaces;

/// <summary>
/// Доступ к данным для импорта записей на приём
/// </summary>
public interface IAppointmentImportRepository
{
    /// <summary>
    /// Возвращает идентификаторы питомцев
    /// </summary>
    public Task<int[]> GetPetIdsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает идентификаторы ветеринаров
    /// </summary>
    public Task<int[]> GetVeterinarianIdsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Возвращает идентификаторы импорта, которые уже есть в хранилище
    /// </summary>
    public Task<Guid[]> GetExistingImportIdsAsync(Guid[] importIds, CancellationToken cancellationToken);

    /// <summary>
    /// Сохраняет новые записи на приём одной операцией
    /// </summary>
    public Task AddRangeAsync(IReadOnlyCollection<Appointment> appointments, CancellationToken cancellationToken);
}
