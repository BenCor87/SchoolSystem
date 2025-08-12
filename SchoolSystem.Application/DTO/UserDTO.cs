using System.ComponentModel.DataAnnotations;

namespace SchoolSystem.Application.DTO
{
  public class UserDTO
  {
    [Key]
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public bool Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public int IdRole { get; set; }
  }
}
