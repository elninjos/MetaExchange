using Console.Domain.Enums;
using Console.Domain.Models;
using Console.Infrastructure.FileReaders;

namespace Console.Domain.Services;

public class BestOrderProvider
{
    // There is no defined balance constraints, so I assume that each exchange has 5000€ and 2BTC
    private const int InitialBtc = 2;
    private const int InitialEur = 5000;
    private List<Exchange> _exchanges = [];

    public OrderPlan GetBestOption(OrderType orderType, decimal amountNeeded)
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "Resources", "order_books_data.json");
        var fileReader = new ExchangeFileReader(filePath);

        _exchanges = fileReader.LoadExchanges(InitialBtc, InitialEur).ToList();
        System.Console.WriteLine($"Loaded {_exchanges.Count} exchanges.");
        
        if (_exchanges.Count == 0)
        {
            return new OrderPlan();
        }
        
        var plan = new OrderPlan
        {
            Type = orderType,
            RequestedAmount = amountNeeded,
            Orders = []
        };

        decimal amountLeft = amountNeeded;
        var candidates = GetCandidates(orderType);

        foreach (var candidate in candidates)
        {
            if (amountLeft <= 0)
            {
                break;
            }

            decimal maxExecutableAmount = CalculateMaxExecutableAmount(candidate, orderType);
            
            decimal amountToTake = Math.Min(amountLeft, Math.Min(candidate.Order.Amount, maxExecutableAmount));

            if (amountToTake > 0)
            {
                plan.Orders.Add(new ExecutionOrder
                {
                    ExchangeId = candidate.ExchangeId,
                    Price = candidate.Order.Price,
                    Amount = amountToTake,
                    TotalPrice = amountToTake * candidate.Order.Price
                });
                
                UpdateVirtualBalance(candidate.ExchangeId, orderType, amountToTake, candidate.Order.Price);
                amountLeft -= amountToTake;
            }
        }

        plan.TotalExecutedAmount = amountNeeded - amountLeft;
        plan.AveragePrice = plan.TotalExecutedAmount > 0 
            ? plan.Orders.Sum(o => o.TotalPrice) / plan.TotalExecutedAmount 
            : 0;

        return plan;
    }

    private IEnumerable<OrderCandidate> GetCandidates(OrderType type)
    {
        var candidates = new List<OrderCandidate>();
        
        foreach (var exchange in _exchanges)
        {
            var orderBookEntries = type == OrderType.Buy ? exchange.OrderBook.Asks : exchange.OrderBook.Bids;
            
            foreach (var orderBookEntry in orderBookEntries)
            {
                candidates.Add(new OrderCandidate(exchange.Id, orderBookEntry.Order));
            }
        }
        
        return type == OrderType.Buy ? 
            candidates.OrderBy(c => c.Order.Price) 
            : candidates.OrderByDescending(c => c.Order.Price);
    }

    private decimal CalculateMaxExecutableAmount(OrderCandidate candidate, OrderType type)
    {
        var exchange = _exchanges.FirstOrDefault(e => e.Id == candidate.ExchangeId);
    
        if (exchange == null)
        {
            throw new InvalidOperationException($"Exchange with ID {candidate.ExchangeId} not found.");
        }
        
        if (type == OrderType.Sell)
        {
            return exchange.BalanceBtc;
        }
        
        if (candidate.Order.Price <= 0)
        {
            return 0;
        }

        return exchange.BalanceEur / candidate.Order.Price;
    }

    private void UpdateVirtualBalance(string exchangeId, OrderType type, decimal amount, decimal price)
    {
        var exchange = _exchanges.FirstOrDefault(e => e.Id == exchangeId);
        
        if (exchange == null)
        {
            throw new InvalidOperationException($"Exchange with ID {exchangeId} not found.");
        }
        
        if (type == OrderType.Buy)
        {
            exchange.BalanceEur -= amount * price;
            exchange.BalanceBtc += amount;
        }
        else
        {
            exchange.BalanceBtc -= amount;
            exchange.BalanceEur += amount * price;
        }
    }
}
