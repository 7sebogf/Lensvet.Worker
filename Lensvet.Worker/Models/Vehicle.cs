using System.ComponentModel.DataAnnotations;

namespace Lensvet.Worker.Models;

public class Vehicle
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(15)]
    public string LicensePlate { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Brand { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Model { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string VehicleType { get; set; } = string.Empty;

    public int? Year { get; set; }

    public int Mileage { get; set; } = 0;

    public bool IsAvailable { get; set; } = true;

    public bool IsActive { get; set; } = true;

    public DateTime? LastMaintenanceDate { get; set; }

    public DateTime? NextMaintenanceDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}