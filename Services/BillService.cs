public class BillService : IBillService
{
    private readonly IBillRepository _billRepo;
    private readonly IDealerRepository _dealerRepo;
    private readonly IProductRepository _productRepo;

    public BillService(
        IBillRepository billRepo,
        IDealerRepository dealerRepo,
        IProductRepository productRepo)
    {
        _billRepo = billRepo;
        _dealerRepo = dealerRepo;
        _productRepo = productRepo;
    }

    public async Task<List<BillDto>> GetAllAsync()
    {
        var bills = await _billRepo.GetAllAsync();
        return bills.Select(ToDto).ToList();
    }

    public async Task<BillDto?> GetByIdAsync(int id)
    {
        var bill = await _billRepo.GetByIdAsync(id);
        return bill is null ? null : ToDto(bill);
    }

    public async Task<BillCreateResult> CreateAsync(CreateBillDto dto)
    {
        // 1. Dealer exist karta hai?
        var dealer = await _dealerRepo.GetByIdAsync(dto.DealerId);
        if (dealer is null)
            return new BillCreateResult { Status = BillCreateStatus.DealerNotFound };

        var bill = new Bill
        {
            DealerId = dto.DealerId,
            BillDate = dto.BillDate,
            Note = dto.Note?.Trim(),
            CreatedAt = DateTime.UtcNow,
            BillItems = new List<BillItem>()
        };

        // 2. Har item check karein
        foreach (var item in dto.Items)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId);
            if (product is null)
                return new BillCreateResult { Status = BillCreateStatus.ProductNotFound };

           

            bill.BillItems.Add(new BillItem
            {
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = item.LineTotal
            });
        }

         bill.TotalAmount = bill.BillItems.Sum(i => i.LineTotal);

        await _billRepo.CreateAsync(bill);

         var saved = await _billRepo.GetByIdAsync(bill.Id);

        return new BillCreateResult
        {
            Status = BillCreateStatus.Success,
            Bill = ToDto(saved!)
        };
    }

    private static BillDto ToDto(Bill b) => new BillDto
    {
        Id = b.Id,
        DealerId = b.DealerId,
        BillDate = b.BillDate,
        TotalAmount = b.TotalAmount,
        Note = b.Note,
        Items = b.BillItems.Select(i => new BillItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.Product.Name,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineTotal = i.LineTotal
        }).ToList()
    };
}