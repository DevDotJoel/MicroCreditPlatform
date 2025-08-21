using ErrorOr;
using MicroCreditPlatform.Application.Users.Models;

namespace MicroCreditPlatform.Application.Common.Contracts;

public interface IUserService
{
    Task<ErrorOr<UserRegistrationResponse>> RegisterUserAsync(UserRegistrationRequest request);
}
