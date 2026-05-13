using BookingService.Application.DTOs;
using BookingService.Application.Interfaces;
using BookingService.Application.Services;
using BookingService.Domain.Entities;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Contracts.Events;
namespace BookingService.API.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BookingsController(IBookingRepository repo, BookingCalculator calculator, IPublishEndpoint publisher) : ControllerBase
{
    /// <summary>Gets all bookings.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BookingDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Get(CancellationToken ct) => Ok((await repo.GetAsync(ct)).Select(b => new BookingDto(b.Id,b.CarId,b.UserId,b.StartDate,b.EndDate,b.TotalPrice,b.Status)));

    /// <summary>Creates booking and publishes BookingCreatedEvent.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(CreateBookingRequest r, CancellationToken ct)
    {
        try {
            var total = calculator.CalculateTotal(r.StartDate, r.EndDate, r.PricePerDay);
            var booking = new Booking { CarId = r.CarId, UserId = r.UserId, StartDate = r.StartDate, EndDate = r.EndDate, TotalPrice = total };
            await repo.AddAsync(booking, ct); await repo.SaveChangesAsync(ct);
            await publisher.Publish(new BookingCreatedEvent(booking.Id, booking.CarId, booking.UserId, booking.StartDate, booking.EndDate), ct);
            return Created($"/api/bookings/{booking.Id}", new BookingDto(booking.Id, booking.CarId, booking.UserId, booking.StartDate, booking.EndDate, booking.TotalPrice, booking.Status));
        } catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
    }
}
