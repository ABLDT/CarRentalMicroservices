using BookingService.Application.Interfaces;
using BookingService.Domain.Entities;
using BookingService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace BookingService.Infrastructure.Repositories;
public class BookingRepository(BookingDbContext db) : IBookingRepository
{
    public Task<List<Booking>> GetAsync(CancellationToken ct) => db.Bookings.AsNoTracking().OrderByDescending(x=>x.CreatedAt).ToListAsync(ct);
    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken ct) => db.Bookings.FirstOrDefaultAsync(x=>x.Id==id, ct);
    public async Task AddAsync(Booking booking, CancellationToken ct) => await db.Bookings.AddAsync(booking, ct);
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
