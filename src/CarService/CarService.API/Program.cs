using System.Reflection;
using System.Text;
using CarService.Application.Interfaces;
using CarService.Infrastructure.Consumers;
using CarService.Infrastructure.Data;
using CarService.Infrastructure.Repositories;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);
var jwtKey = builder.Configuration["Jwt:Key"] ?? "super_secret_exam_key_change_me_12345";
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o => { var xml = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"; var path = Path.Combine(AppContext.BaseDirectory, xml); if (File.Exists(path)) o.IncludeXmlComments(path); });
builder.Services.AddDbContext<CarDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("Redis")!));
builder.Services.AddMassTransit(x => { x.AddConsumer<BookingCreatedConsumer>(); x.UsingRabbitMq((ctx, cfg) => { cfg.Host(builder.Configuration["RabbitMQ:Host"] ?? "rabbitmq", "/", h => { h.Username("guest"); h.Password("guest"); }); cfg.ConfigureEndpoints(ctx); }); });
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o => o.TokenValidationParameters = new TokenValidationParameters { ValidateIssuer = false, ValidateAudience = false, ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)) });
builder.Services.AddAuthorization();
var app = builder.Build(); app.UseSwagger(); app.UseSwaggerUI(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider
        .GetRequiredService<CarDbContext>()
        .Database.EnsureCreated();
}
app.Run();
