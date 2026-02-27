namespace InventoryService.Entities
{
    public class Plant
    {
        public int Pid { get; set; }
        public string? Location { get; set; }
        public List<Category>? Categories { get; set; }

    }
}
