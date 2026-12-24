public enum PaymentCreateStatus
{
    Success,
    DealerNotFound
}

public class PaymentCreateResult
{
    public PaymentCreateStatus Status { get; set; }
    public PaymentDto? Payment { get; set; }
}

public interface IPaymentService
{
    public Task<List<PaymentDto>> GetAllAsync();
    public Task<PaymentDto?> GetByIdAsync(int id);
    public Task<PaymentCreateResult> CreateAsync(CreatePaymentDto dto);
}