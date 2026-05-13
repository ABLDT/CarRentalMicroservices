using CarService.Infrastructure.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Shared.Contracts.Events;
namespace CarService.Infrastructure.Consumers;
public class BookingCreatedConsumer(CarDbContext db) : IConsumer<BookingCreatedEvent>
{
    public async Task Consume(ConsumeContext<BookingCreatedEvent> context)
    {
        var car = await db.Cars.FirstOrDefaultAsync(c => c.Id == context.Message.CarId, context.CancellationToken);
        if (car is null) return;
        car.IsAvailable = false;
        await db.SaveChangesAsync(context.CancellationToken);
    }
}
