using System.ComponentModel.DataAnnotations;

namespace Ecommerce.API.DTOs;

public class ProductSearchQueryDto
{
    public string? Keyword { get; set; }

    [Range(1, int.MaxValue)]
    public int? CategoryId { get; set; }

    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

    [RegularExpression("(?i)^(productName|name|price)$")]
    public string SortBy { get; set; } = "productName";

    [RegularExpression("(?i)^(asc|desc)$")]
    public string SortOrder { get; set; } = "asc";

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}

public class ProductSearchResponseDto
{
    public IReadOnlyList<ProductResponseDto> Items { get; set; } = Array.Empty<ProductResponseDto>();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
