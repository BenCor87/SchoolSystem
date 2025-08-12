using SchoolSystem.Application.DTO;
using SchoolSystem.Application.Interfaces.IServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolSystem.Application.Services
{
  public class TokenService : ITokenService
  {
    public async Task<string> GenerateToken(UserDTO dto)
    {
      return;
    }

    public async Task<RefreshTokenDTO> GenerateRefreshToken(string ipAddress)
    {
      return;
    }
  }
}
