using Console.Domain.Enums;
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

var sellPlan = provider.GetBestOption(OrderType.Sell, amountToSell);

PrintPlan(sellPlan);


void PrintPlan(OrderPlan plan)
{
    if (plan.Orders.Count == 0)
    {
        System.Console.WriteLine("Could not execute any orders.");
        return;
    }

    System.Console.WriteLine($"Strategy: {(plan.Type == OrderType.Buy ? "Buying" : "Selling")} BTC");
    System.Console.WriteLine($"Requested: {plan.RequestedAmount}");
    System.Console.WriteLine($"Avg Price: {plan.AveragePrice:F2} EUR");
    System.Console.WriteLine("------------------------------------------------");
    System.Console.WriteLine($"{"Exchange",-30} | {"Amount",10} | {"Price",10} | {"Total",12}");
    System.Console.WriteLine("------------------------------------------------");

    foreach (var order in plan.Orders)
    {
        System.Console.WriteLine($"{order.ExchangeId,-15} | {order.Amount,10:F4} | {order.Price,10:F2} | {order.TotalPrice,12:F4}");
    }
    System.Console.WriteLine("------------------------------------------------");
}