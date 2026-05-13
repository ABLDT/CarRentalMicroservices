using System.Text;
using BookingService.Application.Interfaces;
using BookingService.Application.Services;
using BookingService.Infrastructure.Data;
using BookingService.Infrastructure.Repositories;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
var builder = WebApplication.CreateBuilder(args);
var jwtKey = builder.Configuration["Jwt:Key"] ?? "super_secret_exam_key_change_me_12345";
builder.Services.AddControllers(); builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<BookingDbContext>(o=>o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IBookingRepository, BookingRepository>(); builder.Services.AddScoped<BookingCalculator>();
builder.Services.AddMassTransit(x=>x.UsingRabbitMq((ctx,cfg)=>cfg.Host(builder.Configuration["RabbitMQ:Host"] ?? "rabbitmq", "/", h=>{h.Username("guest");h.Password("guest");})));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new TokenValidationParameters{ValidateIssuer=false,ValidateAudience=false,ValidateIssuerSigningKey=true,IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))}); builder.Services.AddAuthorization();
var app=builder.Build(); app.UseSwagger(); app.UseSwaggerUI(); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers();
using(var scope=app.Services.CreateScope()){scope.ServiceProvider.GetRequiredService<BookingDbContext>().Database.Migrate();}
app.Run();
