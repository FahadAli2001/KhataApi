using KhataApi.DTOs;

public interface IBalanceService
{
    Task<DealerBalanceDto?> GetDealerBalanceAsync(int dealerId, DateTime? asOf = null);
}