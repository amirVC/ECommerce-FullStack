namespace ECommerce.Web.DTOs
{
    public class CategoryLookupDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public Guid PublicId { get; set; }

        public string Slug { get; set; } = string.Empty;

        public string? IconImageUrl { get; set; }
    }
}