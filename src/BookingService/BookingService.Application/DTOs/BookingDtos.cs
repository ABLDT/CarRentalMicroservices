namespace BookingService.Application.DTOs;
public record CreateBookingRequest(Guid CarId, Guid UserId, DateTime StartDate, DateTime EndDate, decimal PricePerDay);
public record BookingDto(Guid Id, Guid CarId, Guid UserId, DateTime StartDate, DateTime EndDate, decimal TotalPrice, string Status);
