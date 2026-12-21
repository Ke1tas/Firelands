namespace VetClinic.Application.Dto;

/// <summary>
/// Данные записи на приём, полученной от генератора
/// </summary>
public sealed class AppointmentImportDto : CreateAppointmentDto
{
    /// <summary>
    /// Исходный идентификатор записи для проверки повторов
    /// </summary>
    public required string SourceId { get; init; }

    /// <summary>
    /// Признак того, что переданную дату не удалось преобразовать
    /// </summary>
    public bool HasInvalidDateTime { get; init; }
}
