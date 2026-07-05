using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public class Topping
    {
        [Key]
        public int ToppingId { get; set; }

        [Required]
        [StringLength(100)]
        public string ToppingName { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [StringLength(255)]
        public string? Image { get; set; }

        public bool Status { get; set; } = true;

        // Navigation
        public virtual ICollection<OrderDetailTopping>? OrderDetailToppings { get; set; }
    }
}