using SchoolSystem.Application.DTO;

namespace SchoolSystem.Application.Interfaces.IServices
{
  public interface IAuthService
  {
    Task<AuthResponseDTO> AuthUserAsync(AuthRequestDTO dto, string ip);

  }
}
