public class DealerPaymentAccount
{
    public int Id { get; set; }
    public int DealerId { get; set; }
    public Dealer Dealer { get; set; } = null!;
    public string Provider { get; set; } = string.Empty; // Easypaisa, JazzCash, Bank
    public string AccountNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}