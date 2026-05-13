using IdentityService.Domain.Entities;
namespace IdentityService.Application.Interfaces;
public interface IUserRepository { Task<AppUser?> GetByEmailAsync(string email, CancellationToken ct); Task AddAsync(AppUser user, CancellationToken ct); Task SaveChangesAsync(CancellationToken ct); }
