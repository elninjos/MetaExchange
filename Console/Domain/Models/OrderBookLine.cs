namespace Console.Domain.Models;

// Not needed for now
public class OrderBookLine
{
    public DateTime Timestamp { get; init; }
    public required OrderBook OrderBook { get; init; } 
    // init - property can be set only during object initialization, after - read-only
}