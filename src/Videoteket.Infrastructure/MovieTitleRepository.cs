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

    public int Add(MovieTitle entity)
    {
        using var connection = new MySqlConnection(_connectionString);
        string query = "INSERT INTO MovieTitles (Name, IsNew) VALUES (@Name, @IsNew); SELECT LAST_INSERT_ID();";
        return connection.ExecuteScalar<int>(query, entity);
    }

    public MovieTitle? GetById(int id)
    {
        using var connection = new MySqlConnection(_connectionString);
        string query = "SELECT * FROM MovieTitles WHERE Id = @Id";
        return connection.QuerySingleOrDefault<MovieTitle>(query, new { Id = id });
    }

    public IEnumerable<MovieTitle> GetAll()
    {
        using var connection = new MySqlConnection(_connectionString);
        string query = "SELECT * FROM MovieTitles";
        return connection.Query<MovieTitle>(query);
    }

    public bool Update(MovieTitle entity)
    {
        using var connection = new MySqlConnection(_connectionString);
        string query = "UPDATE MovieTitles SET Name = @Name, IsNew = @IsNew WHERE Id = @Id";
        int rowsAffected = connection.Execute(query, entity);
        return rowsAffected > 0;
    }

    public bool Delete(MovieTitle entity)
    {
        using var connection = new MySqlConnection(_connectionString);
        string query = "DELETE FROM MovieTitles WHERE Id = @Id";
        int rowsAffected = connection.Execute(query, new { Id = entity.Id });
        return rowsAffected > 0;
    }
}