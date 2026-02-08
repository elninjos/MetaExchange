namespace Console.Domain.Models;

public class Exchange
{
    public string Id { get; init; } = Guid.NewGuid().ToString();
    public string Name { get; init; }
    public OrderBook OrderBook { get; set; }
    public decimal BalanceEur { get; set; }
    public decimal BalanceBtc { get; set; }

    public Exchange(string name, OrderBook orderBook, decimal initialBtc, decimal initialEur)
    {
        Name = name;
        OrderBook = orderBook;
        BalanceBtc = initialBtc;
        BalanceEur = initialEur;
    }
}