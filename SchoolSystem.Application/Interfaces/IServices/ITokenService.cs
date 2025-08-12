using SchoolSystem.Application.DTO;

namespace SchoolSystem.Application.Interfaces.IServices
{
  public interface ITokenService
  {
    Task<string> GenerateToken(UserDTO dto);
    Task<RefreshTokenDTO> GenerateRefreshToken(string ipAddress);
  }
}
