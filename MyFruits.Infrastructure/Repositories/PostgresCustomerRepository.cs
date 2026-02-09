using MyFruits.Infrastructure.Data.Contexts;

namespace MyFruits.Infrastructure.Repositories;

public class PostgresCustomerRepository : CustomerRepository<PostgresDbContext>
{
    public PostgresCustomerRepository(PostgresDbContext dbContext) : base(dbContext)
    {
    }
}
