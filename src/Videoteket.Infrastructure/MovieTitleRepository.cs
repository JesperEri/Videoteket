namespace Videoteket.Infrastructure;
using MySql.Data.MySqlClient;
using Dapper;
using Videoteket.Core;

public class MovieTitleRepository : IMovieTitleRepository
{
    private readonly string _connectionString;
    public MovieTitleRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
}