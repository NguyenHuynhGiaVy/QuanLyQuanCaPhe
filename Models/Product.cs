using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public class Product
    {
        [Key]
        public int ProductId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(20)]
        public string ProductCode { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string ProductName { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal BasePrice { get; set; }

        [StringLength(255)]
        public string? Image { get; set; }

        public string? ImageUrl
        {
            get; set;
        }

        public bool Status { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public DateTime? UpdatedDate { get; set; }

        // Navigation
        public virtual Category? Category { get; set; }

        public virtual ICollection<ProductImage>? ProductImages { get; set; }

        public virtual ICollection<ProductVariant>? ProductVariants { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
    = new List<OrderDetail>();
    }
}