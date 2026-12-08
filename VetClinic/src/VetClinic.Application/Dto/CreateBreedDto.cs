using System.ComponentModel.DataAnnotations;
using VetClinic.Domain.Entities;
using VetClinic.Domain.Enums;

namespace VetClinic.Application.Dto;

/// <summary>
/// Данные для создания или обновления породы
/// </summary>
public class CreateBreedDto
{
    /// <summary>
    /// Название породы
    /// </summary>
    [Required]
    [StringLength(Breed.MaxNameLength, MinimumLength = 1)]
    public required string Name { get; set; }

    /// <summary>
    /// Вид животного
    /// </summary>
    [Required]
    public AnimalSpecies? Species { get; set; }
}
