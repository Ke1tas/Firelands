using System.ComponentModel.DataAnnotations;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Enums;

namespace VetClinic.Application.Dto;

/// <summary>
/// DTO породы
/// </summary>
public class BreedDto
{
    /// <summary>
    /// Идентификатор породы
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название породы
    /// </summary>
    [StringLength(Breed.MaxNameLength)]
    public required string Name { get; set; }

    /// <summary>
    /// Вид животного
    /// </summary>
    public AnimalSpecies Species { get; set; }
}
