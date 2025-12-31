using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Repositories;

public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly Dictionary<string, T> _items = new(StringComparer.OrdinalIgnoreCase);

    public virtual T Get(string id)
    {
        if (!_items.TryGetValue(id, out var item)) throw new KeyNotFoundException($"Entity not found: {id}");
        return item;
    }

    public virtual IReadOnlyCollection<T> GetAll() => _items.Values.ToArray();

    public virtual void Add(T entity)
    {
        if (_items.ContainsKey(entity.Id)) throw new InvalidOperationException("Entity already exists.");
        _items[entity.Id] = entity;
    }

    public virtual void Update(T entity)
    {
        if (!_items.ContainsKey(entity.Id)) throw new KeyNotFoundException($"Entity not found: {entity.Id}");
        _items[entity.Id] = entity;
    }

    public virtual void Remove(string id)
    {
        if (!_items.Remove(id)) throw new KeyNotFoundException($"Entity not found: {id}");
    }

    public virtual bool Exists(string id) => _items.ContainsKey(id);

    public virtual void Clear() => _items.Clear();
}
