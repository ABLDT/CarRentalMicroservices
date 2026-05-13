using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entities;
using IdentityService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace IdentityService.Infrastructure.Repositories;
public class UserRepository(IdentityDbContext db) : IUserRepository
{
    public Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct) => db.Users.FirstOrDefaultAsync(x=>x.Email==email, ct);
    public async Task AddAsync(AppUser user, CancellationToken ct)=> await db.Users.AddAsync(user, ct);
    public Task SaveChangesAsync(CancellationToken ct)=>db.SaveChangesAsync(ct);
}
