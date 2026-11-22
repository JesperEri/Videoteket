namespace Backend;

using MySql.Data.MySqlClient;
using System.Data;

class RentalOrder : IRentalOrderRepository
{
    public int? Id{get;private set;}
    public int CustomerId{get;private set;}
    public DateOnly RentalDate{get;private set;}
    
    public void AddPhysicalCopyToOrder()
    {
        throw new NotImplementedException();
    }

    public void CreateRentalOrder()
    {
        throw new NotImplementedException();
    }

    public DateOnly ReturnDueDate()
    {
        throw new NotImplementedException();
    }
}