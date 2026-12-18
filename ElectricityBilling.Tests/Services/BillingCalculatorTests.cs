using ElectricityBilling.Models;
using ElectricityBilling.Services;
using Xunit;

namespace ElectricityBilling.Tests.Services;

public sealed class BillingCalculatorTests
{
    private readonly BillingCalculator _calculator = new();

    [Fact]
    public void Calculate_WithValidData_ShouldReturnCorrectAmount()
    {
        // Arrange
        var billingData = CreateBillingData();

        // Act
        decimal result = _calculator.Calculate(billingData);

        // Assert
        Assert.Equal(719.46m, result);
    }

    [Fact]
    public void Calculate_WithNegativeCommonCostDifference_ShouldReduceAmount()
    {
        // Arrange
        var billingData = CreateBillingData(
            houseEndReading: 1770m
        );

        // Act
        decimal result = _calculator.Calculate(billingData);

        // Assert
        Assert.Equal(705.60m, result);
    }

    [Fact]
    public void Calculate_WithZeroCommonCostDifference_ShouldReturnApartmentCost()
    {
        // Arrange
        var billingData = CreateBillingData(
            houseEndReading: 1780m
        );

        // Act
        decimal result = _calculator.Calculate(billingData);

        // Assert
        Assert.Equal(718.20m, result);
    }

    [Fact]
    public void Calculate_WithSingleApartment_ShouldReturnHouseCost()
    {
        // Arrange
        var billingData = CreateBillingData(
            apartmentCost: 100m,
            totalApartmentsCost: 100m,
            apartmentCount: 1,
            houseStartReading: 100m,
            houseEndReading: 120m
        );

        // Act
        decimal result = _calculator.Calculate(billingData);

        // Assert
        Assert.Equal(126m, result);
    }

    [Fact]
    public void Calculate_WithZeroApartmentCost_ShouldReturnCostAdjustment()
    {
        // Arrange
        var billingData = CreateBillingData(
            apartmentCost: 0m
        );

        // Act
        decimal result = _calculator.Calculate(billingData);

        // Assert
        Assert.Equal(1.26m, result);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    public void Calculate_WithInvalidApartmentCount_ShouldThrowException(
        long apartmentCount)
    {
        // Arrange
        var billingData = CreateBillingData(
            apartmentCount: apartmentCount
        );

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.Calculate(billingData)
        );
    }

    [Fact]
    public void Calculate_WithFractionalAmount_ShouldRoundAwayFromZero()
    {
        // Arrange
        var billingData = CreateBillingData(
            apartmentCost: 0m,
            totalApartmentsCost: 0m,
            apartmentCount: 2,
            houseStartReading: 0m,
            houseEndReading: 1m,
            tariffValue: 0.01m
        );

        // Act
        decimal result = _calculator.Calculate(billingData);

        // Assert
        Assert.Equal(0.01m, result);
    }

    [Fact]
    public void Calculate_WithNullData_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => _calculator.Calculate(null!)
        );
    }

    private static BillingData CreateBillingData(
        decimal apartmentCost = 718.20m,
        decimal totalApartmentsCost = 3591m,
        long apartmentCount = 5,
        decimal houseStartReading = 1210m,
        decimal houseEndReading = 1781m,
        decimal tariffValue = 6.30m)
    {
        return new BillingData
        {
            AccountNumber = "test-account",
            Address = "ул. Ленина, 1, кв. 1",
            ApartmentCost = apartmentCost,
            TotalApartmentsCost = totalApartmentsCost,
            ApartmentCount = apartmentCount,
            HouseStartReading = houseStartReading,
            HouseEndReading = houseEndReading,
            TariffValue = tariffValue
        };
    }
}