/* =========================================================================
 * MODULE   : AppDbContext
 * DESKRIPSI: DbContext utama Entity Framework Core untuk database MySQL toko_grosir_db (snake_case).
 * PETUNJUK : Mendaftarkan seluruh DbSet<T> dan konfigurasi Fluent API relasi antar-tabel.
 * ========================================================================= */
using System;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using BeckendAPI.Entities;
using Shared.Enums;

namespace BeckendAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // User & Access Control
        public DbSet<User> Users { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        // Master Barang & Kategori Satuan
        public DbSet<Category> Categories { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<ItemUnit> ItemUnits { get; set; }
        public DbSet<ItemUnitBarcode> ItemUnitBarcodes { get; set; }

        // Wholesale Pricing
        public DbSet<PriceLevel> PriceLevels { get; set; }
        public DbSet<ItemPrice> ItemPrices { get; set; }
        public DbSet<PriceHistory> PriceHistories { get; set; }

        // Customer & Supplier
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        // Warehouse & Logistics
        public DbSet<StockLocation> StockLocations { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<StockCard> StockCards { get; set; }

        // Purchasing
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        public DbSet<PurchasePayment> PurchasePayments { get; set; }
        public DbSet<PurchaseReturn> PurchaseReturns { get; set; }
        public DbSet<PurchaseReturnDetail> PurchaseReturnDetails { get; set; }

        // Sales & POS
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetail> SaleDetails { get; set; }
        public DbSet<CustomerReceivable> CustomerReceivables { get; set; }
        public DbSet<SalesPayment> SalesPayments { get; set; }
        public DbSet<SalesReturn> SalesReturns { get; set; }
        public DbSet<SalesReturnDetail> SalesReturnDetails { get; set; }

        // System Settings
        public DbSet<Setting> Settings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Konversi otomatis seluruh nama tabel & kolom EF Core ke format snake_case
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                var tableName = entity.GetTableName();
                if (!string.IsNullOrEmpty(tableName))
                {
                    entity.SetTableName(ToSnakeCase(tableName));
                }

                foreach (var property in entity.GetProperties())
                {
                    var columnName = property.GetColumnName();
                    if (!string.IsNullOrEmpty(columnName))
                    {
                        property.SetColumnName(ToSnakeCase(columnName));
                    }
                }
            }

            // Configure Enum string / int storage
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .HasConversion<string>();

            modelBuilder.Entity<RolePermission>()
                .Property(rp => rp.Role)
                .HasConversion<string>();

            modelBuilder.Entity<Item>()
                .Property(i => i.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Purchase>()
                .Property(p => p.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Purchase>()
                .Property(p => p.PaymentStatus)
                .HasConversion<string>();

            modelBuilder.Entity<PurchaseReturn>()
                .Property(pr => pr.RefundType)
                .HasConversion<string>();

            modelBuilder.Entity<Sale>()
                .Property(s => s.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Sale>()
                .Property(s => s.PaymentStatus)
                .HasConversion<string>();

            modelBuilder.Entity<CustomerReceivable>()
                .Property(cr => cr.Status)
                .HasConversion<string>();

            modelBuilder.Entity<SalesReturn>()
                .Property(sr => sr.RefundType)
                .HasConversion<string>();

            modelBuilder.Entity<StockCard>()
                .Property(sc => sc.ReferenceType)
                .HasConversion<string>();

            // Configure Non-Unique Index for fast searching (Memungkinkan 1 barcode dipakai di multiple unit)
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Item>().HasIndex(i => i.Code).IsUnique();
            modelBuilder.Entity<ItemUnitBarcode>().HasIndex(b => b.Barcode); // Non-unique agar 1 barcode bisa merelasi ke banyak satuan unit
            modelBuilder.Entity<PriceLevel>().HasIndex(pl => pl.Name).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.Code).IsUnique();
            modelBuilder.Entity<Supplier>().HasIndex(s => s.Code).IsUnique();
            modelBuilder.Entity<Inventory>().HasIndex(inv => new { inv.ItemId, inv.StockLocationId }).IsUnique();
            modelBuilder.Entity<Purchase>().HasIndex(p => p.PurchaseNumber).IsUnique();
            modelBuilder.Entity<Sale>().HasIndex(s => s.InvoiceNumber).IsUnique();
            modelBuilder.Entity<PaymentMethod>().HasIndex(pm => pm.Code).IsUnique();
            modelBuilder.Entity<Setting>().HasIndex(st => st.Key).IsUnique();

            // Seed Default Master Data
            SeedData(modelBuilder);
        }

        private static string ToSnakeCase(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            var startUnderscores = Regex.Match(input, @"^_+");
            return startUnderscores + Regex.Replace(input, @"([a-z0-9])([A-Z])", "$1_$2").ToLower();
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            string passwordHash = BCrypt.Net.BCrypt.HashPassword("password123");

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "sa", FullName = "Super Administrator", PasswordHash = passwordHash, Role = UserRole.SuperAdmin, IsActive = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new User { Id = 2, Username = "kasir", FullName = "Kasir Toko 1", PasswordHash = passwordHash, Role = UserRole.Kasir, IsActive = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new User { Id = 3, Username = "gudang", FullName = "Staff Gudang", PasswordHash = passwordHash, Role = UserRole.Gudang, IsActive = true, CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
            );

            modelBuilder.Entity<PriceLevel>().HasData(
                new PriceLevel { Id = 1, Code = "ECER", Name = "ECER", Description = "Harga Eceran Konsumen Umum" },
                new PriceLevel { Id = 2, Code = "GROSIR", Name = "GROSIR", Description = "Harga Grosir Toko / Reseller" },
                new PriceLevel { Id = 3, Code = "PARTAI", Name = "PARTAI", Description = "Harga Partai Pembelian Jumlah Besar" }
            );

            modelBuilder.Entity<StockLocation>().HasData(
                new StockLocation { Id = 1, Code = "TOKO", Name = "TOKO", IsActive = true },
                new StockLocation { Id = 2, Code = "GUDANG", Name = "GUDANG UTAMA", IsActive = true }
            );

            modelBuilder.Entity<PaymentMethod>().HasData(
                new PaymentMethod { Id = 1, Code = "CASH", Name = "Tunai (Cash)", IsActive = true },
                new PaymentMethod { Id = 2, Code = "QRIS", Name = "QRIS / E-Wallet", IsActive = true },
                new PaymentMethod { Id = 3, Code = "BANK_TRANSFER", Name = "Transfer Bank", IsActive = true }
            );

            modelBuilder.Entity<Setting>().HasData(
                new Setting { Id = 1, Key = "store_name", Value = "TOKO GROSIR REZEKI", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Setting { Id = 2, Key = "store_address", Value = "Jl. Pasar Grosir No. 88, Jakarta", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now },
                new Setting { Id = 3, Key = "store_phone", Value = "081234567890", CreatedAt = DateTime.Now, UpdatedAt = DateTime.Now }
            );
        }
    }
}
