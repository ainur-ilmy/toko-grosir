/* =========================================================================
 * MODULE   : ItemEntities
 * DESKRIPSI: EF Core Entities Katalog Barang, Multi-Satuan, Barcode, Kategori, dan Unit (snake_case).
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Enums;

namespace BeckendAPI.Entities
{
    // Entity Kategori Utama Barang
    [Table("categories")]
    public class Category
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [MaxLength(50), Column("code")]
        public string Code { get; set; }

        [Column("parent_id")]
        public long? ParentId { get; set; }

        [ForeignKey(nameof(ParentId))]
        public virtual Category Parent { get; set; }

        [Required, MaxLength(150), Column("name")]
        public string Name { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_by")]
        public long? CreatedBy { get; set; }

        [Column("updated_by")]
        public long? UpdatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<SubCategory> SubCategories { get; set; } = new List<SubCategory>();
        public virtual ICollection<Item> Items { get; set; } = new List<Item>();
    }

    // Entity Sub-Kategori Barang
    [Table("sub_categories")]
    public class SubCategory
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Column("category_id")]
        public long CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }

        [Required, MaxLength(150), Column("name")]
        public string Name { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_by")]
        public long? CreatedBy { get; set; }

        [Column("updated_by")]
        public long? UpdatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Item> Items { get; set; } = new List<Item>();
    }

    // Entity Satuan Kemasan Unit
    [Table("units")]
    public class Unit
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(50), Column("name")]
        public string Name { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }

    // Entity Katalog Barang Master
    [Table("items")]
    public class Item
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Required, MaxLength(100), Column("code")]
        public string Code { get; set; }

        [Required, MaxLength(255), Column("name")]
        public string Name { get; set; }

        [Column("alias_name_1")]
        public string AliasName1 { get; set; }

        [Column("alias_name_2")]
        public string AliasName2 { get; set; }

        [Column("category_id")]
        public long? CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }

        [Column("sub_category_id")]
        public long? SubCategoryId { get; set; }

        [ForeignKey(nameof(SubCategoryId))]
        public virtual SubCategory SubCategory { get; set; }

        [Column("rack_location")]
        public string RackLocation { get; set; }

        [Column("size")]
        public string Size { get; set; }

        [Column("color")]
        public string Color { get; set; }

        [Column("status")]
        public ItemStatus Status { get; set; } = ItemStatus.Ready;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_by")]
        public long? CreatedBy { get; set; }

        [Column("updated_by")]
        public long? UpdatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<ItemUnit> ItemUnits { get; set; } = new List<ItemUnit>();
    }

    // Entity Satuan Kemasan Barang (Multi-Unit)
    [Table("item_units")]
    public class ItemUnit
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Column("item_id")]
        public long ItemId { get; set; }

        [ForeignKey(nameof(ItemId))]
        public virtual Item Item { get; set; }

        [Column("unit_id")]
        public long UnitId { get; set; }

        [ForeignKey(nameof(UnitId))]
        public virtual Unit Unit { get; set; }

        [Column("conversion_value", TypeName = "decimal(10,4)")]
        public decimal ConversionValue { get; set; } = 1.0m;

        [Column("is_base_unit")]
        public bool IsBaseUnit { get; set; } = false;

        [Column("min_stock")]
        public int MinStock { get; set; } = 0;

        [Column("max_stock")]
        public int MaxStock { get; set; } = 0;

        [Column("created_by")]
        public long? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<ItemUnitBarcode> Barcodes { get; set; } = new List<ItemUnitBarcode>();
        public virtual ICollection<ItemPrice> Prices { get; set; } = new List<ItemPrice>();
    }

    // Entity Barcode Satuan Kemasan Produk
    [Table("item_unit_barcodes")]
    public class ItemUnitBarcode
    {
        [Key, Column("id")]
        public long Id { get; set; }

        [Column("item_unit_id")]
        public long ItemUnitId { get; set; }

        [ForeignKey(nameof(ItemUnitId))]
        public virtual ItemUnit ItemUnit { get; set; }

        [Required, MaxLength(100), Column("barcode")]
        public string Barcode { get; set; }

        [Column("is_main")]
        public bool IsMain { get; set; } = false;
    }
}
