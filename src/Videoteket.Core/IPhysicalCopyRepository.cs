namespace Videoteket.Core;

public interface IPhysicalCopyRepository : IRepository<PhysicalCopy>
{
    void AddPhysicalCopy();

    void RemovePhysicalCopy(int rentalcode);

    bool IsPhysicalCopyRegistered(int rentalcode);
    
}