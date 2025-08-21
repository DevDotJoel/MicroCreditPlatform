using MicroCreditPlatform.Application.Common.Models;

namespace MicroCreditPlatform.Application.Common.Contracts;

public interface IChaveMovelDigitalService
{
    Task<ChaveMovelDigitalResponse> GetUserDataAsync(string nif);
}

