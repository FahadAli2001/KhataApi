using System.ComponentModel.DataAnnotations;

public class CreateDealerDto
{
    [Required ,MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    [MaxLength(11)]
    public string? Phone { get; set; }
    [MaxLength(100)]
    public string Address { get; set; }
}


public class UpdateDealerDto : CreateDealerDto{}

public class DealerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
}