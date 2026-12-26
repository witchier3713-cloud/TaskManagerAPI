namespace TaskManagerApi.DTOs;
public record AuthResponse(int UserId,string UserName,string Email,string Token,DateTime ExpiresAtUtc);
