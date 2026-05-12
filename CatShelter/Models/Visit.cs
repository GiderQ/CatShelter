namespace CatShelter.Models;

public class Visit
{
    public int Id { get; set; }
    public int VisitorId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public string Notes { get; set; } = string.Empty;
    public bool IsConfirmed { get; set; } = false;

    public Visitor Visitor { get; set; } = null!;
}
