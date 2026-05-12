namespace CatShelter.Models;

public class Donation
{
    public int Id { get; set; }
    public int VisitorId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "UAH";
    public string Message { get; set; } = string.Empty;
    public DateTime DonatedAt { get; set; } = DateTime.UtcNow;

    public Visitor Visitor { get; set; } = null!;
}
