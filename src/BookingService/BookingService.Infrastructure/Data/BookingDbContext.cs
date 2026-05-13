using BookingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace BookingService.Infrastructure.Data;
public class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
{
    public DbSet<Booking> Bookings => Set<Booking>();
    protected override void OnModelCreating(ModelBuilder b){ b.Entity<Booking>().HasKey(x=>x.Id); b.Entity<Booking>().Property(x=>x.TotalPrice).HasPrecision(18,2); }
}
