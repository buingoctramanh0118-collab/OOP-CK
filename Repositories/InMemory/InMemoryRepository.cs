namespace OOP_CK.Repositories.InMemory;
public class InMemoryRepository<T, TId> : IRepository<T, TId>
    where T : class
    where TId : notnull
{
    private readonly Func<T, TId> _idSelector;
    protected readonly Dictionary<TId, T> Store = [];

    public InMemoryRepository(Func<T, TId> idSelector)
    {
        _idSelector = idSelector ?? throw new ArgumentNullException(nameof(idSelector));
    }

    public virtual T? FindById(TId id) => Store.TryGetValue(id, out T? value) ? value : null;

    public virtual IReadOnlyList<T> FindAll() => Store.Values.ToList().AsReadOnly();

    public virtual void Save(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Store[_idSelector(entity)] = entity;
    }

    public virtual void Delete(TId id) => Store.Remove(id);

    public virtual bool Exists(TId id) => Store.ContainsKey(id);
}
