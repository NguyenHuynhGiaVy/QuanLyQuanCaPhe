using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public class Size
    {
        [Key]
        public int SizeId { get; set; }

        [Required]
        [StringLength(20)]
        public string SizeName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceAdjustment { get; set; }

        // Navigation
        public virtual ICollection<ProductVariant>? ProductVariants { get; set; }
    }
}