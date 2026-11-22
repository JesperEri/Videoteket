namespace Backend;

public interface ICustomerRepository : IRepository<Customer>
{
    Customer? GetByEmail(string email);
    bool DeleteByEmail(string email);
}