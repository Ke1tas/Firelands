namespace VetClinic.Generator;

/// <summary>
/// Настройки пакетной генерации приёмов из раздела Generation
/// </summary>
public sealed class GenerationOptions
{
    /// <summary>
    /// Количество приёмов, которые генератор создаёт за один цикл
    /// </summary>
    public int BatchSize { get; set; }

    /// <summary>
    /// Интервал между циклами в секундах
    /// </summary>
    public int IntervalSeconds { get; set; }
}
