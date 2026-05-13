using CarService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace CarService.Infrastructure.Data;
public class CarDbContext(DbContextOptions<CarDbContext> options) : DbContext(options)
{
    public DbSet<Car> Cars => Set<Car>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Car>().HasKey(x => x.Id);
        b.Entity<Car>().Property(x => x.Brand).HasMaxLength(80).IsRequired();
        b.Entity<Car>().Property(x => x.Model).HasMaxLength(80).IsRequired();
        b.Entity<Car>().Property(x => x.PricePerDay).HasPrecision(18,2);
    }
}
