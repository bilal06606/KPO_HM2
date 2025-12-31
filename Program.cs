using FinanceAccounting;
using FinanceAccounting.Presentation;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddFinanceAccounting();

using var provider = services.BuildServiceProvider();
var app = provider.GetRequiredService<ConsoleApp>();
app.Run();
