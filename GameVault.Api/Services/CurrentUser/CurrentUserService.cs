using System.Security.Claims;
using GameVault.Api.Exceptions;
using Microsoft.IdentityModel.JsonWebTokens;

namespace GameVault.Api.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public int UserId
    {
        get
        {
            var value = httpContextAccessor.HttpContext?.User
                .FindFirstValue(JwtRegisteredClaimNames.Sub);
            
            return int.TryParse(value, out var id)
                ? id
                : throw new UnauthorizedException("Usuário não autenticado.");
        }
    }
}
