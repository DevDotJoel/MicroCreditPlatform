using ErrorOr;
using MicroCreditPlatform.Application.Common.Contracts;
using MicroCreditPlatform.Application.Common.Repositories;
using MicroCreditPlatform.Application.CreditApplications.Models;
using MicroCreditPlatform.Domain.Entities;

namespace MicroCreditPlatform.Application.CreditApplications;

public class CreditApplicationService : ICreditApplicationService
{
    private readonly IUserRepository _userRepository;
    private readonly ICreditApplicationRepository _creditApplicationRepository;

    public CreditApplicationService(
        IUserRepository userRepository,
        ICreditApplicationRepository creditApplicationRepository)
    {
        _userRepository = userRepository;
        _creditApplicationRepository = creditApplicationRepository;
    }

    public async Task<ErrorOr<CreditApplicationResponse>> ApplyForCreditAsync(CreditApplicationRequest request)
    {
        var user = await _userRepository.GetByIdAsync(request.UserId);
        if (user == null)
        {
            return Error.NotFound("User.NotFound", "User not found");
        }

        if (request.RequestedAmount > user.CreditLimit)
        {
            return Error.Validation("CreditLimit.Exceeded", $"Requested amount exceeds your credit limit of {user.CreditLimit:C}");
        }

        var riskResult = CalculateRisk(user.MonthlyIncome, request.RequestedAmount);

        decimal monthlyPayment = 0;
        decimal totalAmount = 0;

        if (riskResult.IsApproved)
        {
            var loanCalculation = CalculateLoanDetails(request.RequestedAmount,
                                                     riskResult.RecommendedInterestRate,
                                                     request.TermInMonths);
            monthlyPayment = loanCalculation.MonthlyPayment;
            totalAmount = loanCalculation.TotalAmount;
        }

        var application = new CreditApplication
        {
            UserId = request.UserId,
            RequestedAmount = request.RequestedAmount,
            TermInMonths = request.TermInMonths,
            Status = riskResult.IsApproved ? CreditApplicationStatus.Approved : CreditApplicationStatus.Rejected,
            RiskScore = riskResult.RiskScore,
            InterestRate = riskResult.RecommendedInterestRate,
            MonthlyPayment = monthlyPayment,
            TotalAmount = totalAmount,
            DecisionReason = riskResult.DecisionReason,
            ProcessedAt = DateTime.UtcNow
        };

        var savedApplication = await _creditApplicationRepository.AddAsync(application);

        return new CreditApplicationResponse
        {
            ApplicationId = savedApplication.Id,
            Status = savedApplication.Status.ToString(),
            RiskScore = savedApplication.RiskScore,
            InterestRate = savedApplication.InterestRate,
            MonthlyPayment = savedApplication.MonthlyPayment,
            TotalAmount = savedApplication.TotalAmount,
            DecisionReason = savedApplication.DecisionReason ?? string.Empty,
            ProcessedAt = savedApplication.ProcessedAt ?? DateTime.UtcNow
        };
    }



    private (decimal MonthlyPayment, decimal TotalAmount) CalculateLoanDetails(decimal amount, decimal annualInterestRate, int termInMonths)
    {
        var monthlyRate = annualInterestRate / 100 / 12;

        var monthlyPayment = (decimal)(
            (double)amount * (
                (double)monthlyRate * Math.Pow(1 + (double)monthlyRate, termInMonths)
            ) / (
                Math.Pow(1 + (double)monthlyRate, termInMonths) - 1
            )
        );

        var totalAmount = monthlyPayment * termInMonths;

        return (Math.Round(monthlyPayment, 2), Math.Round(totalAmount, 2));
    }

    private RiskAssessmentResult CalculateRisk(decimal monthlyIncome, decimal requestedAmount)
    {
        var mockCreditScore = 720; //mock credit score
        var mockExistingDebts = monthlyIncome * 0.1m; // 10% of monthly income as existing debts
        var mockUnemploymentRate = 6.5m; // Portugal unemployment rate
        var mockInflationRate = 3.2m;    // Current inflation rate


        var debtToIncomeRatio = CalculateDebtToIncomeRatio(mockExistingDebts, monthlyIncome, requestedAmount);
        var creditRisk = CalculateCreditRisk(mockCreditScore);
        var economicRisk = CalculateEconomicRisk(mockUnemploymentRate, mockInflationRate);

        var riskScore = Math.Round((debtToIncomeRatio + creditRisk + economicRisk) / 3, 1);
        var isApproved = riskScore <= 60 && debtToIncomeRatio <= 70;
        var interestRate = 8.5m + riskScore / 20;

        var decisionReason = isApproved
            ? $"Approved - Risk score: {riskScore}"
            : debtToIncomeRatio > 70
                ? $"Rejected - High debt-to-income ratio ({debtToIncomeRatio:F1}%)"
                : $"Rejected - Overall risk too high ({riskScore})";

        return new RiskAssessmentResult
        {
            RiskScore = riskScore,
            IsApproved = isApproved,
            RecommendedInterestRate = Math.Round(interestRate, 1),
            DecisionReason = decisionReason
        };
    }

    private decimal CalculateDebtToIncomeRatio(decimal existingDebts, decimal monthlyIncome, decimal requestedAmount)
    {
        if (monthlyIncome <= 0) return 100;

        var totalDebt = existingDebts + requestedAmount;
        var annualIncome = monthlyIncome * 12;
        var ratio = totalDebt / annualIncome * 100;

        return Math.Min(100, ratio);
    }

    private decimal CalculateCreditRisk(int creditScore)
    {
        return creditScore switch
        {
            >= 750 => 10,
            >= 700 => 25,
            >= 650 => 45,
            >= 600 => 65,
            _ => 85
        };
    }

    private decimal CalculateEconomicRisk(decimal unemploymentRate, decimal inflationRate)
    {
        // Economic instability increases risk
        var baseEconomicRisk = (unemploymentRate + inflationRate) * 2;

        // High unemployment (>8%) or high inflation (>5%) significantly increases risk
        if (unemploymentRate > 8 || inflationRate > 5)
            baseEconomicRisk *= 1.5m;

        return Math.Min(baseEconomicRisk, 50); // Cap at 50 points
    }

    private class RiskAssessmentResult
    {
        public decimal RiskScore { get; set; }
        public bool IsApproved { get; set; }
        public decimal RecommendedInterestRate { get; set; }
        public string DecisionReason { get; set; } = string.Empty;
    }
}
