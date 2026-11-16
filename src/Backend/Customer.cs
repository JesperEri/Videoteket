namespace Backend;
using Dapper;
using System.Data;
using MySql.Data.MySqlClient;

public class Customer
{
    public int? Id { get; private set; }
    public string Name { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public string Address { get; private set; }
}