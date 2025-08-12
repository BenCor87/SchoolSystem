namespace SchoolSystem.Application.DTO
{
  public class RefreshTokenDTO
  {
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public DateTime Expires_Datetime { get; set; }
    public bool Revoked { get; set; }
    public string CreatedByIp { get; set; } = string.Empty;
    public DateTime Creation_Datetime { get; set; }
    public string? RevokedByIp { get; set; } = string.Empty;
    public DateTime? Revoked_Datetime { get; set; }
  }

  public class RefreshTokenRequestDTO
  {
    public string RefreshToken { get; set; } = string.Empty;
  }

  public class RefreshTokenResponseDTO
  {
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
  }
}
