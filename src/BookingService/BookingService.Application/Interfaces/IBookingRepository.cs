using BookingService.Domain.Entities;
namespace BookingService.Application.Interfaces;
public interface IBookingRepository
{
    Task<List<Booking>> GetAsync(CancellationToken ct);
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Booking booking, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
