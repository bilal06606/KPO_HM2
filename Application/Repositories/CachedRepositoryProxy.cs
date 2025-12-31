using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Repositories;

public sealed class CachedRepositoryProxy<T> : IRepository<T> where T : class, IEntity
{
    private readonly InMemoryRepository<T> _inner;
    private IReadOnlyCollection<T>? _allCache;
    private bool _dirty = true;

    public CachedRepositoryProxy(InMemoryRepository<T> inner)
    {
        _inner = inner;
    }

    public T Get(string id) => _inner.Get(id);

    public IReadOnlyCollection<T> GetAll()
    {
        if (_dirty || _allCache is null)
        {
            _allCache = _inner.GetAll();
            _dirty = false;
        }
        return _allCache;
    }

    public void Add(T entity)
    {
        _inner.Add(entity);
        _dirty = true;
    }

    public void Update(T entity)
    {
        _inner.Update(entity);
        _dirty = true;
    }

    public void Remove(string id)
    {
        _inner.Remove(id);
        _dirty = true;
    }

    public bool Exists(string id) => _inner.Exists(id);

    public void Invalidate()
    {
        _dirty = true;
        _allCache = null;
    }
}
