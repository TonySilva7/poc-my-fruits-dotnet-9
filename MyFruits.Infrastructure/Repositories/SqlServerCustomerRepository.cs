using MyFruits.Infrastructure.Data.Contexts;

namespace MyFruits.Infrastructure.Repositories;

public class SqlServerCustomerRepository : CustomerRepository<SqlServerDbContext>
{
    public SqlServerCustomerRepository(SqlServerDbContext dbContext) : base(dbContext)
    {
    }
}
