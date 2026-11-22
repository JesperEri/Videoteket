using MySql.Data.MySqlClient;

namespace Backend;

public interface IPhysicalCopyRepository : IRepository<PhysicalCopy>
{
    void AddPhysicalCopy();

    void RemovePhysicalCopy(int rentalcode);

    bool IsPhysicalCopyRegistered(int rentalcode);
    
}