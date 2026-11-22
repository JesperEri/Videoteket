namespace Videoteket.Infrastructure;
using MySql.Data.MySqlClient;
using Dapper;
using Videoteket.Core;
using System.Data;

public class CustomerRepository : ICustomerRepository
{
    private readonly string _connectionString;
    public CustomerRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
    public int Add(Customer customer)
    {
        using (IDbConnection db = new MySqlConnection(_connectionString))
        {
            string query = """
            INSERT INTO Customers (Name, Email, Phone, Address)
            VALUES (@Name, @Email, @Phone, @Address);
            SELECT LAST_INSERT_ID();
            """;
            return db.ExecuteScalar<int>(query, customer);
        }
    }

    public Customer? GetByEmail(string email)
    {
        using (IDbConnection db = new MySqlConnection(_connectionString))
        {
            string query = "SELECT * FROM Customers WHERE Email = @Email";
            var customer = db.QueryFirstOrDefault<Customer>(query, new { Email = email });
            return customer;
        }
    }

    public bool DeleteByEmail(string email)
    {
        using (IDbConnection db = new MySqlConnection(_connectionString))
        {
            string query = "DELETE FROM Customers WHERE Email = @Email";
            int rowsAffected = db.Execute(query, new { Email = email });
            return rowsAffected > 0;
        }
    }

    public bool Update(Customer customer)
    {
        using (IDbConnection db = new MySqlConnection(_connectionString))
        {
            string query = "UPDATE Customers SET Name = @Name, Email = @Email, Phone = @Phone, Address = @Address WHERE Id = @Id";
            int rowsAffected = db.Execute(query, customer);
            return rowsAffected > 0;
        }
    }

    public IEnumerable<Customer> GetAll()
    {
        using (IDbConnection db = new MySqlConnection(_connectionString))
        {
            string query = "SELECT * FROM Customers";
            var customers = db.Query<Customer>(query);
            return customers;
        }
    }

    public Customer? GetById(int id)
    {
        using (IDbConnection db = new MySqlConnection(_connectionString))
        {
            string query = "SELECT * FROM Customers WHERE Id = @Id";
            var customer = db.QueryFirstOrDefault<Customer>(query, new { Id = id });
            return customer;
        }
    }

    public bool Delete(Customer customer)
    {
        using (IDbConnection db = new MySqlConnection(_connectionString))
        {
            string query = "DELETE FROM Customers WHERE Id = @Id";
            int rowsAffected = db.Execute(query, customer);
            return rowsAffected > 0;
        }
    }
}