using Microsoft.EntityFrameworkCore;
using SchoolSystem.Domain.Entities;
using SchoolSystem.Domain.Interfaces.IRepositories;
using SchoolSystem.Infraestructure.Data;

namespace SchoolSystem.Infraestructure.Repositories
{
  public class AuthRepository : IAuthRepository
  {
    private readonly SchoolSystemDbContext _context;
    public AuthRepository(SchoolSystemDbContext context)
    {
      _context = context;
    }

    public async Task<User?> AuthUserAsync(string userName)
    {
      if (string.IsNullOrWhiteSpace(userName))
        return null;

      var user = await _context.Users
          .Where(u => u.Username.ToLower() == userName.ToLower() && u.Status)
          .Select(u => new User
          {
            Id = u.Id,
            Username = u.Username,
            IdRole = u.IdRole
          })
          .FirstOrDefaultAsync();

      return user;
    }
  }
}
