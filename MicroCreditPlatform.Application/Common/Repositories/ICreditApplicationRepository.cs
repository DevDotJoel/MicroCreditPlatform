using MicroCreditPlatform.Domain.Entities;

namespace MicroCreditPlatform.Application.Common.Repositories;

public interface ICreditApplicationRepository
{
    Task<CreditApplication> AddAsync(CreditApplication application);
}
