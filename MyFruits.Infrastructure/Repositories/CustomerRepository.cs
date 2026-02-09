using Microsoft.EntityFrameworkCore;
using MyFruits.Domain.Entities;
using MyFruits.Domain.Repositories;

namespace MyFruits.Infrastructure.Repositories;

public class CustomerRepository<TContext> : EfRepository<Customer, TContext>, ICustomerRepository
    where TContext : DbContext
{
    public CustomerRepository(TContext dbContext) : base(dbContext)
    {
    }

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return DbSet.AnyAsync(c => c.Email.Address == email, cancellationToken);
    }
}
