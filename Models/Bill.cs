public class Bill
{
    public int Id { get; set; }
    public int DealerId { get; set; }
    public Dealer Dealer { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public DateTime BillDate { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<BillItem> BillItems { get; set; } = new List<BillItem>();
}