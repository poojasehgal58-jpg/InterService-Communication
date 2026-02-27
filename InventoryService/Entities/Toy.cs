namespace InventoryService.Entities
{
    public class Toy
    {
        public int Tid { get; set; }
        public string? TName { get; set; }
        public int? Quantity { get; set; }
        public double? PricePerUnit { get; set; }

        public int? Cid {  get; set; }
        public Category? CategoryNav {  get; set; }
    }
}