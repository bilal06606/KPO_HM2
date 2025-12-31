using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Repositories;

public interface IRepository<T> where T : IEntity
{
    T Get(string id);
    IReadOnlyCollection<T> GetAll();
    void Add(T entity);
    void Update(T entity);
    void Remove(string id);
    bool Exists(string id);
}
