namespace Videoteket.Infrastructure;
using System.Data;
using Dapper;
using MySql.Data.MySqlClient;
using Videoteket.Core;

public class PhysicalCopyRepository : IPhysicalCopyRepository
{
    private readonly string _connectionString;
    public PhysicalCopyRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public int Add(PhysicalCopy physicalCopy)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string executeQuery = """
            INSERT INTO PhysicalCopy(TitleId, RentalCode) VALUES('@TitleId', '@RentalCode';
            SELECT LAST_INSERT_ID();
            """;
            return dbConnection.ExecuteScalar<int>(executeQuery, physicalCopy);
        }
        
    }

}