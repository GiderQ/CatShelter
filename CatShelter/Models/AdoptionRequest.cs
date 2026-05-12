using CatShelter.Enums;

namespace CatShelter.Models;

public class AdoptionRequest
{
    public int Id { get; set; }
    public int CatId { get; set; }
    public int VisitorId { get; set; }
    public AdoptionStatus Status { get; set; } = AdoptionStatus.Pending;
    public string HousingType { get; set; } = string.Empty;
    public bool HasChildren { get; set; }
    public bool HasOtherPets { get; set; }
    public string AdditionalInfo { get; set; } = string.Empty;
    public string AdminComment { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
    
    public Cat Cat { get; set; } = null!;
    public Visitor Visitor { get; set; } = null!;
}
