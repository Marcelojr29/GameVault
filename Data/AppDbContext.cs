using GameVault.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace GameVault.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    
}