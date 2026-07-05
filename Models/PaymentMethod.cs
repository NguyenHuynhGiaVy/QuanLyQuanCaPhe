using System.ComponentModel.DataAnnotations;

namespace CoffeeShopManagement.Models
{
    public class PaymentMethod
    {
        [Key]
        public int PaymentMethodId { get; set; }

        [Required]
        [StringLength(100)]
        public string MethodName { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Payment>? Payments { get; set; }
    }
}