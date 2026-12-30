using GameVault.Api.Domain.Entities;
using GameVault.Api.Dtos;

namespace GameVault.Api.Mappings;

public static class UserMappings
{
    public static UserResponse ToResponse(this User user) =>
        new(user.Id, user.Name, user.Email);
}