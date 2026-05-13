using BookingService.Application.Services;
namespace BookingService.Tests;
public class BookingCalculatorTests
{
    [Fact]
    public void CalculateTotal_ReturnsCorrectTotal()
    {
        var calc = new BookingCalculator();
        var total = calc.CalculateTotal(new DateTime(2026,1,1), new DateTime(2026,1,4), 10000);
        Assert.Equal(30000, total);
    }
    [Fact]
    public void CalculateTotal_Throws_WhenEndDateBeforeStartDate()
    {
        var calc = new BookingCalculator();
        Assert.Throws<ArgumentException>(() => calc.CalculateTotal(new DateTime(2026,1,5), new DateTime(2026,1,4), 10000));
    }
    [Fact]
    public void CalculateTotal_Throws_WhenPriceNegative()
    {
        var calc = new BookingCalculator();
        Assert.Throws<ArgumentException>(() => calc.CalculateTotal(new DateTime(2026,1,1), new DateTime(2026,1,4), -1));
    }
}
