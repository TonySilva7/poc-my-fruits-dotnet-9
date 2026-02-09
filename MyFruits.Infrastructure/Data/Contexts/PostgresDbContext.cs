using Microsoft.EntityFrameworkCore;

namespace MyFruits.Infrastructure.Data.Contexts;

public class PostgresDbContext : ApplicationDbContext
{
    public PostgresDbContext(DbContextOptions<PostgresDbContext> options) : base(options)
    {
    }
}
