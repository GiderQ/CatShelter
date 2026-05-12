using CatShelter.Enums;

namespace CatShelter.Models;

public class Visitor
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsVerified { get; set; } = false;
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public ICollection<AdoptionRequest> AdoptionRequests { get; set; } = new List<AdoptionRequest>();
    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
    public ICollection<Donation> Donations { get; set; } = new List<Donation>();
}
