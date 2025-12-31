namespace FinanceAccounting.Application.Commands;

public interface ICommand
{
    string Name { get; }
    void Execute();
}
