using CatShelter.Enums;

namespace CatShelter.Models;

public class Cat
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int AgeMonths { get; set; }
    public string Breed { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public string Description { get; set; } = string.Empty;
    public string PhotoUrl { get; set; } = string.Empty;
    public CatStatus Status { get; set; } = CatStatus.Quarantine;
    public bool IsVaccinated { get; set; }
    public bool IsSterilized { get; set; }
    public DateTime ArrivedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
    public ICollection<CareSchedule> CareSchedules { get; set; } = new List<CareSchedule>();
    public ICollection<MedicalRecord> MedicalRecords { get; set; } = new List<MedicalRecord>();
}
