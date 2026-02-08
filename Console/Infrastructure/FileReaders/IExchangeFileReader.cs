using Console.Domain.Models;

namespace Console.Infrastructure.FileReaders;

public interface IExchangeFileReader
{
    IReadOnlyList<Exchange> LoadExchanges(int initialBtc, int initialEur);
}