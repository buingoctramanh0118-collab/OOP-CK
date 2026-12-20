namespace OOP_CK.Repositories;

public interface IRepository<T, in TId> where T : class
{
    T? FindById(TId id);
    IReadOnlyList<T> FindAll();
    void Save(T entity);
    void Delete(TId id);
    bool Exists(TId id);
}
