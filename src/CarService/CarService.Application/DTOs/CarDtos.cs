namespace CarService.Application.DTOs;

public record CarDto(Guid Id, string Brand, string Model, int Year, decimal PricePerDay, bool IsAvailable);
public record CreateCarRequest(string Brand, string Model, int Year, decimal PricePerDay);
public record UpdateCarRequest(string Brand, string Model, int Year, decimal PricePerDay, bool IsAvailable);
public record CarFilter(string? Brand, decimal? MinPrice, decimal? MaxPrice, bool? Available);
