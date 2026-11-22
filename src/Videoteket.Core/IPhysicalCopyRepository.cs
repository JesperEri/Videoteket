namespace Videoteket.Core;

public interface IPhysicalCopyRepository : IRepository<PhysicalCopy>
{
    bool IsPhysicalCopyAvailable(int rentalcode);
}