namespace ECommerce.Web.DTOs;

public class AdminCategoryDto
{
    public Guid PublicId { get; set; }
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

public string? IconImageUrl { get; set; }
}