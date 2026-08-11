/* =========================================================================
 * MODULE   : ItemDtos
 * DESKRIPSI: DTO katalog barang master, multi-satuan, dan barcode kemasan (snake_case).
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Shared.DTOs.MasterBarang
{
    // DTO detail barang katalog master
    public class ItemDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("alias_name_1")]
        public string AliasName1 { get; set; }

        [JsonPropertyName("alias_name_2")]
        public string AliasName2 { get; set; }

        [JsonPropertyName("category_id")]
        public long? CategoryId { get; set; }

        [JsonPropertyName("category_name")]
        public string CategoryName { get; set; }

        [JsonPropertyName("sub_category_id")]
        public long? SubCategoryId { get; set; }

        [JsonPropertyName("sub_category_name")]
        public string SubCategoryName { get; set; }

        [JsonPropertyName("base_unit_id")]
        public long? BaseUnitId { get; set; }

        [JsonPropertyName("base_unit_name")]
        public string BaseUnitName { get; set; }

        [JsonPropertyName("min_stock")]
        public decimal? MinStock { get; set; }

        [JsonPropertyName("max_stock")]
        public decimal? MaxStock { get; set; }

        [JsonPropertyName("rack_location")]
        public string RackLocation { get; set; }

        [JsonPropertyName("size")]
        public string Size { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = "READY";

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;

        [JsonPropertyName("item_units")]
        public List<ItemUnitDto> ItemUnits { get; set; } = new List<ItemUnitDto>();

        [JsonPropertyName("created_at")]
        public DateTime? CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }

    // DTO pembuatan barang baru
    public class CreateItemDto
    {
        [JsonPropertyName("code")]
        public string Code { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("alias_name_1")]
        public string AliasName1 { get; set; }

        [JsonPropertyName("alias_name_2")]
        public string AliasName2 { get; set; }

        [JsonPropertyName("category_id")]
        public long? CategoryId { get; set; }

        [JsonPropertyName("sub_category_id")]
        public long? SubCategoryId { get; set; }

        [JsonPropertyName("rack_location")]
        public string RackLocation { get; set; }

        [JsonPropertyName("size")]
        public string Size { get; set; }

        [JsonPropertyName("color")]
        public string Color { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = "READY";

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;

        [JsonPropertyName("base_unit_id")]
        public long? BaseUnitId { get; set; }

        [JsonPropertyName("min_stock")]
        public decimal? MinStock { get; set; }

        [JsonPropertyName("max_stock")]
        public decimal? MaxStock { get; set; }

        [JsonPropertyName("units")]
        public List<CreateItemUnitDto> Units { get; set; }

        [JsonPropertyName("item_units")]
        public List<CreateItemUnitDto> ItemUnits { get; set; }
    }

    // DTO pembaruan data barang
    public class UpdateItemDto : CreateItemDto { }

    // DTO satuan produk barang (Multi-Unit)
    public class ItemUnitDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("item_id")]
        public long ItemId { get; set; }

        [JsonPropertyName("unit_id")]
        public long UnitId { get; set; }

        [JsonPropertyName("unit_name")]
        public string UnitName { get; set; } = string.Empty;

        [JsonPropertyName("conversion_value")]
        public decimal ConversionValue { get; set; } = 1.0m;

        [JsonPropertyName("is_base_unit")]
        public bool IsBaseUnit { get; set; }

        [JsonPropertyName("min_stock")]
        public decimal MinStock { get; set; }

        [JsonPropertyName("max_stock")]
        public decimal MaxStock { get; set; }

        [JsonPropertyName("barcodes")]
        public List<ItemUnitBarcodeDto> Barcodes { get; set; } = new List<ItemUnitBarcodeDto>();
    }

    // DTO payload pembuat satuan produk
    public class CreateItemUnitDto
    {
        [JsonPropertyName("unit_id")]
        public long UnitId { get; set; }

        [JsonPropertyName("conversion_value")]
        public decimal ConversionValue { get; set; } = 1.0m;

        [JsonPropertyName("conversion_factor")]
        public decimal ConversionFactor { get; set; } = 1.0m;

        [JsonPropertyName("is_base_unit")]
        public bool IsBaseUnit { get; set; }

        [JsonPropertyName("min_stock")]
        public decimal MinStock { get; set; }

        [JsonPropertyName("max_stock")]
        public decimal MaxStock { get; set; }

        [JsonPropertyName("barcode")]
        public string Barcode { get; set; }

        [JsonPropertyName("barcodes")]
        public List<object> RawBarcodes { get; set; }

        [JsonPropertyName("prices")]
        public List<CreateItemPriceDto> Prices { get; set; }
    }

    // DTO harga grosir bertingkat per satuan
    public class CreateItemPriceDto
    {
        [JsonPropertyName("price_level_id")]
        public long PriceLevelId { get; set; }

        [JsonPropertyName("min_qty")]
        public decimal MinQty { get; set; } = 1.0m;

        [JsonPropertyName("purchase_price")]
        public decimal PurchasePrice { get; set; }

        [JsonPropertyName("selling_price")]
        public decimal SellingPrice { get; set; }
    }

    // DTO barcode satuan kemasan produk
    public class ItemUnitBarcodeDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("item_unit_id")]
        public long ItemUnitId { get; set; }

        [JsonPropertyName("barcode")]
        public string Barcode { get; set; } = string.Empty;

        [JsonPropertyName("is_main")]
        public bool IsMain { get; set; }
    }
}
