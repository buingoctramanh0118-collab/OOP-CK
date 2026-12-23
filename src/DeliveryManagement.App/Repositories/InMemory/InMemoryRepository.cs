using DeliveryManagement.App.Infrastructure;

namespace DeliveryManagement.App.Repositories.InMemory;

public abstract class InMemoryRepository<T> : IRepository<T, string> where T : class
{
    protected readonly Dictionary<string, T> Items = new(StringComparer.OrdinalIgnoreCase);

    protected abstract string GetId(T entity);
    protected abstract string IdPrefix { get; }

    public virtual void Save(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        Items[GetId(entity)] = entity;
    }

    public T? GetById(string id) =>
        id is not null && Items.TryGetValue(id, out var v) ? v : null;

    public IReadOnlyList<T> GetAll() => Items.Values.ToList();

    public bool Exists(string id) => id is not null && Items.ContainsKey(id);

    public string NextId() => IdGenerator.Next(IdPrefix, Items.Keys);
}
