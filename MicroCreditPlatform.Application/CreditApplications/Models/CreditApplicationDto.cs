namespace MicroCreditPlatform.Application.CreditApplications.Models;

public class CreditApplicationRequest
{
    public int UserId { get; set; }
    public decimal RequestedAmount { get; set; }
    public int TermInMonths { get; set; }
}

public class CreditApplicationResponse
{
    public int ApplicationId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal RiskScore { get; set; }
    public decimal InterestRate { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal TotalAmount { get; set; }
    public string DecisionReason { get; set; } = string.Empty;
    public DateTime ProcessedAt { get; set; }
}
