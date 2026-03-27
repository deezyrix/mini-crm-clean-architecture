namespace API.Contracts.Deals
{
    public class CreateDealRequest
    {
        public Guid CustomerId { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
    }
}
