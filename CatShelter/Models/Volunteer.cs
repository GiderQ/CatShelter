using CatShelter.Enums;

namespace CatShelter.Models;

public class Volunteer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public VolunteerStatus Status { get; set; } = VolunteerStatus.Pending;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public ICollection<CareSchedule> CareSchedules { get; set; } = new List<CareSchedule>();
}
