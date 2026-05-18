using System.ComponentModel.DataAnnotations;

namespace Lensvet.Worker.Models;

public class RequestStatus
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(30)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string DisplayName { get; set; } = string.Empty;

    [Required]
    [StringLength(10)]
    public string ColorCode { get; set; } = string.Empty;

    public bool IsFinal { get; set; } = false;

    public int OrderIndex { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}