using MyFruits.Domain.Repositories;
using MyFruits.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;

namespace MyFruits.Infrastructure.Repositories;

public class MultiDbUnitOfWork : IUnitOfWork
{
    private readonly IEnumerable<DbContext> _dbContexts;

    public MultiDbUnitOfWork(
        SqlServerDbContext? sqlServerDbContext = null,
        PostgresDbContext? postgresDbContext = null,
        MySqlDbContext? mySqlDbContext = null)
    {
        _dbContexts = new[]
        {
            (DbContext?)sqlServerDbContext,
            postgresDbContext,
            mySqlDbContext
        }.Where(c => c is not null)!;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var total = 0;

        foreach (var context in _dbContexts)
        {
            total += await context.SaveChangesAsync(cancellationToken);
        }

        return total;
    }
}
