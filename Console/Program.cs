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

if (exchanges.Count == 0)
{
    return;
}

var provider = new BestOrderProvider(exchanges);

const decimal amountToBuyBtc = 5;
System.Console.WriteLine($"\n--- SCENARIO: BUY {amountToBuyBtc} BTC ---");

var buyPlan = provider.GetBestOption(OrderType.Buy, amountToBuyBtc);

PrintPlan(buyPlan);

decimal amountToSell = 5;
System.Console.WriteLine($"\n--- SCENARIO: SELL {amountToSell} BTC ---");

