namespace VetClinic.Domain.Exceptions;

/// <summary>
/// Ошибка сохранения приёма для отсутствующего питомца или ветеринара
/// </summary>
/// <param name="innerException">Исходная ошибка хранилища</param>
public sealed class AppointmentReferencesNotFoundException(Exception innerException)
    : Exception("Питомец или ветеринар из пакета не найден", innerException);
