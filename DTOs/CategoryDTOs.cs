namespace Ecommerce.API.DTOs;

public class CreateCategoryDto
{
    public string CategoryName { get; set; } = string.Empty;
}

public class CategoryResponseDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}