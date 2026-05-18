using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lensvet.Worker.Models;

public class RepairRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string RequestNumber { get; set; } = string.Empty;

    public int RequestTypeId { get; set; }
    public int DistrictId { get; set; }
    public int? EquipmentId { get; set; }

    [Required]
    [StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public int PriorityLevel { get; set; }

    public string? ReporterName { get; set; }

    [StringLength(20)]
    public string? ReporterPhone { get; set; }

    public int StatusId { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime? RequiredCompletionDate { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }

    public int CreatedByDispatcherId { get; set; }
    public int? AssignedToEmployeeId { get; set; }
    public int? AssignedVehicleId { get; set; }

    [StringLength(1000)]
    public string? CompletionReport { get; set; }

    public int? Rating { get; set; }

    public int? ResponseTimeMinutes { get; set; }
    public int? CompletionTimeMinutes { get; set; }

    // Навигационные свойства
    [ForeignKey("RequestTypeId")]
    public virtual RequestType? RequestType { get; set; }

    [ForeignKey("DistrictId")]
    public virtual District? District { get; set; }

    [ForeignKey("StatusId")]
    public virtual RequestStatus? Status { get; set; }

    [ForeignKey("AssignedToEmployeeId")]
    public virtual Employee? AssignedEmployee { get; set; }
}