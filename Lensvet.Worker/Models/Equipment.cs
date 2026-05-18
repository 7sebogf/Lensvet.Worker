using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lensvet.Worker.Models;

public class Equipment
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string EquipmentNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string EquipmentType { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string LocationAddress { get; set; } = string.Empty;

    public int DistrictId { get; set; }

    public string Status { get; set; } = "Working";

    public DateTime? InstalledDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [ForeignKey("DistrictId")]
    public virtual District? District { get; set; }
}