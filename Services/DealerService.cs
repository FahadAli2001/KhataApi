public class DealerService : IDealerService
{
    private readonly IDealerRepository _dealerRepository;
    public DealerService(IDealerRepository dealerRepository) => _dealerRepository = dealerRepository;

    private static DealerDto ToDto(Dealer d) => new()
    {
        Id = d.Id,
        Name = d.Name,
        Phone = d.Phone,
        Address = d.Address
    };


    public async Task<DealerDto> CreateAsync(CreateDealerDto dto)
    {
        var dealer = new Dealer
        {
            Name = dto.Name.Trim(),
            Phone = dto.Phone?.Trim(),
            Address = dto.Address.Trim()
        };

        await _dealerRepository.CreateAsync(dealer);
        return ToDto(dealer);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var dealer = await _dealerRepository.GetByIdAsync(id);
        if (dealer is null) return false;

        await _dealerRepository.DeleteAsync(dealer);
        return true;
    }

    public async Task<List<DealerDto>> GetAllAsync()
    {
        var dealers = await _dealerRepository.GetAllAsync();
        return dealers.Select(ToDto).ToList();
    }

    public async Task<DealerDto?> GetByIdAsync(int id)
    {
        var dealer = await _dealerRepository.GetByIdAsync(id);
        return dealer is null ? null : ToDto(dealer);
    }

    public async Task<bool> UpdateAsync(int id, UpdateDealerDto dto)
    {
        var dealer = await _dealerRepository.GetByIdAsync(id);
        if (dealer is null) return false;
        dealer.Name = dto.Name.Trim();
        dealer.Address = dto.Address.Trim();
        dealer.Phone = dto.Phone?.Trim();
        await _dealerRepository.UpdateAsync(dealer);
        return true;
    }
}