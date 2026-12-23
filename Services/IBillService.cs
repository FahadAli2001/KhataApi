public interface IBillService
{
    Task<List<BillDto>> GetAllAsync();
    Task<BillDto?> GetByIdAsync(int id);
    Task<BillCreateResult> CreateAsync(CreateBillDto dto);

}