using System.ComponentModel.DataAnnotations;

namespace CoffeeShopManagement.Models
{
    public class ProductImage
    {
        [Key]
        public int ImageId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [StringLength(255)]
        public string ImageUrl { get; set; } = string.Empty;

        public bool IsThumbnail { get; set; }

        // Navigation
        public virtual Product? Product { get; set; }
    }
}