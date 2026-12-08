namespace VetClinic.Domain.Exceptions;

public sealed class DuplicateEntityException(Exception innerException)
    : Exception("Запись с таким уникальным значением уже существует.", innerException);
