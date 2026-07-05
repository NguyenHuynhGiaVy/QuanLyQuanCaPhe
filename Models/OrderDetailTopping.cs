using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public class OrderDetailTopping
    {
        [Key]
        public int OrderDetailToppingId { get; set; }

        [Required]
        public int OrderDetailId { get; set; }

        [Required]
        public int ToppingId { get; set; }

        [Range(1, 20)]
        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // Navigation
        public virtual OrderDetail? OrderDetail { get; set; }

        public virtual Topping? Topping { get; set; }
    }
}