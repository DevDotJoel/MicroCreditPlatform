using ErrorOr;
using MicroCreditPlatform.Application.CreditApplications.Models;

namespace MicroCreditPlatform.Application.Common.Contracts;

public interface ICreditApplicationService
{
    Task<ErrorOr<CreditApplicationResponse>> ApplyForCreditAsync(CreditApplicationRequest request);
}
