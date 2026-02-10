namespace Console.Domain.Models;

public class ExecutionOrder
{
    public string? ExchangeId { get; set; }
    public decimal Amount { get; set; }
    public decimal Price { get; set; }
    public decimal TotalPrice { get; set; }
}