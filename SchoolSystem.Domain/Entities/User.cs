using System;
using System.Numerics;

namespace SchoolSystem.Domain.Entities
{
  public class User
  {
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Email {  get; set; } = string.Empty;
    public string Phone {  get; set; } = string.Empty;
    public bool Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public int IdRole { get; set; }
  }
}
