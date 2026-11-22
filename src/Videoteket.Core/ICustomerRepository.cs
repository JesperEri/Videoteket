namespace Videoteket.Core;

public interface ICustomerRepository : IRepository<Customer>
{
    Customer? GetByEmail(string email);
    bool DeleteByEmail(string email);
}