namespace Console.Domain.Models;

public class OrderBook
{
    public DateTime AcqTime { get; init; }
    public IReadOnlyList<OrderBookEntry> Bids { get; set; } = [];
    public IReadOnlyList<OrderBookEntry> Asks { get; set; } = [];
}