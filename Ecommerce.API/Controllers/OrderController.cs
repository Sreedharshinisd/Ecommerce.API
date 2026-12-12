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

    [HttpGet]
    public async Task<IActionResult> GetOrderHistory()
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        return Ok(await _orderService.GetOrderHistoryAsync(userId));
    }

    [HttpGet("{orderId:int}")]
    public async Task<IActionResult> GetOrderDetails(int orderId)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var order = await _orderService.GetOrderDetailsAsync(orderId, userId);
        if (order == null)
        {
            return NotFound();
        }

        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> PlaceOrder()
    {
        if (!TryGetUserId(out var userId))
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

    private bool TryGetUserId(out int userId)
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(value, out userId);
    }
}
