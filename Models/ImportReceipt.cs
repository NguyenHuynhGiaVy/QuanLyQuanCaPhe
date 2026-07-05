using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CoffeeShopManagement.Models
{
    public class ImportReceipt
    {
        [Key]
        public int ReceiptId { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        public DateTime ImportDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public virtual Supplier? Supplier { get; set; }

        public virtual Employee? Employee { get; set; }

        public virtual ICollection<ImportReceiptDetail>? ImportReceiptDetails { get; set; }
    }
}