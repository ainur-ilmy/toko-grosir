/* =========================================================================
 * MODULE   : WarehouseEntities
 * DESKRIPSI: EF Core Entities Gudang (StockLocation), Total Stok Fisik (Inventory), dan Kartu Stok (StockCard) (snake_case).
 * ========================================================================= */
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Enums;

namespace BeckendAPI.Entities
{
    // Entity Lokasi Gudang / Toko
    [Table("stock_locations")]
    public class StockLocation
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [MaxLength(50), Column("code")]
        public string Code { get; set; }

        [Required, MaxLength(100), Column("name")]
        public string Name { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }

    // Entity Stok Fisik Barang per Gudang
    [Table("inventories")]
    public class Inventory
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Column("item_id")]
        public long ItemId { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }

        [Column("stock_location_id")]
        public long StockLocationId { get; set; }

        [ForeignKey(nameof(StockLocationId))]
        public virtual StockLocation StockLocation { get; set; }

        [Column("qty_base_unit", TypeName = "decimal(18,4)")]
        public decimal QtyBaseUnit { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    // Entity Mutasi Kartu Stok Barang
    [Table("stock_cards")]
    public class StockCard
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Column("logged_at")]
        public DateTime LoggedAt { get; set; } = DateTime.Now;

        [Column("item_id")]
        public long ItemId { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }

        [Column("item_unit_id")]
        public long? ItemUnitId { get; set; }

        [ForeignKey(nameof(ItemUnitId))]
        public virtual ItemUnit ItemUnit { get; set; }

        [Column("stock_location_id")]
        public long StockLocationId { get; set; }

        [ForeignKey(nameof(StockLocationId))]
        public virtual StockLocation StockLocation { get; set; }

        [Required, Column("reference_type")]
        public StockReferenceType ReferenceType { get; set; }

        [MaxLength(100), Column("reference_number")]
        public string ReferenceNumber { get; set; }

        [Column("unit_id")]
        public long UnitId { get; set; }

        [ForeignKey(nameof(UnitId))]
        public virtual Unit Unit { get; set; }

        [Column("conversion_value_snapshot", TypeName = "decimal(10,4)")]
        public decimal ConversionValueSnapshot { get; set; } = 1.0m;

        [Column("qty_transacted", TypeName = "decimal(18,4)")]
        public decimal QtyTransacted { get; set; }

        [Column("qty_in_base", TypeName = "decimal(18,4)")]
        public decimal QtyInBase { get; set; }

        [Column("qty_out_base", TypeName = "decimal(18,4)")]
        public decimal QtyOutBase { get; set; }

        [Column("balance_base", TypeName = "decimal(18,4)")]
        public decimal BalanceBase { get; set; }

        [Column("created_by")]
        public long? CreatedBy { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User CreatedByUser { get; set; }
    }
}
