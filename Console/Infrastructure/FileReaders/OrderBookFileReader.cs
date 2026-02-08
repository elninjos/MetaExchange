using System.Text.Json;
using System.Text.Json.Serialization;
using Console.Domain.Models;
using Console.Domain.Services;

namespace Console.Infrastructure.FileReaders;

public sealed class OrderBookFileReader(string filePath) : IOrderBookFileReader
{
    public IReadOnlyList<OrderBook> LoadData()
    {
        var result = new List<OrderBook>();

        foreach (var fileLine in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(fileLine))
            {
                continue;
            }

            OrderBook orderBook = ParseLine(fileLine);
            
            // Just to make sure it's really sorted
            orderBook.Bids = orderBook.Bids.OrderByDescending(b => b.Order.Price).ToList();
            orderBook.Asks = orderBook.Asks.OrderBy(a => a.Order.Price).ToList();

            result.Add(orderBook);
        }

        return result;
    }

    private static OrderBook ParseLine(string line)
    {
        var parts = line.Split('\t', 2);

        return parts.Length != 2 ? throw new FormatException("Invalid order book line format.") : DeserializeOrderBook(parts[1]);

        // var timestamp = TimeParser.ParseUnixTimestamp(parts[0]); // The same value in OrderBook

        /*return new OrderBook
        {
            Timestamp = timestamp,
            OrderBook = orderBook
        };*/
    }

    private static OrderBook DeserializeOrderBook(string json)
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        options.Converters.Add(new JsonStringEnumConverter());
        return JsonSerializer.Deserialize<OrderBook>(json, options) ?? throw new InvalidOperationException("Failed to deserialize order book.");
    }
}
