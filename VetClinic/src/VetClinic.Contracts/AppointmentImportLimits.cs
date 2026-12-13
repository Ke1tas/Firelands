namespace VetClinic.Contracts;

/// <summary>
/// Общие ограничения генератора и сервера при импорте приёмов
/// </summary>
public static class AppointmentImportLimits
{
    /// <summary>
    /// Максимальное число записей, принимаемых за один вызов gRPC
    /// </summary>
    public const int MaxBatchSize = 100;
}
