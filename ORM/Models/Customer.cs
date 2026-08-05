using System.ComponentModel.DataAnnotations;

namespace ORM.Models
{
    public class Customer
    {
        [Required]
        public int Id { get; set; }
        [EmailAddress(ErrorMessage ="Invalid Email address")]
        public string Email { get; set; }
        [Phone(ErrorMessage ="Invalid Phone Number")]
        public string Phone { get; set; }
        public string Name { get; set; }

        // Navigation property.
        public ICollection<Order> Orders { get; set; }
    }
}
