namespace Videoteket;
using Backend;

class Program
{
    static void Main(string[] args)
    {
        string connectionString = File.ReadLines("../connectionString.txt").First();
        ICustomerRepository customerRepository = new CustomerRepository(connectionString);
        CustomerUI customerUI = new CustomerUI(customerRepository);
        customerUI.ShowMenu();
    }
}
