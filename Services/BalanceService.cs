using KhataApi.DTOs;

public class BalanceService : IBalanceService
{
    private readonly IDealerRepository _dealerRepo;
    private readonly IBillRepository _billRepo;
    private readonly IPaymentRepository _paymentRepo;

    public BalanceService(
        IDealerRepository dealerRepo,
        IBillRepository billRepo,
        IPaymentRepository paymentRepo)
    {
        _dealerRepo = dealerRepo;
        _billRepo = billRepo;
        _paymentRepo = paymentRepo;
    }

    public async Task<DealerBalanceDto?> GetDealerBalanceAsync(int dealerId, DateTime? asOf = null)
    {
        // Dealer exist karta hai?
        var dealer = await _dealerRepo.GetByIdAsync(dealerId);
        if (dealer is null)
            return null;

        var totalBills = await _billRepo.GetTotalForDealerAsync(dealerId, asOf);
        var totalPaid = await _paymentRepo.GetTotalForDealerAsync(dealerId, asOf);

        return new DealerBalanceDto
        {
            DealerId = dealerId,
            AsOf = asOf,
            TotalBills = totalBills,
            TotalPaid = totalPaid,
            Balance = totalBills - totalPaid
        };
    }
}