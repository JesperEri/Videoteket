namespace Backend;
using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

class PhysicalCopy : IPhysicalCopyRepository
{
    public int? Id{get;private set;}
    public int TitleId{get;private set;}
    public int RentalCode{get;private set;}

    public PhysicalCopy(int id, int titleid, int rentalcode)
    {
        Id = id;
        TitleId = titleid;
        RentalCode = rentalcode;
    }
    public void AddPhysicalCopy(MySqlConnection connection)
    {
        using var sqlCommand = new MySqlCommand($"INSERT INTO PhysicalCopy(TitleId, RentalCode) VALUES('{TitleId}', '{RentalCode}')", connection);
        sqlCommand.ExecuteNonQuery();
    }

    public bool IsPhysicalCopyRegistered(MySqlConnection connection, int rentalcode)
    {
        throw new NotImplementedException(); //Väntar på CopiesRented
    }

    public void RemovePhysicalCopy(MySqlConnection connection, int rentalcode)
    {
        using var sqlCommand = new MySqlCommand($"DELETE FROM PhysicalCopy WHERE RentalCode = {rentalcode})", connection);
        sqlCommand.ExecuteNonQuery();
    }
}
