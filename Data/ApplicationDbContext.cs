using CoffeeShopManagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Data
{
    public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        //========================
        // MENU
        //========================
        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<Size> Sizes { get; set; }

        public DbSet<Topping> Toppings { get; set; }

        public DbSet<ProductVariant> ProductVariants { get; set; }

        //========================
        // CAFE
        //========================
        public DbSet<Table> Tables { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Employee> Employees { get; set; }

        //========================
        // ORDER
        //========================
        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderDetail> OrderDetails { get; set; }

        public DbSet<OrderDetailTopping> OrderDetailToppings { get; set; }

        //========================
        // PAYMENT
        //========================
        public DbSet<PaymentMethod> PaymentMethods { get; set; }

        public DbSet<Payment> Payments { get; set; }

        //========================
        // PROMOTION
        //========================
        public DbSet<Promotion> Promotions { get; set; }

        public DbSet<Voucher> Vouchers { get; set; }

        //========================
        // INVENTORY
        //========================
        public DbSet<Supplier> Suppliers { get; set; }

        public DbSet<Ingredient> Ingredients { get; set; }

        public DbSet<ImportReceipt> ImportReceipts { get; set; }

        public DbSet<ImportReceiptDetail> ImportReceiptDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //--------------------------------------------------
            // Decimal
            //--------------------------------------------------

            builder.Entity<Product>()
                .Property(x => x.BasePrice)
                .HasColumnType("decimal(18,2)");

            builder.Entity<ProductVariant>()
                .Property(x => x.Price)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Size>()
                .Property(x => x.PriceAdjustment)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Topping>()
                .Property(x => x.Price)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Employee>()
                .Property(x => x.Salary)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Order>()
                .Property(x => x.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Order>()
                .Property(x => x.Discount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Order>()
                .Property(x => x.VAT)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Order>()
                .Property(x => x.FinalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<OrderDetail>()
                .Property(x => x.UnitPrice)
                .HasColumnType("decimal(18,2)");

            builder.Entity<OrderDetail>()
                .Property(x => x.SubTotal)
                .HasColumnType("decimal(18,2)");

            builder.Entity<OrderDetailTopping>()
                .Property(x => x.Price)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Payment>()
                .Property(x => x.Amount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Promotion>()
                .Property(x => x.DiscountValue)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Voucher>()
                .Property(x => x.DiscountValue)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Ingredient>()
                .Property(x => x.Quantity)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Ingredient>()
                .Property(x => x.MinimumQuantity)
                .HasColumnType("decimal(18,2)");

            builder.Entity<ImportReceipt>()
                .Property(x => x.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<ImportReceiptDetail>()
                .Property(x => x.Quantity)
                .HasColumnType("decimal(18,2)");

            builder.Entity<ImportReceiptDetail>()
                .Property(x => x.UnitPrice)
                .HasColumnType("decimal(18,2)");

            //--------------------------------------------------
            // Category
            //--------------------------------------------------

            builder.Entity<Category>()
                .HasMany(x => x.Products)
                .WithOne(x => x.Category)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            //--------------------------------------------------
            // Product
            //--------------------------------------------------

            builder.Entity<Product>()
                .HasMany(x => x.ProductImages)
                .WithOne(x => x.Product)
                .HasForeignKey(x => x.ProductId);

            builder.Entity<Product>()
                .HasMany(x => x.ProductVariants)
                .WithOne(x => x.Product)
                .HasForeignKey(x => x.ProductId);

            //--------------------------------------------------
            // Variant
            //--------------------------------------------------

            builder.Entity<ProductVariant>()
                .HasOne(x => x.Size)
                .WithMany(x => x.ProductVariants)
                .HasForeignKey(x => x.SizeId);

            //--------------------------------------------------
            // Customer
            //--------------------------------------------------

            builder.Entity<Customer>()
                .HasMany(x => x.Orders)
                .WithOne(x => x.Customer)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.SetNull);

            //--------------------------------------------------
            // Employee
            //--------------------------------------------------

            builder.Entity<Employee>()
                .HasMany(x => x.Orders)
                .WithOne(x => x.Employee)
                .HasForeignKey(x => x.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);

            //--------------------------------------------------
            // Table
            //--------------------------------------------------

            builder.Entity<Table>()
                .HasMany(x => x.Orders)
                .WithOne(x => x.Table)
                .HasForeignKey(x => x.TableId)
                .OnDelete(DeleteBehavior.SetNull);

            //--------------------------------------------------
            // Order
            //--------------------------------------------------

            builder.Entity<Order>()
                .HasMany(x => x.OrderDetails)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId);

            builder.Entity<Order>()
                .HasMany(x => x.Payments)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId);

            //--------------------------------------------------
            // Order Detail
            //--------------------------------------------------

            builder.Entity<OrderDetail>()
                .HasMany(x => x.OrderDetailToppings)
                .WithOne(x => x.OrderDetail)
                .HasForeignKey(x => x.OrderDetailId)
                .OnDelete(DeleteBehavior.Cascade);   // Giữ Cascade vì đây là bảng con

            builder.Entity<OrderDetail>()
                .HasOne(x => x.ProductVariant)
                .WithMany(x => x.OrderDetails)
                .HasForeignKey(x => x.VariantId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<OrderDetail>()
                .HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Entity<OrderDetail>()
                .HasOne(x => x.Order)
                .WithMany(x => x.OrderDetails)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            //--------------------------------------------------
            // Topping
            //--------------------------------------------------

            builder.Entity<OrderDetailTopping>()
                .HasOne(x => x.Topping)
                .WithMany(x => x.OrderDetailToppings)
                .HasForeignKey(x => x.ToppingId);

            //--------------------------------------------------
            // Payment
            //--------------------------------------------------

            builder.Entity<Payment>()
                .HasOne(x => x.PaymentMethod)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.PaymentMethodId);

            //--------------------------------------------------
            // Supplier
            //--------------------------------------------------

            builder.Entity<Supplier>()
                .HasMany(x => x.ImportReceipts)
                .WithOne(x => x.Supplier)
                .HasForeignKey(x => x.SupplierId);

            //--------------------------------------------------
            // Receipt
            //--------------------------------------------------

            builder.Entity<ImportReceipt>()
                .HasMany(x => x.ImportReceiptDetails)
                .WithOne(x => x.ImportReceipt)
                .HasForeignKey(x => x.ReceiptId);

            //--------------------------------------------------
            // Ingredient
            //--------------------------------------------------

            builder.Entity<ImportReceiptDetail>()
                .HasOne(x => x.Ingredient)
                .WithMany(x => x.ImportReceiptDetails)
                .HasForeignKey(x => x.IngredientId);

            //--------------------------------------------------
            // Index
            //--------------------------------------------------

            builder.Entity<Product>()
                .HasIndex(x => x.ProductCode)
                .IsUnique();

            builder.Entity<Order>()
                .HasIndex(x => x.OrderCode)
                .IsUnique();

            builder.Entity<Voucher>()
                .HasIndex(x => x.VoucherCode)
                .IsUnique();
        }
    }
}