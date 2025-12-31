using System.Text.RegularExpressions;
using FinanceAccounting.Domain;

namespace FinanceAccounting.Application.Factories;

public sealed class DomainFactory : IDomainFactory
{
    private static readonly Regex IdRegex = new("^[A-Z]{3}[0-9]{3}$", RegexOptions.Compiled);

    public BankAccount CreateAccount(string id, string name)
    {
        var normalized = NormalizeId(id);
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Account name is required.");
        return new BankAccount(normalized, name.Trim(), 0m);
    }

    public Category CreateCategory(string id, MoneyFlowType type, string name)
    {
        var normalized = NormalizeId(id);
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Category name is required.");
        return new Category(normalized, type, name.Trim());
    }

    public Operation CreateOperation(string id, MoneyFlowType type, string bankAccountId, string categoryId, decimal amount, DateOnly date, string? description)
    {
        var normalized = NormalizeId(id);
        var acc = NormalizeId(bankAccountId);
        var cat = NormalizeId(categoryId);
        if (amount <= 0m) throw new ArgumentException("Amount must be positive.");
        if (date == default) throw new ArgumentException("Date is required.");
        var desc = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        return new Operation(normalized, type, acc, cat, amount, date, desc);
    }

    private static string NormalizeId(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id is required.");
        var v = id.Trim().ToUpperInvariant();
        if (!IdRegex.IsMatch(v)) throw new ArgumentException("Id must match pattern: AAA123");
        return v;
    }
}
