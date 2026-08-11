/* =========================================================================
 * MODULE   : PricingDtos
 * DESKRIPSI: DTO Tingkat Harga, Harga Grosir Bertingkat, dan Riwayat Perubahan Harga (snake_case).
 * ========================================================================= */
using System;
using System.Text.Json.Serialization;

namespace Shared.DTOs.WholesalePricing
{
    // DTO Tingkat Harga Pelanggan (ECER, GROSIR, PARTAI)
    public class PriceLevelDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; }
    }

    // DTO Harga Grosir per Satuan & Tier Kuantitas Belanja
    public class ItemPriceDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("item_unit_id")]
        public long ItemUnitId { get; set; }

        [JsonPropertyName("price_level_id")]
        public long PriceLevelId { get; set; }

        [JsonPropertyName("price_level_name")]
        public string PriceLevelName { get; set; }

        [JsonPropertyName("min_qty")]
        public decimal MinQty { get; set; } = 1.0m;

        [JsonPropertyName("purchase_price")]
        public decimal PurchasePrice { get; set; }

        [JsonPropertyName("selling_price")]
        public decimal SellingPrice { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;
    }

    // DTO Payload Pembaruan Harga Grosir
    public class UpdateItemPriceDto
    {
        [JsonPropertyName("item_unit_id")]
        public long ItemUnitId { get; set; }

        [JsonPropertyName("price_level_id")]
        public long PriceLevelId { get; set; }

        [JsonPropertyName("min_qty")]
        public decimal MinQty { get; set; } = 1.0m;

        [JsonPropertyName("purchase_price")]
        public decimal PurchasePrice { get; set; }

        [JsonPropertyName("selling_price")]
        public decimal SellingPrice { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }

    // DTO Catatan Riwayat Fluktuasi Perubahan Harga Barang (Price History)
    public class PriceHistoryDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("item_unit_id")]
        public long ItemUnitId { get; set; }

        [JsonPropertyName("item_name")]
        public string ItemName { get; set; }

        [JsonPropertyName("unit_name")]
        public string UnitName { get; set; }

        [JsonPropertyName("price_level_name")]
        public string PriceLevelName { get; set; }

        [JsonPropertyName("old_purchase_price")]
        public decimal OldPurchasePrice { get; set; }

        [JsonPropertyName("new_purchase_price")]
        public decimal NewPurchasePrice { get; set; }

        [JsonPropertyName("old_selling_price")]
        public decimal OldSellingPrice { get; set; }

        [JsonPropertyName("new_selling_price")]
        public decimal NewSellingPrice { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("changed_by_name")]
        public string ChangedByName { get; set; }

        [JsonPropertyName("changed_at")]
        public DateTime ChangedAt { get; set; }
    }
}
