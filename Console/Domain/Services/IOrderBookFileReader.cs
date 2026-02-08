using Console.Domain.Models;

namespace Console.Domain.Services;

public interface IOrderBookFileReader
{
    IReadOnlyList<OrderBook> LoadData();
}