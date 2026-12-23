using System.ComponentModel.DataAnnotations;

public class CreatePaymentDto
{
    [Range(1, int.MaxValue)]
    public int DealerId { get; set; }
    [Range(typeof(decimal), "0.01", "999999999")]
    public decimal Amount { get; set; }
    public PaymentMethods Method { get; set; }
    public DateTime PaymentDate { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }
}

public class PaymentDto
{
    public int Id { get; set; }
    public int DealerId { get; set; }
    public decimal Amount { get; set; }
    public PaymentMethods Method { get; set; }
    public DateTime PaymentDate { get; set; }
    public string? Note { get; set; }
}