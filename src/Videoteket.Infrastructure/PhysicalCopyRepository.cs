namespace Videoteket.Infrastructure;

public class PhysicalCopyRepository
{
    private readonly string _connectionString;
        public PhysicalCopyRepository(string connectionString)
    {
        _connectionString = connectionString;
    }
}