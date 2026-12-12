using Ecommerce.API.Data;
using Ecommerce.API.DTOs;
using Ecommerce.API.Interfaces;
using Ecommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Services;

public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;

    public OrderService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<OrderHistoryResponseDto>> GetOrderHistoryAsync(int userId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(order => order.UserId == userId)
            .OrderByDescending(order => order.OrderDate)
            .ThenByDescending(order => order.OrderId)
            .Select(order => new OrderHistoryResponseDto
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                ItemCount = order.OrderItems.Count
            })
            .ToListAsync();
    }

    public async Task<OrderDetailsResponseDto?> GetOrderDetailsAsync(
        int orderId,
        int userId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(order => order.OrderId == orderId && order.UserId == userId)
            .Select(order => new OrderDetailsResponseDto
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                Items = order.OrderItems.Select(item => new OrderProductDetailResponseDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product!.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<OrderPlacementResult> PlaceOrderAsync(int userId)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var cart = await _context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || cart.CartItems.Count == 0)
            {
                await transaction.RollbackAsync();
                return new OrderPlacementResult
                {
                    Status = OrderPlacementStatus.EmptyCart,
                    Message = "Cannot place an order because the cart is empty."
                };
            }

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                OrderItems = cart.CartItems.Select(cartItem =>
                {
                    if (cartItem.Product == null)
                    {
                        throw new InvalidOperationException(
                            $"Product {cartItem.ProductId} for a cart item was not found.");
                    }

                    return new OrderItem
                    {
                        ProductId = cartItem.ProductId,
                        Quantity = cartItem.Quantity,
                        UnitPrice = cartItem.Product.Price
                    };
                }).ToList()
            };

            order.TotalAmount = order.OrderItems.Sum(
                item => item.UnitPrice * item.Quantity);

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _context.CartItems.RemoveRange(cart.CartItems);
            await _context.SaveChangesAsync();

            var orderResponse = new OrderResponseDto
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                Items = order.OrderItems.Select(item => new OrderItemResponseDto
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Subtotal = item.UnitPrice * item.Quantity
                }).ToList()
            };

            await transaction.CommitAsync();

            return new OrderPlacementResult
            {
                Status = OrderPlacementStatus.Success,
                Order = orderResponse
            };
        }
        catch (Exception operationException)
        {
            try
            {
                await transaction.RollbackAsync();
            }
            catch (Exception rollbackException)
            {
                throw new AggregateException(
                    "Order placement failed and the transaction could not be rolled back.",
                    operationException,
                    rollbackException);
            }

            throw;
        }
    }
}
