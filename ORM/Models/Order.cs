using ORM.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public OrderStatus Status { get; set; }
        public decimal TotalAmount { get; set; }
        public int? CustomerId { get; set; }
        public int? EmployeeId { get; set; }


        public Customer Customer = new();
        public ICollection<OrderItem> OrderItems { get; set; }
        public Employee Employee { get; set; }
    }
}
