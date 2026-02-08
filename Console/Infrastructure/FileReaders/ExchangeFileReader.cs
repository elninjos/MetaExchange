using System.Text.Json;
using System.Text.Json.Serialization;
using Console.Domain.Models;

namespace Console.Infrastructure.FileReaders;

public sealed class ExchangeFileReader(string filePath) : IExchangeFileReader
{
    public IReadOnlyList<Exchange> LoadExchanges(int initialBtc, int initialEur)
    {
        var result = new List<Exchange>();
        int counter = 1;

        if (!File.Exists(filePath)) 
        {
            System.Console.WriteLine($"File not found at path: {filePath}");
            return result;
        }

        foreach (var fileLine in File.ReadLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(fileLine))
            {
                continue;
            }

            try 
            {
                OrderBook orderBook = ParseLine(fileLine);
                
                orderBook.Bids = orderBook.Bids.OrderByDescending(b => b.Order.Price).ToList();
                orderBook.Asks = orderBook.Asks.OrderBy(a => a.Order.Price).ToList();
                
                // There is no defined balance constraints, so I define in Program.cs
                var exchange = new Exchange(
                    name: $"Exchange_{counter:00}", 
                    orderBook: orderBook, 
                    initialBtc: initialBtc,
                    initialEur: initialEur
                );

                result.Add(exchange);
                counter++;
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Skipping invalid line: {ex.Message}");
            }
        }

        return result;
    }

    private static OrderBook ParseLine(string line)
    {
        var parts = line.Split('\t', 2);
        return parts.Length != 2 ? throw new FormatException("Invalid order book line format.") : DeserializeOrderBook(parts[1]);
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
