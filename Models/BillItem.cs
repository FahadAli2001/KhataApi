public class BillItem
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int BillId { get; set; }
    public Bill Bill { get; set; } = null!;
    public decimal? Quantity { get; set; }         
    public decimal? UnitPrice { get; set; }         
    public decimal LineTotal { get; set; }
}