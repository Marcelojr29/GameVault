using GameVault.Api.Domain.Entities;

namespace GameVault.Api.Services;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}
