namespace Shared.Contracts.Events;

public record BookingCreatedEvent(
    Guid BookingId,
    Guid CarId,
    Guid UserId,
    DateTime StartDate,
    DateTime EndDate);
