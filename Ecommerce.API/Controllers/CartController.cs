using System.Security.Claims;
using Ecommerce.API.DTOs;
using Ecommerce.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[Route("api/cart")]
[ApiController]
[Authorize(Roles = "Customer")]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await _cartService.GetCartAsync(userId));
    }

    [HttpPost("items/{productId}")]
    public async Task<IActionResult> AddItem(int productId, AddCartItemDto dto)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _cartService.AddItemAsync(userId, productId, dto.Quantity);
        return MutationResponse(result);
    }

    [HttpPut("items/{cartItemId}")]
    public async Task<IActionResult> UpdateItem(int cartItemId, UpdateCartItemDto dto)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _cartService.UpdateItemAsync(userId, cartItemId, dto.Quantity);
        return MutationResponse(result);
    }

    [HttpDelete("items/{cartItemId}")]
    public async Task<IActionResult> RemoveItem(int cartItemId)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await _cartService.RemoveItemAsync(userId, cartItemId);
        return MutationResponse(result);
    }

    private bool TryGetUserId(out int userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId);
    }

    private IActionResult MutationResponse(CartMutationResult result)
    {
        return result.Status switch
        {
            CartMutationStatus.Success => Ok(result.Cart),
            CartMutationStatus.NotFound => NotFound(new { message = result.Message }),
            CartMutationStatus.Duplicate => Conflict(new { message = result.Message }),
            CartMutationStatus.InsufficientStock => BadRequest(new { message = result.Message }),
            CartMutationStatus.InvalidQuantity => BadRequest(new { message = result.Message }),
            _ => BadRequest(new { message = result.Message })
        };
    }
}
