namespace ECommerceAPI.DTOs;

public class CategoryResponseDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<ProductSummaryDto> Products { get; set; } = new();
        public Guid PublicId { get; set; }


    public string Slug { get; set; } = string.Empty;

    public string? IconImageUrl { get; set; }
}