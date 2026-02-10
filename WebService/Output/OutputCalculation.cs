using Console.Domain.Enums;
using Console.Domain.Models;

namespace WebService.Output;

public static class OutputCalculation
{
    public static void PrintPlan(OrderPlan plan)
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
        System.Console.WriteLine($"{"Exchange",-35} | {"Amount",10} | {"Price",10} | {"Total",12}");
        System.Console.WriteLine("------------------------------------------------");

        foreach (var order in plan.Orders)
        {
            System.Console.WriteLine($"{order.ExchangeId,-15} | {order.Amount,10:F4} | {order.Price,10:F2} | {order.TotalPrice,12:F4}");
        }
        System.Console.WriteLine("------------------------------------------------");
    }
}