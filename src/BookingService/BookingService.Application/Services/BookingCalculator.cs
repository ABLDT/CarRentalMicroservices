namespace BookingService.Application.Services;
public class BookingCalculator
{
    public decimal CalculateTotal(DateTime start, DateTime end, decimal pricePerDay)
    {
        if (end <= start) throw new ArgumentException("EndDate must be greater than StartDate");
        if (pricePerDay <= 0) throw new ArgumentException("PricePerDay must be positive");
        var days = Math.Ceiling((end.Date - start.Date).TotalDays);
        return (decimal)days * pricePerDay;
    }
}
