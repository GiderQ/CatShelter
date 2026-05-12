namespace CatShelter.Models;

public class MedicalRecord
{
    public int Id { get; set; }
    public int CatId { get; set; }
    public string Diagnosis { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public string VetName { get; set; } = string.Empty;
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

    public Cat Cat { get; set; } = null!;
}
