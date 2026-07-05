using System.ComponentModel.DataAnnotations;

namespace CoffeeShopManagement.Models
{
    public class Customer
    {
        [Key]
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Họ tên không được để trống")]
        [StringLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string? Phone { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? Email { get; set; }

        public DateOnly? Birthday { get; set; }

        public bool Gender { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        public int Point { get; set; } = 0;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public virtual ICollection<Order>? Orders { get; set; }
    }
}