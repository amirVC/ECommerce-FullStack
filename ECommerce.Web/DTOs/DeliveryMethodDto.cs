using System.ComponentModel.DataAnnotations;

namespace ECommerce.Web.DTOs;

public class DeliveryMethodDto
{
    public int Id { get; set; }

    public Guid PublicId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int EstimatedDaysMin { get; set; }

    public int EstimatedDaysMax { get; set; }

    public bool IsActive { get; set; }

    public int SortOrder { get; set; }
}

public class CreateDeliveryMethodDto
{
    [Required(ErrorMessage = "Delivery method name is required.")]
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Minimum days cannot be negative.")]
    public int EstimatedDaysMin { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Maximum days cannot be negative.")]
    public int EstimatedDaysMax { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }
}

public class UpdateDeliveryMethodDto : CreateDeliveryMethodDto
{
}