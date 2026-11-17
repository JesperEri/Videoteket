namespace Backend;
using System.Data;
using MySql.Data.MySqlClient;
using Dapper;


    public class CustomerRepository
{
    string connectionString = File.ReadLines("../connectionString.txt").First();

    public int AddCustomer(string name, string email, string phoneNumber, string address)
    {
        using (IDbConnection db = new MySqlConnection(connectionString))
        {
            string query = "INSERT INTO Customers (Name, Email, Phone, Address) VALUES (@Name, @Email, @Phone, @Address)";
            db.Execute(query, new { Name = name, Email = email, Phone = phoneNumber, Address = address });
            return db.ExecuteScalar<int>("SELECT LAST_INSERT_ID()");
        }
    }

    public void SearchCustomerByEmail(string email)
    {
        using (IDbConnection db = new MySqlConnection(connectionString))
        {
            string query = "SELECT * FROM Customers WHERE Email = @Email";
            var customer = db.QueryFirstOrDefault<Customer>(query, new { Email = email });
        }
    }

    public void DeleteCustomerByEmail(string email)
    {
        using (IDbConnection db = new MySqlConnection(connectionString))
        {
            string query = "DELETE FROM Customers WHERE Email = @Email";
            db.Execute(query, new { Email = email });
        }
    }

    public void UpdateCustomer(int id, string name, string email, string phoneNumber, string address)
    {
        using (IDbConnection db = new MySqlConnection(connectionString))
        {
            string query = "UPDATE Customers SET Name = @Name, Email = @Email, Phone = @Phone, Address = @Address WHERE Id = @Id";
            db.Execute(query, new { Id = id, Name = name, Email = email, Phone = phoneNumber, Address = address });
        }
    }

    public Customer SelectCustomerByEmail(string email)
    {
        using(IDbConnection db = new MySqlConnection(connectionString))
        {
            string query = "SELECT * FROM Customers WHERE Email = @Email";
            var customer = db.QueryFirstOrDefault<Customer>(query, new { Email = email });
            return customer;
        }
    }
}
    
