using System.ComponentModel.DataAnnotations;

namespace VetClinic.Client;

/// <summary>
/// Данные приёма для отображения в расписании
/// </summary>
/// <param name="Id">Идентификатор приёма</param>
/// <param name="DateTime">Дата и время приёма</param>
/// <param name="RoomNumber">Номер кабинета</param>
/// <param name="IsFollowUp">Признак повторного приёма</param>
/// <param name="PetId">Идентификатор питомца</param>
/// <param name="PetName">Кличка питомца</param>
/// <param name="VeterinarianId">Идентификатор ветеринара</param>
/// <param name="VeterinarianName">ФИО ветеринара</param>
/// <param name="IsImported">Признак импорта записи через gRPC</param>
public sealed record AppointmentRow(
    int Id,
    DateTime DateTime,
    int RoomNumber,
    bool IsFollowUp,
    int PetId,
    string? PetName,
    int VeterinarianId,
    string? VeterinarianName,
    bool IsImported);

/// <summary>
/// Данные питомца для справочника и формы приёма
/// </summary>
/// <param name="Id">Идентификатор питомца</param>
/// <param name="Name">Кличка питомца</param>
/// <param name="Species">Код вида животного</param>
/// <param name="BreedName">Название породы</param>
/// <param name="OwnerName">ФИО владельца</param>
public sealed record PetSummary(int Id, string Name, int Species, string? BreedName, string? OwnerName);

/// <summary>
/// Данные ветеринара для справочника и формы приёма
/// </summary>
/// <param name="Id">Идентификатор ветеринара</param>
/// <param name="FullName">ФИО ветеринара</param>
/// <param name="SpecializationName">Название специализации</param>
/// <param name="ExperienceYears">Стаж работы в годах</param>
public sealed record VeterinarianSummary(int Id, string FullName, string? SpecializationName, int ExperienceYears);

/// <summary>
/// Данные породы для выбора в аналитическом запросе
/// </summary>
/// <param name="Id">Идентификатор породы</param>
/// <param name="Name">Название породы</param>
public sealed record BreedSummary(int Id, string Name);

/// <summary>
/// Данные владельца для отчёта о количестве питомцев
/// </summary>
/// <param name="FullName">ФИО владельца</param>
/// <param name="PetsCount">Количество питомцев</param>
public sealed record OwnerSummary(string FullName, int PetsCount);

/// <summary>
/// Названия видов животных для справочников и аналитики
/// </summary>
internal static class AnimalSpeciesNames
{
    /// <summary>
    /// Названия видов животных по кодам из Web API
    /// </summary>
    public static IReadOnlyDictionary<int, string> All { get; } = new Dictionary<int, string>
    {
        [1] = "Кошка",
        [2] = "Собака",
        [3] = "Птица",
        [4] = "Грызун",
        [5] = "Рептилия"
    };
}

/// <summary>
/// Данные формы создания и редактирования приёма
/// </summary>
public sealed class AppointmentForm
{
    /// <summary>
    /// Дата и время приёма
    /// </summary>
    [Required(ErrorMessage = "Укажите дату и время приёма.")]
    public DateTime? DateTime { get; set; }

    /// <summary>
    /// Номер кабинета
    /// </summary>
    [Range(1, 1000, ErrorMessage = "Номер кабинета должен быть от 1 до 1000.")]
    public int RoomNumber { get; set; }

    /// <summary>
    /// Признак повторного приёма
    /// </summary>
    public bool IsFollowUp { get; set; }

    /// <summary>
    /// Идентификатор выбранного питомца
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите питомца.")]
    public int PetId { get; set; }

    /// <summary>
    /// Идентификатор выбранного ветеринара
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите ветеринара.")]
    public int VeterinarianId { get; set; }
}
