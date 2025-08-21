using ErrorOr;
using MicroCreditPlatform.Application.Common.Contracts;
using MicroCreditPlatform.Application.Common.Repositories;
using MicroCreditPlatform.Application.Users.Models;
using MicroCreditPlatform.Domain.Entities;

namespace MicroCreditPlatform.Application.Users;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IChaveMovelDigitalService _chaveMovelService;
    private readonly ICreditLimitCalculationService _creditLimitService;

    public UserService(
        IUserRepository userRepository,
        IChaveMovelDigitalService chaveMovelService,
        ICreditLimitCalculationService creditLimitService)
    {
        _userRepository = userRepository;
        _chaveMovelService = chaveMovelService;
        _creditLimitService = creditLimitService;
    }

    public async Task<ErrorOr<UserRegistrationResponse>> RegisterUserAsync(UserRegistrationRequest request)
    {
        var userExists = await _userRepository.ExistsAsync(request.Nif);
        if (userExists)
        {
            return Error.Conflict("User.AlreadyExists", "User with this NIF already exists");
        }

        var chaveMovelResponse = await _chaveMovelService.GetUserDataAsync(request.Nif);
        if (!chaveMovelResponse.Success || chaveMovelResponse.UserData == null)
        {
            return Error.Validation("ChaveMovel.Failed", chaveMovelResponse.ErrorMessage ?? "Failed to retrieve user data");
        }

        var creditLimit = await _creditLimitService.CalculateCreditLimitAsync(request.MonthlyIncome);

        var user = new User
        {
            Nif = request.Nif,
            FullName = chaveMovelResponse.UserData.FullName,
            Email = chaveMovelResponse.UserData.Email,
            PhoneNumber = chaveMovelResponse.UserData.PhoneNumber,
            DateOfBirth = chaveMovelResponse.UserData.DateOfBirth,
            Address = chaveMovelResponse.UserData.Address,
            MonthlyIncome = request.MonthlyIncome,
            CreditLimit = creditLimit
        };

        var savedUser = await _userRepository.AddAsync(user);

        return new UserRegistrationResponse
        {
            UserId = savedUser.Id,
            FullName = savedUser.FullName,
            Email = savedUser.Email,
            CreditLimit = savedUser.CreditLimit,
            Message = "User registered successfully"
        };
    }




}
