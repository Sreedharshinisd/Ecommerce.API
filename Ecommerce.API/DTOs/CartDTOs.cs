using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs;

public class AddCartItemDto
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemDto
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}

public class CartItemResponseDto
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
}

public class CartResponseDto
{
    public int CartId { get; set; }
    public IReadOnlyCollection<CartItemResponseDto> Items { get; set; }
        = Array.Empty<CartItemResponseDto>();
    public decimal Total { get; set; }
}

public enum CartMutationStatus
{
    Success,
    NotFound,
    Duplicate,
    InsufficientStock,
    InvalidQuantity
}

public class CartMutationResult
{
    public CartMutationStatus Status { get; init; }
    public string? Message { get; init; }
    public CartResponseDto? Cart { get; init; }
}
