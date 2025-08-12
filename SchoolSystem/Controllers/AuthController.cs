using Microsoft.AspNetCore.Mvc;
using SchoolSystem.Application.DTO;
using SchoolSystem.Application.Interfaces.IServices;
using SchoolSystem.Application.Models;
using System.Net;

namespace SchoolSystem.API.Controllers
{
  [Route("api/v1/[controller]")]
  [ApiController]
  public class AuthController : ControllerBase
  {
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
      _service = service;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthRequestDTO dto)
    {
      if (dto is null || string.IsNullOrWhiteSpace(dto.UserLogin) || string.IsNullOrWhiteSpace(dto.Password))
      {
        return BadRequest(ResponseModel<string>.Fail(HttpStatusCode.BadRequest, "Invalid login request"));
      }

      var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString();

      var authResult = await _service.AuthUserAsync(dto, clientIp!);

      if (authResult is null)
      {
        return Unauthorized(ResponseModel<string>.Fail(HttpStatusCode.Unauthorized, "Invalid credentials"));
      }

      SetRefreshTokenCookie(authResult.RefreshToken);

      return Ok(ResponseModel<string>.Success(HttpStatusCode.OK, "Login successful", authResult.AccessToken));
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken()
    {
      var refreshToken = Request.Cookies["refreshToken"];
      if (string.IsNullOrWhiteSpace(refreshToken))
      {
        return BadRequest(ResponseModel<string>.Fail(
            HttpStatusCode.BadRequest,
            "Refresh token is missing in the request."));
      }

      var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";

      var refreshResult = await _service.RefreshTokenAsync(refreshToken, ipAddress);

      if (refreshResult is null)
      {
        return Unauthorized(ResponseModel<string>.Fail(
            HttpStatusCode.Unauthorized,
            "Invalid or expired refresh token."));
      }

      return Ok(ResponseModel<RefreshTokenResponseDTO>.Success(
          HttpStatusCode.OK,
          "Refresh token successful.",
          refreshResult));
    }


    #region Private Methods

    private void SetRefreshTokenCookie(string refreshToken)
    {
      var cookieOptions = new CookieOptions
      {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.None,
        Expires = DateTime.UtcNow.AddDays(7)
      };

      Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
    }

    #endregion
  }
}
