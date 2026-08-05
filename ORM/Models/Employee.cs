using ORM.Enums;
using System.ComponentModel.DataAnnotations;

namespace ORM.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public EmployeeRoles Role { get; set; }
        public decimal Salary { get; set; }

        public ICollection<Order>? Orders { get; set; }
    }
}
