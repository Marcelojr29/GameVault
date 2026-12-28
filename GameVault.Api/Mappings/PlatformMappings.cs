using GameVault.Api.Domain.Entities;
using GameVault.Api.Dtos;

namespace GameVault.Api.Mappings;

public static class PlatformMappings
{
    public static PlatformResponse ToResponse(this Platform platform) =>
        new(platform.Id, platform.Name);
}
