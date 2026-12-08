using System.ComponentModel.DataAnnotations;
using VetClinic.Domain.Entities;

namespace VetClinic.Application.Dto;

/// <summary>
/// Данные для создания владельца
/// </summary>
public class CreateOwnerDto
{
    /// <summary>
    /// ФИО владельца
    /// </summary>
    [StringLength(Owner.MaxFullNameLength, MinimumLength = 1)]
    public required string FullName { get; set; }

    /// <summary>
    /// Номер телефона
    /// </summary>
    [StringLength(Owner.MaxPhoneLength, MinimumLength = 1)]
    public required string Phone { get; set; }

    /// <summary>
    /// Адрес проживания
    /// </summary>
    [StringLength(Owner.MaxAddressLength)]
    public string? Address { get; set; }
}
