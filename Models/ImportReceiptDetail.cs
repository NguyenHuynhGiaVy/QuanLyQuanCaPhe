using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public class ImportReceiptDetail
    {
        [Key]
        public int ReceiptDetailId { get; set; }

        [Required]
        public int ReceiptId { get; set; }

        [Required]
        public int IngredientId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public virtual ImportReceipt? ImportReceipt { get; set; }

        public virtual Ingredient? Ingredient { get; set; }
    }
}