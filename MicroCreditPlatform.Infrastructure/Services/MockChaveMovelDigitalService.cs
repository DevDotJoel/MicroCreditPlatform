using MicroCreditPlatform.Application.Common.Contracts;
using MicroCreditPlatform.Application.Common.Models;

namespace MicroCreditPlatform.Infrastructure.Services;

public class MockChaveMovelDigitalService : IChaveMovelDigitalService
{
    public async Task<ChaveMovelDigitalResponse> GetUserDataAsync(string nif)
    {
        await Task.Delay(100);

        var mockData = new ChaveMovelDigitalUserData
        {
            FullName = $"Test{nif}",
            Email = $"teste{nif}@example.com",
            PhoneNumber = "+351 9" + nif.Substring(0, 8),
            DateOfBirth = DateTime.Now.AddYears(-30),
            Address = $"Rua Example {nif.Substring(0, 3)}, Lisboa"
        };

        return new ChaveMovelDigitalResponse
        {
            Success = true,
            UserData = mockData
        };
    }
}

