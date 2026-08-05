using System.ComponentModel.DataAnnotations;

namespace ORM.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public int? MenuItemId { get; set; }
        public int OrderId { get; set; }

        public MenuItem MenuItem { get; set; }
        public Order Order { get; set; }
    }
}
