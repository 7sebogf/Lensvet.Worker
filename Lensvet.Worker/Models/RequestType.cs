using System.ComponentModel.DataAnnotations;

namespace Lensvet.Worker.Models;

public class RequestType
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public int DefaultPriority { get; set; } = 3;

    public int? AverageDurationHours { get; set; }

    public bool RequiresVehicle { get; set; } = false;

    public int? RequiresSpecializationId { get; set; }

    public bool IsEmergency { get; set; } = false;

    public string ColorCode { get; set; } = "#007bff";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}