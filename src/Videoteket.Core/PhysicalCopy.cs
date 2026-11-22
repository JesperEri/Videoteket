namespace Videoteket.Core;
using MySql.Data.MySqlClient;
using Dapper;
using System.Data;

class PhysicalCopy : IPhysicalCopyRepository
{
    public int? Id{get;private set;}
    public int TitleId{get;private set;}
    public int RentalCode{get;private set;}
    private readonly string _connectionString;

    public PhysicalCopy(int id, int titleid, int rentalcode, string _connectionString)
    {
        Id = id;
        TitleId = titleid;
        RentalCode = rentalcode;
        this._connectionString = _connectionString;
    }
    public void AddPhysicalCopy()
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string query = """
            INSERT INTO PhysicalCopy(TitleId, RentalCode) VALUES('@TitleId', '@RentalCode'
            """;
            dbConnection.Execute(query, (TitleId, RentalCode));
        }
        //using var sqlCommand = new MySqlCommand($"INSERT INTO PhysicalCopy(TitleId, RentalCode) VALUES('{TitleId}', '{RentalCode}')", connection);
        //sqlCommand.ExecuteNonQuery();
    }

    public bool IsPhysicalCopyRegistered(int rentalcode)
    {
        throw new NotImplementedException(); //Väntar på CopiesRented
    }

    public void RemovePhysicalCopy(int rentalcode)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string query = """
            DELETE FROM PhysicalCopy WHERE RentalCode = @RentalCode)
            """;
            dbConnection.Execute(query, RentalCode);
        }
        //using var sqlCommand = new MySqlCommand($"DELETE FROM PhysicalCopy WHERE RentalCode = {rentalcode})", connection);
        //sqlCommand.ExecuteNonQuery();
    }
}
