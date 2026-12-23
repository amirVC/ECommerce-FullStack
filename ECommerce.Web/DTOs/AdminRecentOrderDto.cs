namespace ECommerce.Web.DTOs;

public class AdminRecentOrderDto
{
    public int Id { get; set; }

    public Guid PublicId { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }
}