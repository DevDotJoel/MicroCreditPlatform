using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MicroCreditPlatform.Infrastructure.Services;
using MicroCreditPlatform.Infrastructure.Persistence;
using MicroCreditPlatform.Infrastructure.Persistence.Repositories;
using MicroCreditPlatform.Application.Common.Contracts;
using MicroCreditPlatform.Application.Common.Repositories;

namespace MicroCreditPlatform.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddDbContext<MicroCreditContext>(options =>
            options.UseInMemoryDatabase("MicroCreditDb"));
        
        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICreditApplicationRepository, CreditApplicationRepository>();
        
        // External Services
        services.AddScoped<IChaveMovelDigitalService, MockChaveMovelDigitalService>();
        services.AddScoped<ICreditLimitCalculationService, CreditLimitCalculationService>();
        
        return services;
    }
}
