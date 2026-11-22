namespace Videoteket.Core;

public interface IPhysicalCopyRepository : IRepository<PhysicalCopy>
{
    bool IsPhysicalCopyRegistered(int rentalcode);
}