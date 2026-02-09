using Microsoft.EntityFrameworkCore;
using MyFruits.Domain.Repositories;
using MyFruits.Domain.Specifications;
using MyFruits.Infrastructure.Specifications;

namespace MyFruits.Infrastructure.Repositories;

public class EfRepository<TEntity, TContext> : IRepository<TEntity>
    where TEntity : class
    where TContext : DbContext
{
    protected readonly TContext DbContext;
    protected readonly DbSet<TEntity> DbSet;

    public EfRepository(TContext dbContext)
    {
        DbContext = dbContext;
        DbSet = DbContext.Set<TEntity>();
    }

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await DbSet.FindAsync([id], cancellationToken: cancellationToken);
    }

    public virtual async Task<IReadOnlyCollection<TEntity>> ListAsync(ISpecification<TEntity>? specification = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = DbSet;
        if (specification is not null)
        {
            query = SpecificationEvaluator.GetQuery(query, specification);
        }

        var result = await query.AsNoTracking().ToListAsync(cancellationToken);
        return result;
    }

    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSet.AddAsync(entity, cancellationToken);
    }

    public virtual void Update(TEntity entity)
    {
        DbSet.Update(entity);
    }

    public virtual void Remove(TEntity entity)
    {
        DbSet.Remove(entity);
    }
}
