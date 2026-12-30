using GameVault.Api.Data;
using GameVault.Api.Domain.Entities;
using GameVault.Api.Dtos;
using GameVault.Api.Exceptions;
using GameVault.Api.Extensions;
using GameVault.Api.Mappings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Services;

public class AuthService(
    AppDbContext db,
    IPasswordHasher<User> passwordHasher,
    ITokenService tokenService,
    ICurrentUserService currentUser) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var email = NormalizeEmail(request.Email);
        await db.Users.EnsureUniqueAsync(
            u => u.Email == email,
            "Já existe um usuário cadastrado com este e-mail.");

        var user = new User { Name = request.Name.Trim(), Email = email };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return BuildResponse(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = NormalizeEmail(request.Email);
        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        var result = user is null
            ? PasswordVerificationResult.Failed
            : passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);

        if (user is null || result == PasswordVerificationResult.Failed)
            throw new UnauthorizedException("E-mail ou senha inválidos.");

        return BuildResponse(user);
    }

    public async Task<UserResponse> GetCurrentAsync()
    {
        var user = await db.Users.FindOrThrowAsync(currentUser.UserId, "Usuário não encontrado.");
        return user.ToResponse();
    }

    private AuthResponse BuildResponse(User user)
    {
        var (token, expiresAt) = tokenService.GenerateToken(user);
        return new AuthResponse(token, expiresAt, user.ToResponse());
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
