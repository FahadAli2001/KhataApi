public enum PaymentMethods
{
    Cash,
    Online
}

public class Payment
{
    public int Id { get; set; }
    public int DealerId { get; set; }
    public Dealer Dealer { get; set; } = null!;
    public decimal Amount { get; set; }
    public PaymentMethods Method { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

}