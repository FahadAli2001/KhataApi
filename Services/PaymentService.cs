public class PaymentService : IPaymentService
{
    public PaymentService(IPaymentRepository paymentRepo, IDealerRepository dealerRepo)
    {
        _paymentRepo = paymentRepo;
        _dealerRepo = dealerRepo;
    }

    private static PaymentDto ToDto(Payment p) => new PaymentDto
    {
        Id = p.Id,
        DealerId = p.DealerId,
        Amount = p.Amount,
        Method = p.Method,
        PaymentDate = p.PaymentDate,
        Note = p.Note
    };


    private readonly IPaymentRepository _paymentRepo;
    private readonly IDealerRepository _dealerRepo;

    public async Task<PaymentCreateResult> CreateAsync(CreatePaymentDto dto)
    {
        var dealer = await _dealerRepo.GetByIdAsync(dto.DealerId);
        if (dealer is null)
        {
            return new PaymentCreateResult{Status= PaymentCreateStatus.DealerNotFound };
        }
                var payment = new Payment
        {
            DealerId = dto.DealerId,
            Amount = dto.Amount,
            Method = dto.Method,
            PaymentDate = dto.PaymentDate,
            Note = dto.Note?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _paymentRepo.AddAsync(payment);


                return new PaymentCreateResult
        {
            Status = PaymentCreateStatus.Success,
            Payment = ToDto(payment)
        };

    }

    public async Task<List<PaymentDto>> GetAllAsync()
    {
        var payment = await _paymentRepo.GetAllAsync();
        return payment.Select(ToDto).ToList();
    }

    public async Task<PaymentDto?> GetByIdAsync(int id)
    {
        var payment = await _paymentRepo.GetByIdAsync(id);
        return payment is null ? null : ToDto(payment);
        
    }
}