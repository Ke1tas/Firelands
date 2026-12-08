using System.ComponentModel.DataAnnotations;
using VetClinic.Domain.Entities;

namespace VetClinic.Application.Dto;

/// <summary>
/// DTO владельца
/// </summary>
public class OwnerDto
{
    /// <summary>
    /// Идентификатор владельца
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ФИО владельца
    /// </summary>
    [StringLength(Owner.MaxFullNameLength)]
    public required string FullName { get; set; }

    /// <summary>
    /// Номер телефона
    /// </summary>
    [StringLength(Owner.MaxPhoneLength)]
    public required string Phone { get; set; }

    /// <summary>
    /// Адрес проживания
    /// </summary>
    [StringLength(Owner.MaxAddressLength)]
    public string? Address { get; set; }

    /// <summary>
    /// Количество зарегистрированных питомцев
    /// </summary>
    public int PetsCount { get; set; }
}
