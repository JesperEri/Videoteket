namespace Backend;

public interface IPhysicalCopyRepository
{
    void AddPhysicalCopy();

    void RemovePhysicalCopy();

    bool IsPhysicalCopyAvailable();
    
}