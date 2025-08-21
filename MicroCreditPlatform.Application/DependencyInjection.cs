using Microsoft.Extensions.DependencyInjection;
using MicroCreditPlatform.Application.Common.Contracts;
using MicroCreditPlatform.Application.CreditApplications;
using MicroCreditPlatform.Application.Users;

namespace MicroCreditPlatform.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICreditApplicationService, CreditApplicationService>();
        return services;
    }
}
