using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;

namespace Lensvet.Worker.Models;

public class Employee
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string PersonnelNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(50)]
    public string? MiddleName { get; set; }

    [Required]
    [StringLength(100)]
    public string Position { get; set; } = string.Empty;

    public int? SpecializationId { get; set; }

    public int RoleId { get; set; }

    [Required]
    [StringLength(20)]
    public string PhoneNumber { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Email { get; set; }

    public DateTime HireDate { get; set; }

    public DateTime? BirthDate { get; set; }

    public bool IsAvailable { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Свойство только для чтения - нельзя присваивать значение
    public string FullName => $"{LastName} {FirstName} {(MiddleName ?? "")}".Trim();

    public string ShortName => $"{LastName} {FirstName?[0]}.";

    [ForeignKey("SpecializationId")]
    public virtual Specialization? Specialization { get; set; }

    [ForeignKey("RoleId")]
    public virtual Role? Role { get; set; }
}