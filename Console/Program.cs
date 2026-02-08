using Console;
using Console.Domain.Models;
using Console.Domain.Services;
using Console.Infrastructure.FileReaders;

// There is no defined balance constraints, so I assume that each exchange has 5000€ and 2BTC
const int initialBtc = 2;
const int initialEur = 5000;

var filePath = Path.Combine(AppContext.BaseDirectory, "Resources", "order_books_data.json");
var fileReader = new ExchangeFileReader(filePath);

var exchanges = fileReader.LoadExchanges(initialBtc, initialEur).ToList();
System.Console.WriteLine($"Loaded {exchanges.Count} exchanges.");

var orderBooks = fileReader.LoadData();
System.Console.WriteLine($"Loaded {orderBooks.Count} order books.");
if (exchanges.Count == 0)
{
    return;
}

var buyPlan = provider.GetBestOption(OrderType.Buy, amountToBuyBtc);

