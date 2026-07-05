using CoffeeShopManagement.Models;

namespace CoffeeShopManagement.ViewModels
{
    public class POSViewModel
    {
        public List<Table> Tables { get; set; } = new();

        public List<Category> Categories { get; set; } = new();

        public List<Product> Products { get; set; } = new();

        public List<CartItemViewModel> Cart { get; set; } = new();

        public decimal GrandTotal
        {
            get
            {
                return Cart.Sum(x => x.Total);
            }
        }

        public int? CurrentTableId { get; set; }

        public int? CategoryId { get; set; }

        public string Keyword { get; set; } = "";

        public decimal SubTotal { get; set; }

        public decimal Discount { get; set; }

        public decimal VAT { get; set; }

        public List<Size> Sizes { get; set; } = new();

        public List<Topping> Toppings { get; set; } = new();
    }
}