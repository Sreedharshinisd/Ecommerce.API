namespace Ecommerce.API.DTOs;

public class OrderItemResponseDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}

public class OrderResponseDto
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public IReadOnlyCollection<OrderItemResponseDto> Items { get; set; }
        = Array.Empty<OrderItemResponseDto>();
}

public class OrderHistoryResponseDto
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}

public class OrderDetailsResponseDto
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public IReadOnlyCollection<OrderProductDetailResponseDto> Items { get; set; }
        = Array.Empty<OrderProductDetailResponseDto>();
}

public class OrderProductDetailResponseDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public enum OrderPlacementStatus
{
    Success,
    EmptyCart
}

public class OrderPlacementResult
{
    public OrderPlacementStatus Status { get; init; }
    public string? Message { get; init; }
    public OrderResponseDto? Order { get; init; }
}
