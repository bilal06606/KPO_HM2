namespace FinanceAccounting.Application.Commands;

public interface ICommandFactory
{
    ICommand Create(ICommand command);
}
