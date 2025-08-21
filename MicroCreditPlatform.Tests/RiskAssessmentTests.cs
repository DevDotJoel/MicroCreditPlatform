using MicroCreditPlatform.Application.CreditApplications;
using MicroCreditPlatform.Application.CreditApplications.Models;
using MicroCreditPlatform.Domain.Entities;
using MicroCreditPlatform.Infrastructure.Persistence;
using MicroCreditPlatform.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MicroCreditPlatform.Tests;

public class RiskAssessmentTests
{
    [Fact]
    public async Task ApplyForCredit_WithGoodProfile_ShouldBeApproved()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<MicroCreditContext>()
            .UseInMemoryDatabase(databaseName: "TestDb2")
            .Options;
        
        var context = new MicroCreditContext(options);
        var userRepository = new UserRepository(context);
        var creditApplicationRepository = new CreditApplicationRepository(context);
        var service = new CreditApplicationService(userRepository, creditApplicationRepository);

        // Create test user
        var user = new User
        {
            Nif = "123456789",
            FullName = "Test User",
            Email = "test@example.com",
            PhoneNumber = "+351912345678",
            DateOfBirth = DateTime.Now.AddYears(-30),
            Address = "Test Address",
            MonthlyIncome = 2500,
            CreditLimit = 5000
        };
        
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var request = new CreditApplicationRequest
        {
            UserId = user.Id,
            RequestedAmount = 2000,
            TermInMonths = 12
        };

        // Act
        var result = await service.ApplyForCreditAsync(request);

        // Assert
        Assert.False(result.IsError);
        var response = result.Value;
        Assert.Equal("Approved", response.Status);
        Assert.True(response.RiskScore <= 60);
    }
}
