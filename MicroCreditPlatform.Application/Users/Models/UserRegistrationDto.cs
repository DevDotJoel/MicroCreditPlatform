using System.ComponentModel.DataAnnotations;

namespace MicroCreditPlatform.Application.Users.Models;

public class UserRegistrationRequest
{
    public string Nif { get; set; } = string.Empty;
    public decimal MonthlyIncome { get; set; }
}

public class UserRegistrationResponse
{
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public decimal CreditLimit { get; set; }
    public string Message { get; set; } = string.Empty;
}

