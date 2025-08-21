using MicroCreditPlatform.Application.Common.Repositories;
using MicroCreditPlatform.Domain.Entities;
using MicroCreditPlatform.Infrastructure.Persistence;

namespace MicroCreditPlatform.Infrastructure.Persistence.Repositories;

public class CreditApplicationRepository : ICreditApplicationRepository
{
    private readonly MicroCreditContext _context;

    public CreditApplicationRepository(MicroCreditContext context)
    {
        _context = context;
    }

    public async Task<CreditApplication> AddAsync(CreditApplication application)
    {
        _context.CreditApplications.Add(application);
        await _context.SaveChangesAsync();
        return application;
    }
}
