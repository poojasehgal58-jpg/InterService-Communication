namespace OrderingService.Entities
{
    public class Order
    {

        public int OrderId { get; set; }
        public int? Aid { get; set; }
        public ShipToAddress? ShipToAddressNav { get; set; }
        public int Tid { get; set; }
    }
}
