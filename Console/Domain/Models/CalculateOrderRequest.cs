using Console.Domain.Enums;

namespace Console.Domain.Models;

public record CalculateOrderRequest(OrderType Type, decimal Amount);