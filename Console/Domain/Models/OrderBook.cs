namespace Console.Domain.Models;

public class OrderBook
{
    public DateTime AcqTime { get; init; }
    public IReadOnlyList<OrderLevel> Bids { get; set; } = [];
    public IReadOnlyList<OrderLevel> Asks { get; set; } = [];
}