using MicroCreditPlatform.Application.Common.Contracts;
using MicroCreditPlatform.Infrastructure.Persistence;
using MicroCreditPlatform.Infrastructure.Persistence.StoreProcedures;
using Microsoft.EntityFrameworkCore;

namespace MicroCreditPlatform.Infrastructure.Services;

public class CreditLimitCalculationService : ICreditLimitCalculationService
{
    private readonly MicroCreditContext _context;

    public CreditLimitCalculationService(MicroCreditContext context)
    {
        _context = context;
    }

    public async Task<decimal> CalculateCreditLimitAsync(decimal monthlyIncome)
    {
        if (_context.Database.IsInMemory())
        {
            var creditLimit = monthlyIncome switch
            {
                <= 1000 => 1000,
                <= 2000 => 2000,
                _ => 5000
            };
            await Task.Delay(1);
            return creditLimit;
        }
        else
        {
            var result = await _context.Set<CreditLimitResult>()
                .FromSqlRaw("EXEC CalculateCreditLimit @MonthlyIncome = {0}", monthlyIncome)
                .FirstOrDefaultAsync();
            
            return result?.CreditLimit ?? 0;
        }
    }
}
