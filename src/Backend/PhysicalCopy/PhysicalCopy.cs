namespace Backend;
using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

class PhysicalCopy : IPhysicalCopyRepository
{
    public int Id{get;private set;}
    public int TitleId{get;private set;}
    public int RentalCode{get;private set;}

    public PhysicalCopy()
    {
        
    }
    public void AddPhysicalCopy(MySqlConnection connection, int TitleId, int RentalCode)
    {
        
    }

    public bool IsPhysicalCopyAvailable(MySqlConnection connection)
    {
        throw new NotImplementedException();
    }

    public void RemovePhysicalCopy(MySqlConnection connection)
    {
        throw new NotImplementedException();
    }
}
