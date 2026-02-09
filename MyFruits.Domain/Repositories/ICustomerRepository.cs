using MyFruits.Domain.Entities;

namespace MyFruits.Domain.Repositories;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
}
