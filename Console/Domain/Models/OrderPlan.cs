using Console.Domain.Enums;

namespace Console.Domain.Models;

public class OrderPlan
{
    public OrderType Type { get; init; }
    public decimal RequestedAmount { get; init; }
    public decimal TotalExecutedAmount { get; set; }
    public decimal AveragePrice { get; set; }
    public List<ExecutionOrder> Orders { get; init; } = [];
}