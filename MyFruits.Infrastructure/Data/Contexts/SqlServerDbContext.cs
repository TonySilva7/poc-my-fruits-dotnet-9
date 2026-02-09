using Microsoft.EntityFrameworkCore;

namespace MyFruits.Infrastructure.Data.Contexts;

public class SqlServerDbContext : ApplicationDbContext
{
    public SqlServerDbContext(DbContextOptions<SqlServerDbContext> options) : base(options)
    {
    }
}
