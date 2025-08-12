using System.Net;

namespace SchoolSystem.Application.Models
{
  public class ResponseModel<T>
  {
    public HttpStatusCode Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static ResponseModel<T> Success(HttpStatusCode status, string message, T data) =>
    new() { Status = status, Message = message, Data = data };

    public static ResponseModel<T> Fail(HttpStatusCode status, string message) =>
        new() { Status = status, Message = message, Data = default };
  }
}
