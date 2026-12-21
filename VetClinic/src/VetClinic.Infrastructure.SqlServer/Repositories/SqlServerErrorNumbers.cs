namespace VetClinic.Infrastructure.SqlServer.Repositories;

/// <summary>
/// Коды ошибок ограничений SQL Server
/// </summary>
internal static class SqlServerErrorNumbers
{
    internal const int ConstraintViolation = 547;
    internal const int UniqueIndexViolation = 2601;
    internal const int UniqueConstraintViolation = 2627;
}
