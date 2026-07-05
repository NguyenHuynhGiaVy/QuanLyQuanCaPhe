namespace CoffeeShopManagement.ViewModels
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = "";

        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public string? ImageUrl { get; set; }

        public string? SizeName { get; set; }

        public string? ToppingText { get; set; }

        public string? Note { get; set; }
        public decimal Total
        {
            get
            {
                return Price * Quantity;
            }
        }
    }
}