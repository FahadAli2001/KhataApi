namespace KhataApi.DTOs;

public class DealerBalanceDto
{
    public int DealerId { get; set; }
    public DateTime? AsOf { get; set; }
    public decimal TotalBills { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal Balance { get; set; }
}