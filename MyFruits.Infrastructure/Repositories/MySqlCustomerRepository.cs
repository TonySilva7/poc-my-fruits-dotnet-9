using MyFruits.Infrastructure.Data.Contexts;

namespace MyFruits.Infrastructure.Repositories;

public class MySqlCustomerRepository : CustomerRepository<MySqlDbContext>
{
    public MySqlCustomerRepository(MySqlDbContext dbContext) : base(dbContext)
    {
    }
}
