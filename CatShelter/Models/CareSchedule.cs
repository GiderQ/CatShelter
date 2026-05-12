using CatShelter.Enums;

namespace CatShelter.Models;

public class CareSchedule
{
    public int Id { get; set; }
    public int CatId { get; set; }
    public int VolunteerId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public int DurationMinutes { get; set; } = 60;
    public CareStatus Status { get; set; } = CareStatus.Scheduled;
    public string Notes { get; set; } = string.Empty;
    
    public Cat Cat { get; set; } = null!;
    public Volunteer Volunteer { get; set; } = null!;
}
