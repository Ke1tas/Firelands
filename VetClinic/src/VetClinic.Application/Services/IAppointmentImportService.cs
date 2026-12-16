using VetClinic.Application.Dto;

namespace VetClinic.Application.Services;

/// <summary>
/// Сервис импорта сгенерированных записей на приём
/// </summary>
public interface IAppointmentImportService
{
    /// <summary>
    /// Возвращает идентификаторы питомцев и ветеринаров для генерации приёмов
    /// </summary>
    public Task<(int[] PetIds, int[] VeterinarianIds)> GetReferencesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Проверяет пакет и сохраняет новые записи на приём
    /// </summary>
    /// <param name="requests">Поток данных записей на приём</param>
    /// <param name="cancellationToken">Токен отмены импорта</param>
    /// <returns>Количество сохранённых записей и пропущенных повторов</returns>
    public Task<(int InsertedCount, int DuplicateCount)> ImportAsync(
        IAsyncEnumerable<AppointmentImportDto> requests, CancellationToken cancellationToken);
}
