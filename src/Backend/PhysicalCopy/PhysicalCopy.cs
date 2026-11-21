namespace Backend;
using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

class PhysicalCopy : IPhysicalCopyRepository
{
    public int Id{get;private set;}
    public int TitleId{get;private set;}
    public int RentalCode{get;private set;}
    public void AddPhysicalCopy()
    {
        throw new NotImplementedException();
    }

    public bool IsPhysicalCopyAvailable()
    {
        throw new NotImplementedException();
    }

    public void RemovePhysicalCopy()
    {
        throw new NotImplementedException();
    }
}
