using System.ComponentModel.DataAnnotations;
using VetClinic.Domain.Entities;

namespace VetClinic.Application.Dto;

/// <summary>
/// DTO ветеринара
/// </summary>
public class VeterinarianDto
{
    /// <summary>
    /// Идентификатор врача
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Номер паспорта врача
    /// </summary>
    [StringLength(Veterinarian.MaxPassportNumberLength)]
    public required string PassportNumber { get; set; }

    /// <summary>
    /// ФИО врача
    /// </summary>
    [StringLength(Veterinarian.MaxFullNameLength)]
    public required string FullName { get; set; }

    /// <summary>
    /// Год рождения
    /// </summary>
    public int BirthYear { get; set; }

    /// <summary>
    /// Стаж работы в годах
    /// </summary>
    public int ExperienceYears { get; set; }

    /// <summary>
    /// Идентификатор специализации
    /// </summary>
    public int SpecializationId { get; set; }

    /// <summary>
    /// Название специализации
    /// </summary>
    [StringLength(Specialization.MaxNameLength)]
    public string? SpecializationName { get; set; }
}
