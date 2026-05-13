using IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace IdentityService.Infrastructure.Data;
public class IdentityDbContext(DbContextOptions<IdentityDbContext> options) : DbContext(options)
{
    public DbSet<AppUser> Users => Set<AppUser>();
    protected override void OnModelCreating(ModelBuilder b){ b.Entity<AppUser>().HasKey(x=>x.Id); b.Entity<AppUser>().HasIndex(x=>x.Email).IsUnique(); b.Entity<AppUser>().Property(x=>x.Email).HasMaxLength(150).IsRequired(); }
}
