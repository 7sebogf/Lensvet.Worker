using System.ComponentModel.DataAnnotations;

namespace Lensvet.Worker.Models;

public class Role
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }

    public int Priority { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}