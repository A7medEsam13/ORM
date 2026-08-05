using System.ComponentModel.DataAnnotations;

namespace ORM.Models
{
    public class MenuItem
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }


        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
