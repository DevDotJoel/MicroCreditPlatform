using MicroCreditPlatform.Infrastructure.Persistence;
using MicroCreditPlatform.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace MicroCreditPlatform.Tests;

public class CreditLimitCalculationTests
{
    [Fact]
    public async Task CalculateCreditLimit_WithDifferentIncomes_ReturnsCorrectLimits()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<MicroCreditContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;
        
        var context = new MicroCreditContext(options);
        var service = new CreditLimitCalculationService(context);

        // Act & Assert
        var lowIncome = await service.CalculateCreditLimitAsync(800);
        Assert.Equal(1000, lowIncome);

        var mediumIncome = await service.CalculateCreditLimitAsync(1500);
        Assert.Equal(2000, mediumIncome);

        var highIncome = await service.CalculateCreditLimitAsync(3000);
        Assert.Equal(5000, highIncome);
    }
}
