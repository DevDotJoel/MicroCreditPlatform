namespace MicroCreditPlatform.Domain.Entities;

public class CreditApplication
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public decimal RequestedAmount { get; set; }
    public int TermInMonths { get; set; }
    public CreditApplicationStatus Status { get; set; } = CreditApplicationStatus.Pending;
    public decimal RiskScore { get; set; }
    public decimal InterestRate { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal TotalAmount { get; set; }
    public string? DecisionReason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
}

public enum CreditApplicationStatus
{
    Pending,
    Approved,
    Rejected,
    Cancelled
}

