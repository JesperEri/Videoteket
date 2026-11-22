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



}