using FinanceAccounting.Application.Factories;
using FinanceAccounting.Application.Repositories;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Facades;

public sealed class CategoryFacade : ICategoryFacade
{
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Operation> _operations;
    private readonly IDomainFactory _factory;

    public CategoryFacade(IRepository<Category> categories, IRepository<Operation> operations, IDomainFactory factory)
    {
        _categories = categories;
        _operations = operations;
        _factory = factory;
    }

    public Category Create(string id, MoneyFlowType type, string name)
    {
        if (_categories.Exists(id)) throw new InvalidOperationException("Category already exists.");
        var category = _factory.CreateCategory(id, type, name);
        _categories.Add(category);
        return category;
    }

    public void Rename(string id, string name)
    {
        var cat = _categories.Get(id);
        cat.Rename(name);
        _categories.Update(cat);
    }

    public void Delete(string id)
    {
        foreach (var op in _operations.GetAll())
        {
            if (op.CategoryId.Equals(id, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Cannot delete category with operations.");
        }
        _categories.Remove(id);
    }

    public Category Get(string id) => _categories.Get(id);

    public IReadOnlyCollection<Category> GetAll() => _categories.GetAll();
}
