namespace OrderingService.Entities
{    public class ShipToAddress
    {
        public int Aid { get; set; }
        public string? Address { get; set; }
        public int CustomerId { get; set; }
        public Customer? CustomerNav { get; set; }
        public virtual IEnumerable<Order>? Orders { get; set; }

    }

}
