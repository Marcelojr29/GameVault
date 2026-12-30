namespace GameVault.Api.Dtos;

public record UserResponse(int Id, string Name, string Email);

public record AuthResponse(string AccessToken, DateTime ExpiresAt, UserResponse User);
