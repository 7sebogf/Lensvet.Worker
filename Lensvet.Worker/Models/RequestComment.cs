using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Lensvet.Worker.Models;

public class RequestComment
{
    [Key]
    public int Id { get; set; }

    public int RequestId { get; set; }

    public int EmployeeId { get; set; }

    [Required]
    [StringLength(500)]
    public string Comment { get; set; } = string.Empty;

    public bool IsInternal { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [ForeignKey("RequestId")]
    public virtual RepairRequest? Request { get; set; }

    [ForeignKey("EmployeeId")]
    public virtual Employee? Employee { get; set; }
}