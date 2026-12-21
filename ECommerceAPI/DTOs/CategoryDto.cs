public class CategoryDto
{
    public Guid PublicId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string? IconImageUrl { get; set; }
}