using System.ComponentModel.DataAnnotations;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Enums;

namespace VetClinic.Application.Dto;

/// <summary>
/// DTO специализации
/// </summary>
public class SpecializationDto
{
    /// <summary>
    /// Идентификатор специализации
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название специализации
    /// </summary>
    [StringLength(Specialization.MaxNameLength)]
    public required string Name { get; set; }

    /// <summary>
    /// Профильный вид животных
    /// </summary>
    public AnimalSpecies TargetSpecies { get; set; }
}
