using Console.Domain.Enums;
using Console.Domain.Services;

var provider = new BestOrderProvider();

const decimal amountToBuyBtc = 5;
System.Console.WriteLine($"\n--- SCENARIO: BUY {amountToBuyBtc} BTC ---");

var buyPlan = provider.GetBestOption(OrderType.Buy, amountToBuyBtc);

decimal amountToSell = 5;
System.Console.WriteLine($"\n--- SCENARIO: SELL {amountToSell} BTC ---");

var sellPlan = provider.GetBestOption(OrderType.Sell, amountToSell);
