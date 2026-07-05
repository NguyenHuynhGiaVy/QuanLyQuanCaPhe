using CoffeeShopManagement.Models.Enum;
using System.ComponentModel.DataAnnotations;

namespace CoffeeShopManagement.Models
{
    public class Table
    {
        [Key]
        public int TableId { get; set; }

        [Required(ErrorMessage = "Tên bàn không được để trống")]
        [StringLength(50)]
        public string TableName { get; set; } = string.Empty;

        [Range(1, 20)]
        public int Capacity { get; set; }

        [Required]
        public TableStatus Status { get; set; } = TableStatus.Empty;

        [StringLength(50)]
        public string Area { get; set; } = "Tầng 1";

        [StringLength(255)]
        public string? QRCode { get; set; }

        public bool IsActive { get; set; }

        public virtual ICollection<Order>? Orders { get; set; }
    }
    public enum TableStatus
    {
        Empty = 0,
        Serving = 1,
        Reserved = 2,
        Cleaning = 3
    }
}