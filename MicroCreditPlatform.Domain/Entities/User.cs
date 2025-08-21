namespace MicroCreditPlatform.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Nif { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
    public decimal CreditLimit { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<CreditApplication> CreditApplications { get; set; } = new List<CreditApplication>();
}

