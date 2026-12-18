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
public sealed record AppointmentRow(
    int Id,
    DateTime DateTime,
    int RoomNumber,
    bool IsFollowUp,
    int PetId,
    string? PetName,
    int VeterinarianId,
    string? VeterinarianName);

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
