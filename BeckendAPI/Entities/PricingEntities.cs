/* =========================================================================
 * MODULE   : PricingEntities
 * DESKRIPSI: EF Core Entities Tingkat Harga (PriceLevel), Harga Grosir Bertingkat (ItemPrice), dan Riwayat Harga (PriceHistory) (snake_case).
 * ========================================================================= */
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeckendAPI.Entities
{
    // Entity Tingkat Harga Pelanggan (ECER, GROSIR, PARTAI)
    [Table("price_levels")]
    public class PriceLevel
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [MaxLength(50), Column("code")]
        public string Code { get; set; }

        [Required, MaxLength(100), Column("name")]
        public string Name { get; set; }

        [Column("description")]
        public string Description { get; set; }
    }

    // Entity Harga Grosir per Satuan & Tier Min Qty
    [Table("item_prices")]
    public class ItemPrice
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Column("item_unit_id")]
        public long ItemUnitId { get; set; }

        [ForeignKey(nameof(ItemUnitId))]
        public virtual ItemUnit ItemUnit { get; set; }

        [Column("price_level_id")]
        public long PriceLevelId { get; set; }

        [ForeignKey(nameof(PriceLevelId))]
        public virtual PriceLevel PriceLevel { get; set; }

        [Column("min_qty", TypeName = "decimal(18,4)")]
        public decimal MinQty { get; set; } = 1.0m;

        [Column("purchase_price", TypeName = "decimal(18,2)")]
        public decimal PurchasePrice { get; set; }

        [Column("selling_price", TypeName = "decimal(18,2)")]
        public decimal SellingPrice { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("updated_by")]
        public long? UpdatedBy { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    // Entity Catatan Log Fluktuasi Perubahan Harga Produk
    [Table("price_histories")]
    public class PriceHistory
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Column("item_unit_id")]
        public long ItemUnitId { get; set; }

        [ForeignKey(nameof(ItemUnitId))]
        public virtual ItemUnit ItemUnit { get; set; }

        [Column("price_level_id")]
        public long PriceLevelId { get; set; }

        [ForeignKey(nameof(PriceLevelId))]
        public virtual PriceLevel PriceLevel { get; set; }

        [Column("old_purchase_price", TypeName = "decimal(18,2)")]
        public decimal OldPurchasePrice { get; set; }

        [Column("new_purchase_price", TypeName = "decimal(18,2)")]
        public decimal NewPurchasePrice { get; set; }

        [Column("old_selling_price", TypeName = "decimal(18,2)")]
        public decimal OldSellingPrice { get; set; }

        [Column("new_selling_price", TypeName = "decimal(18,2)")]
        public decimal NewSellingPrice { get; set; }

        [Column("changed_at")]
        public DateTime ChangedAt { get; set; } = DateTime.Now;

        [Column("reason")]
        public string Reason { get; set; }

        [Column("changed_by")]
        public long? ChangedBy { get; set; }

        [ForeignKey(nameof(ChangedBy))]
        public virtual User ChangedByUser { get; set; }
    }
}
