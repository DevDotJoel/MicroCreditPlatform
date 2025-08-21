namespace MicroCreditPlatform.Application.Common.Models;

public class ChaveMovelDigitalResponse
{
    public bool Success { get; set; }
    public ChaveMovelDigitalUserData? UserData { get; set; }
    public string? ErrorMessage { get; set; }
}

public class ChaveMovelDigitalUserData
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Address { get; set; } = string.Empty;
}

