using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryService.Entities
{
    public class Category
    {
        public int Cid { get; set; }
        public string? CName { get; set; }

        [ForeignKey("PlantNav")]
        public int? Pid { get; set; }
        public Plant? PlantNav { get; set; }

        public List<Toy>? Toys { get; set; }

    }
}