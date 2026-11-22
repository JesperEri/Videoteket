namespace Videoteket.Core;


public interface IRepository<T> where T : class
{
    int Add(T entity);
    T? GetById(int id);
    IEnumerable<T> GetAll();
    bool Update(T entity);
    bool Delete(T entity);
}