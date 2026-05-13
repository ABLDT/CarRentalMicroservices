using CarService.Domain.Entities;
namespace CarService.Application.Interfaces;
public interface ICarRepository
{
    Task<List<Car>> GetAsync(string? brand, decimal? minPrice, decimal? maxPrice, bool? available, CancellationToken ct);
    Task<Car?> GetByIdAsync(Guid id, CancellationToken ct);
    Task AddAsync(Car car, CancellationToken ct);
    Task UpdateAsync(Car car, CancellationToken ct);
    Task DeleteAsync(Car car, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}
