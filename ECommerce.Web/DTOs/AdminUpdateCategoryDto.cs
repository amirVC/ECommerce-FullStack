using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Web.DTOs;

public class AdminUpdateCategoryDto
{
    [Required(ErrorMessage = "Category name is required.")]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Slug is required.")]
    [MaxLength(150)]
    [RegularExpression(
        @"^[a-z0-9]+(?:-[a-z0-9]+)*$",
        ErrorMessage = "Slug must contain lowercase letters, numbers, and single hyphens only.")]
    public string Slug { get; set; } = string.Empty;

    public string? IconImageUrl { get; set; }

    public IFormFile? IconImage { get; set; }
}