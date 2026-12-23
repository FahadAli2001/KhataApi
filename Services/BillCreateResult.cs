public enum BillCreateStatus
{
    Success,
    DealerNotFound,
    ProductNotFound
    ,
    LineTotalMismatch
}

public class BillCreateResult
{
    public BillCreateStatus Status { get; set; }
    public BillDto? Bill { get; set; }
}

