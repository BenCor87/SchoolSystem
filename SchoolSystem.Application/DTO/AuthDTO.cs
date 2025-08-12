namespace SchoolSystem.Application.DTO
{
  public class AuthRequestDTO
  {
    public string UserLogin { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
  }

  public class AuthResponseDTO
  {
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
  }
}
