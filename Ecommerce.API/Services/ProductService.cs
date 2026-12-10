
using Ecommerce.API.Data;
using Ecommerce.API.DTOs;
using Ecommerce.API.Interfaces;
using Ecommerce.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.API.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
    {
        return await _context.Products
            .Select(p => new ProductResponseDto
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Description = p.Description,
                Price = p.Price,
                Stock = p.StockQuantity,
                CategoryId = p.CategoryId
            }).ToListAsync();
    }

    public async Task<ProductSearchResponseDto> SearchAsync(ProductSearchQueryDto query)
    {
        IQueryable<Product> products = _context.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Keyword))
        {
            var keyword = query.Keyword.Trim();
            products = products.Where(p => p.ProductName.Contains(keyword));
        }

        if (query.CategoryId.HasValue)
        {
            products = products.Where(p => p.CategoryId == query.CategoryId.Value);
        }

        if (query.MinPrice.HasValue)
        {
            products = products.Where(p => p.Price >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            products = products.Where(p => p.Price <= query.MaxPrice.Value);
        }

        var totalCount = await products.CountAsync();
        var descending = string.Equals(query.SortOrder, "desc", StringComparison.OrdinalIgnoreCase);
        var sortByPrice = string.Equals(query.SortBy, "price", StringComparison.OrdinalIgnoreCase);

        IOrderedQueryable<Product> orderedProducts;
        if (sortByPrice)
        {
            orderedProducts = descending
                ? products.OrderByDescending(p => p.Price).ThenBy(p => p.ProductId)
                : products.OrderBy(p => p.Price).ThenBy(p => p.ProductId);
        }
        else
        {
            orderedProducts = descending
                ? products.OrderByDescending(p => p.ProductName).ThenBy(p => p.ProductId)
                : products.OrderBy(p => p.ProductName).ThenBy(p => p.ProductId);
        }

        var skip = ((long)query.PageNumber - 1) * query.PageSize;
        IReadOnlyList<ProductResponseDto> items = skip > int.MaxValue
            ? Array.Empty<ProductResponseDto>()
            : await orderedProducts
                .Skip((int)skip)
                .Take(query.PageSize)
                .Select(p => new ProductResponseDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Description = p.Description ?? string.Empty,
                    Price = p.Price,
                    Stock = p.StockQuantity,
                    CategoryId = p.CategoryId
                })
                .ToListAsync();

        return new ProductSearchResponseDto
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize)
        };
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var p = await _context.Products.FindAsync(id);

        if (p == null) return null;

        return new ProductResponseDto
        {
            ProductId = p.ProductId,
            ProductName = p.ProductName,
            Description = p.Description,
            Price = p.Price,
            Stock = p.StockQuantity,
            CategoryId = p.CategoryId
        };
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            ProductName = dto.ProductName,
            Description = dto.Description,
            Price = dto.Price,
            StockQuantity = dto.Stock,
            CategoryId = dto.CategoryId
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(product.ProductId))!;
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null) return false;

        product.ProductName = dto.ProductName;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.StockQuantity = dto.Stock;
        product.CategoryId = dto.CategoryId;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null) return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return true;
    }
}
