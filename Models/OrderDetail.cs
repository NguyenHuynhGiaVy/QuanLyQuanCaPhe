using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public class OrderDetail
    {
        [Key]
        public int OrderDetailId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        public int SizeId { get; set; }

        [Required]
        public int VariantId { get; set; }

        [Range(1, 999)]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [StringLength(300)]
        public string? Note { get; set; }

        // Navigation
        public virtual Product Product { get; set; }
        public virtual Size? Size { get; set; }
        public virtual Order? Order { get; set; }

        public string Status { get; set; } = "Waiting";
        public virtual ProductVariant? ProductVariant { get; set; }

        public virtual ICollection<OrderDetailTopping>? OrderDetailToppings { get; set; }
    }
}