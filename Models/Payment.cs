using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int PaymentMethodId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime PaidDate { get; set; } = DateTime.Now;

        [StringLength(100)]
        public string? TransactionCode { get; set; }

        [StringLength(20)]
        public string Status { get; set; } = "Success";

        public virtual Order? Order { get; set; }

        public virtual PaymentMethod? PaymentMethod { get; set; }
    }
}