using System.ComponentModel.DataAnnotations;

public class CreateProductDto
{
    [Required,MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(20)]
    public string? Unit { get; set; }

}

public class UpdateProductDto :CreateProductDto {}

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? Unit { get; set; }
}