using SchoolSystem.Domain.Entities;

namespace SchoolSystem.Domain.Interfaces.IRepositories
{
  public interface IAuthRepository
  {
    Task<User?> AuthUserAsync(string userName);
  }
}
