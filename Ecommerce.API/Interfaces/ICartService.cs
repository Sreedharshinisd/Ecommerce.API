using Ecommerce.API.DTOs;

namespace Ecommerce.API.Interfaces;

public interface ICartService
{
    Task<CartResponseDto> GetCartAsync(int userId);
    Task<CartMutationResult> AddItemAsync(int userId, int productId, int quantity);
    Task<CartMutationResult> UpdateItemAsync(int userId, int cartItemId, int quantity);
    Task<CartMutationResult> RemoveItemAsync(int userId, int cartItemId);
}
