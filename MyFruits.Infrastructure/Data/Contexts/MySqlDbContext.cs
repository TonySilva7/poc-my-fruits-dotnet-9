using Microsoft.EntityFrameworkCore;

namespace MyFruits.Infrastructure.Data.Contexts;

public class MySqlDbContext : ApplicationDbContext
{
    public MySqlDbContext(DbContextOptions<MySqlDbContext> options) : base(options)
    {
    }
}
