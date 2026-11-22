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

    public bool Delete(PhysicalCopy physicalCopy)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string executeQuery = "DELETE FROM PhysicalCopy WHERE Id = @Id";
            int rowsAffected = dbConnection.Execute(executeQuery, physicalCopy);
            return rowsAffected > 0;
        }
    }

    public IEnumerable<PhysicalCopy> GetAll()
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string executeQuery = "SELECT * FROM PhysicalCopy";
            var physicalcopies = dbConnection.Query<PhysicalCopy>(executeQuery);
            return physicalcopies;
        }
    }

    public PhysicalCopy? GetById(int id)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string executeQuery = "SELECT * FROM PhysicalCopy WHERE Id = @Id";
            var physicalcopy = dbConnection.QueryFirstOrDefault<PhysicalCopy>(executeQuery, new {Id = id});
            return physicalcopy;
        }
    }

    public bool IsPhysicalCopyAvailable(int titleId)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string executeQuery = """
            SELECT 
            pc.RentalCode,
            mt.Title
            FROM PhysicalCopy pc
            JOIN MovieTitles mt ON pc.TitleId = mt.Id
            WHERE pc.TitleId = @titleId
            AND pc.RentalCode NOT IN (
            SELECT CopiesRented.RentalCodeId 
            FROM CopiesRented 
            WHERE ActualReturnDate IS NULL
            );
            """;
            int rowsAffected = dbConnection.Execute(executeQuery, titleId);
            return rowsAffected > 0;
        }
    }

    public bool Update(PhysicalCopy physicalCopy)
    {
        using (IDbConnection dbConnection = new MySqlConnection(_connectionString))
        {
            string executeQuery = "UPDATE PhysicalCopy SET TitleId = @TitleId, RentalCode = @RentalCode WHERE Id = @Id";
            int rowsAffected = dbConnection.Execute(executeQuery, physicalCopy);
            return rowsAffected > 0;
        }
    }
}