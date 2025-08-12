using SchoolSystem.Application.DTO;
using SchoolSystem.Application.Interfaces.IServices;
using SchoolSystem.Domain.Interfaces.IRepositories;

namespace SchoolSystem.Application.Services
{
  public class AuthService : IAuthService
  {
    private readonly IAuthRepository _repository;
    private readonly ITokenService _tokenService;

    public AuthService (IAuthRepository repository, ITokenService tokenService)
    {
      _repository = repository;
      _tokenService = tokenService;
    }

    public async Task<AuthResponseDTO> AuthUserAsync(AuthRequestDTO dto, string ip)
    {
      if (string.IsNullOrWhiteSpace(ip))
        throw new ArgumentException("IP address is required", nameof(ip));

      var user = await _repository.AuthUserAsync(dto.UserLogin);
      if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        return null;

      var userData = new UserDTO
      {
        Id = user.Id,
        Username = user.Username,
        IdRole = user.IdRole
      };

      var accessToken = await _tokenService.GenerateToken(userData);
      var refreshToken = await _tokenService.GenerateRefreshToken(ip);

      // 4. Guardar Refresh Token en BD
      await SaveRefreshTokenAsync(user, refreshToken, ip);

      // 5. Retornar respuesta
      return new AuthResponseDTO
      {
        AccessToken = accessToken,
        RefreshToken = refreshToken.Token
      };
    }

    public async Task<RefreshTokenResponseDTO?> RefreshTokenAsync(string refreshToken, string ipAddress)
    {
      var storedToken = await GetValidStoredTokenAsync(refreshToken);
      if (storedToken is null) return null;

      var user = await GetActiveUserAsync(storedToken.UserId);
      if (user is null) return null;

      var userDto = MapToLoginUserDTO(user);

      var newAccessToken = await _tokenService.GenerateToken(userDto);
      var newRefreshToken = await _tokenService.GenerateRefreshToken(ipAddress);

      var revoked = await RevokeOldRefreshTokenAsync(storedToken, ipAddress);
      if (!revoked) return null;

      await SaveNewRefreshTokenAsync(user, newRefreshToken, ipAddress);

      return new RefreshTokenResponseDTO
      {
        AccessToken = newAccessToken,
        RefreshToken = newRefreshToken.Token
      };
    }
  }
}
