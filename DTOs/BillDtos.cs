using System.ComponentModel.DataAnnotations;

public class CreateBillItemDto
{
    [Range(1,int.MaxValue)]
    public int ProductId { get; set; }
    [Range(0.001,double.MaxValue)]
    public decimal Quantity { get; set; }
    [Range(0.01,double.MaxValue)]
    public decimal UnitPrice { get; set; }
    [Range(0.1,double.MaxValue)]
    public decimal LineTotal { get; set; }
}

public class CreateBillDto
{
    [Range(1,int.MaxValue)]
    public int DealerId { get; set; }
    [Required]
    public DateTime BillDate {get; set; }
    [MaxLength(500)]
    public string? Note { get; set; }
    public List<CreateBillItemDto> Items { get; set; } = new();
}

public class BillItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal? Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class BillDto
{
    public int Id { get; set; }
    public int DealerId { get; set; }
    public DateTime BillDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string? Note { get; set; }
    public List<BillItemDto> Items { get; set; } = new();

}

