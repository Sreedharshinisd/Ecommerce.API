using Ecommerce.API.DTOs;

namespace Ecommerce.API.Interfaces;

public interface IOrderService
{
    Task<OrderPlacementResult> PlaceOrderAsync(int userId);
    Task<IReadOnlyList<OrderHistoryResponseDto>> GetOrderHistoryAsync(int userId);
    Task<OrderDetailsResponseDto?> GetOrderDetailsAsync(int orderId, int userId);
}
