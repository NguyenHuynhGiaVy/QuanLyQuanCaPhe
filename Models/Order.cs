using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        [StringLength(20)]
        public string OrderCode { get; set; } = string.Empty;

        public int? CustomerId { get; set; }

        public int? EmployeeId { get; set; }

        public int? TableId { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal VAT { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal FinalAmount { get; set; }

        [StringLength(20)]
        public string PaymentStatus { get; set; } = "Unpaid";

        [StringLength(20)]
        public string OrderStatus { get; set; } = "New";

        [StringLength(500)]
        public string? Note { get; set; }

    

        // Navigation
        public virtual Customer? Customer { get; set; }

        public virtual Employee? Employee { get; set; }

        public virtual Table? Table { get; set; }

        public DateTime? CheckInTime { get; set; }

        public DateTime? CheckOutTime { get; set; }

        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }

        public virtual ICollection<Payment>? Payments { get; set; }
    }
}