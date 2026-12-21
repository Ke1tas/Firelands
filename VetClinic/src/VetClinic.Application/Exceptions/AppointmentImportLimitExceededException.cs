namespace VetClinic.Application.Exceptions;

/// <summary>
/// Ошибка превышения допустимого размера пакета импорта
/// </summary>
public sealed class AppointmentImportLimitExceededException() : Exception("Превышен размер пакета");
