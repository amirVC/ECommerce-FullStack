namespace ECommerceAPI.DTOs;

public class AdminLowStockProductDto
{
  public int Id { get; set; }

    public string Slug { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int Stock { get; set; }

    public string CategoryName { get; set; } = string.Empty;
}