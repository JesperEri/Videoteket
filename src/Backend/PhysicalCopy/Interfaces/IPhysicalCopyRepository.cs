using MySql.Data.MySqlClient;

namespace Backend;

public interface IPhysicalCopyRepository
{
    void AddPhysicalCopy(MySqlConnection connection);

    void RemovePhysicalCopy(MySqlConnection connection, int rentalcode);

    bool IsPhysicalCopyRegistered(MySqlConnection connection, int rentalcode);
    
}