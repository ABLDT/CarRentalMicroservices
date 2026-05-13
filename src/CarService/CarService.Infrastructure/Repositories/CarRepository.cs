using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using CarService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace CarService.Infrastructure.Repositories;
public class CarRepository(CarDbContext db) : ICarRepository
{
    public Task<List<Car>> GetAsync(string? brand, decimal? minPrice, decimal? maxPrice, bool? available, CancellationToken ct)
    {
        IQueryable<Car> q = db.Cars.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(brand)) q = q.Where(c => c.Brand.ToLower().Contains(brand.ToLower()));
        if (minPrice.HasValue) q = q.Where(c => c.PricePerDay >= minPrice);
        if (maxPrice.HasValue) q = q.Where(c => c.PricePerDay <= maxPrice);
        if (available.HasValue) q = q.Where(c => c.IsAvailable == available);
        return q.OrderBy(c => c.Brand).ThenBy(c => c.Model).ToListAsync(ct);
    }
    public Task<Car?> GetByIdAsync(Guid id, CancellationToken ct) => db.Cars.FirstOrDefaultAsync(x => x.Id == id, ct);
    public async Task AddAsync(Car car, CancellationToken ct) => await db.Cars.AddAsync(car, ct);
    public Task UpdateAsync(Car car, CancellationToken ct) { db.Cars.Update(car); return Task.CompletedTask; }
    public Task DeleteAsync(Car car, CancellationToken ct) { db.Cars.Remove(car); return Task.CompletedTask; }
    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
