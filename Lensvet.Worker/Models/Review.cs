namespace Lensvet.Worker.Models;

public class Review
{
    public int Id { get; set; }
    public int RequestId { get; set; }
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
}