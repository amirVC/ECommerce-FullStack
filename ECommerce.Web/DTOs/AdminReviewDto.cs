namespace ECommerce.Web.DTOs;

public class AdminReviewDto : ReviewDto
{
    public string Status { get; set; } = "Approved";
    public Guid PublicId { get; set; }
    public string ProductName { get; set; } = string.Empty;
}

public class AdminUpdateReviewStatusDto
{
    public string Status { get; set; } = string.Empty;
    public Guid PublicId { get; set; }
}