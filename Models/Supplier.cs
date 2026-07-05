using System.ComponentModel.DataAnnotations;

namespace CoffeeShopManagement.Models
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required]
        [StringLength(200)]
        public string SupplierName { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        public bool Status { get; set; } = true;

        public virtual ICollection<ImportReceipt>? ImportReceipts { get; set; }
    }
}