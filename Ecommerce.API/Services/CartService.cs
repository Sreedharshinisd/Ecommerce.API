using Ecommerce.API.Data;
using Ecommerce.API.DTOs;
using Ecommerce.API.Interfaces;
using Ecommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Services;

public class CartService : ICartService
{
    private readonly ApplicationDbContext _context;

    public CartService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CartResponseDto> GetCartAsync(int userId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        await _context.Entry(cart)
            .Collection(c => c.CartItems)
            .Query()
            .Include(ci => ci.Product)
            .LoadAsync();

        return BuildCartResponse(cart);
    }

    public async Task<CartMutationResult> AddItemAsync(int userId, int productId, int quantity)
    {
        if (quantity <= 0)
        {
            return InvalidQuantity();
        }

        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            return new CartMutationResult
            {
                Status = CartMutationStatus.NotFound,
                Message = "Product not found."
            };
        }

        if (quantity > product.StockQuantity)
        {
            return InsufficientStock(product.StockQuantity);
        }

        var cart = await GetOrCreateCartAsync(userId);
        var duplicate = await _context.CartItems.AnyAsync(ci =>
            ci.CartId == cart.CartId && ci.ProductId == productId);

        if (duplicate)
        {
            return new CartMutationResult
            {
                Status = CartMutationStatus.Duplicate,
                Message = "This product is already in the cart."
            };
        }

        _context.CartItems.Add(new CartItem
        {
            CartId = cart.CartId,
            ProductId = productId,
            Quantity = quantity
        });

        await _context.SaveChangesAsync();
        return await BuildMutationSuccessAsync(cart);
    }

    public async Task<CartMutationResult> UpdateItemAsync(int userId, int cartItemId, int quantity)
    {
        if (quantity <= 0)
        {
            return InvalidQuantity();
        }

        var cartItem = await _context.CartItems
            .Include(ci => ci.Product)
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci =>
                ci.CartItemId == cartItemId && ci.Cart!.UserId == userId);

        if (cartItem == null)
        {
            return new CartMutationResult
            {
                Status = CartMutationStatus.NotFound,
                Message = "Cart item not found."
            };
        }

        if (cartItem.Product == null)
        {
            return new CartMutationResult
            {
                Status = CartMutationStatus.NotFound,
                Message = "Product not found."
            };
        }

        if (quantity > cartItem.Product.StockQuantity)
        {
            return InsufficientStock(cartItem.Product.StockQuantity);
        }

        cartItem.Quantity = quantity;
        await _context.SaveChangesAsync();
        return await BuildMutationSuccessAsync(cartItem.Cart!);
    }

    public async Task<CartMutationResult> RemoveItemAsync(int userId, int cartItemId)
    {
        var cartItem = await _context.CartItems
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci =>
                ci.CartItemId == cartItemId && ci.Cart!.UserId == userId);

        if (cartItem == null)
        {
            return new CartMutationResult
            {
                Status = CartMutationStatus.NotFound,
                Message = "Cart item not found."
            };
        }

        var cart = cartItem.Cart!;
        _context.CartItems.Remove(cartItem);
        await _context.SaveChangesAsync();

        return await BuildMutationSuccessAsync(cart);
    }

    private async Task<Cart> GetOrCreateCartAsync(int userId)
    {
        var cart = await _context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart != null)
        {
            return cart;
        }

        cart = new Cart
        {
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Carts.Add(cart);
        await _context.SaveChangesAsync();
        return cart;
    }

    private async Task<CartMutationResult> BuildMutationSuccessAsync(Cart cart)
    {
        var refreshedCart = await _context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Product)
            .FirstAsync(c => c.CartId == cart.CartId);

        return new CartMutationResult
        {
            Status = CartMutationStatus.Success,
            Cart = BuildCartResponse(refreshedCart)
        };
    }

    private static CartResponseDto BuildCartResponse(Cart cart)
    {
        var items = cart.CartItems
            .Where(ci => ci.Product != null)
            .Select(ci =>
            {
                var unitPrice = ci.Product!.Price;
                return new CartItemResponseDto
                {
                    CartItemId = ci.CartItemId,
                    ProductId = ci.ProductId,
                    ProductName = ci.Product!.ProductName,
                    UnitPrice = unitPrice,
                    Quantity = ci.Quantity,
                    Subtotal = unitPrice * ci.Quantity
                };
            })
            .ToList();

        return new CartResponseDto
        {
            CartId = cart.CartId,
            Items = items,
            Total = items.Sum(item => item.Subtotal)
        };
    }

    private static CartMutationResult InvalidQuantity()
    {
        return new CartMutationResult
        {
            Status = CartMutationStatus.InvalidQuantity,
            Message = "Quantity must be greater than zero."
        };
    }

    private static CartMutationResult InsufficientStock(int availableStock)
    {
        return new CartMutationResult
        {
            Status = CartMutationStatus.InsufficientStock,
            Message = $"Insufficient stock. Available quantity: {availableStock}."
        };
    }
}
