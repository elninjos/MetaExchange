using Console.Domain.Enums;

namespace Console.Domain.Models;

public class Order
{
    public string? Id { get; init; }
    public DateTime Time { get; init; }
    public OrderType Type { get; init; }
    public OrderKind Kind { get; init; }
    public decimal Amount { get; init; }
    public decimal Price { get; init; }
}