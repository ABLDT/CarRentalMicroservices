using System.Text.Json;
using CarService.Application.DTOs;
using CarService.Application.Interfaces;
using CarService.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;

namespace CarService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController(ICarRepository repo, IConnectionMultiplexer redis) : ControllerBase
{
    private readonly IDatabase _cache = redis.GetDatabase();

    /// <summary>Gets cars with optional advanced LINQ filters.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CarDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get([FromQuery] string? brand, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] bool? available, CancellationToken ct)
    {
        var key = $"cars:{brand}:{minPrice}:{maxPrice}:{available}";
        var cached = await _cache.StringGetAsync(key);
        if (cached.HasValue) return Ok(JsonSerializer.Deserialize<List<CarDto>>(cached!));
        var cars = await repo.GetAsync(brand, minPrice, maxPrice, available, ct);
        var result = cars.Select(c => new CarDto(c.Id, c.Brand, c.Model, c.Year, c.PricePerDay, c.IsAvailable)).ToList();
        await _cache.StringSetAsync(key, JsonSerializer.Serialize(result), TimeSpan.FromMinutes(3));
        return Ok(result);
    }

    /// <summary>Gets one car by identifier.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(CarDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var c = await repo.GetByIdAsync(id, ct);
        return c is null ? NotFound() : Ok(new CarDto(c.Id, c.Brand, c.Model, c.Year, c.PricePerDay, c.IsAvailable));
    }

    /// <summary>Creates a car. Admin only.</summary>
    [HttpPost]
    [Authorize(Roles="Admin")]
    [ProducesResponseType(typeof(CarDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(CreateCarRequest r, CancellationToken ct)
    {
        var car = new Car { Brand = r.Brand, Model = r.Model, Year = r.Year, PricePerDay = r.PricePerDay };
        await repo.AddAsync(car, ct); await repo.SaveChangesAsync(ct);
        return CreatedAtAction(nameof(GetById), new { id = car.Id }, new CarDto(car.Id, car.Brand, car.Model, car.Year, car.PricePerDay, car.IsAvailable));
    }

    /// <summary>Updates a car. Admin only.</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles="Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, UpdateCarRequest r, CancellationToken ct)
    {
        var car = await repo.GetByIdAsync(id, ct); if (car is null) return NotFound();
        car.Brand = r.Brand; car.Model = r.Model; car.Year = r.Year; car.PricePerDay = r.PricePerDay; car.IsAvailable = r.IsAvailable;
        await repo.UpdateAsync(car, ct); await repo.SaveChangesAsync(ct); return NoContent();
    }

    /// <summary>Deletes a car. Admin only.</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles="Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var car = await repo.GetByIdAsync(id, ct); if (car is null) return NoContent();
        await repo.DeleteAsync(car, ct); await repo.SaveChangesAsync(ct); return NoContent();
    }
}
