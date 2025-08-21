namespace MicroCreditPlatform.Application.Common.Contracts;

public interface ICreditLimitCalculationService
{
    Task<decimal> CalculateCreditLimitAsync(decimal monthlyIncome);
}
