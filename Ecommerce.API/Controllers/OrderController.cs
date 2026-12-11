using System.Security.Claims;
using Ecommerce.API.DTOs;
using Ecommerce.API.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.API.Controllers;

[Route("api/orders")]
[ApiController]
[Authorize(Roles = "Customer")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrderController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var result = await _orderService.PlaceOrderAsync(userId);

        if (result.Status == OrderPlacementStatus.EmptyCart)
        {
            return BadRequest(new { message = result.Message });
        }

        return StatusCode(StatusCodes.Status201Created, result.Order);
    }
}
