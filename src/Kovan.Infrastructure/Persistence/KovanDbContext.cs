using Microsoft.EntityFrameworkCore;

namespace Kovan.Infrastructure.Persistence;

public sealed class KovanDbContext : DbContext
{
    public KovanDbContext(
        DbContextOptions<KovanDbContext> options)
        : base(options)
    {
    }
}