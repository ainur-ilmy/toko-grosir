/* =========================================================================
 * MODULE   : WholesalePricingModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.UserManagement.Models;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Models
{
    public class PriceLevelModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        private string _code;

        [JsonPropertyName("code")]
        public string Code
        {
            get => !string.IsNullOrEmpty(_code) ? _code : Name;
            set => _code = value;
        }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }
    }

    public class PriceLevelRequest
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }
    }

    public class ItemPriceResponseModel
    {
        [JsonPropertyName("prices")]
        public List<ItemPriceModel> Prices { get; set; } = new List<ItemPriceModel>();
    }

    public class ItemPriceModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("unit_name")]
        public string UnitName { get; set; }

        [JsonPropertyName("item_unit")]
        public ItemUnitModel ItemUnit { get; set; }

        public string UnitNameDisplay => !string.IsNullOrEmpty(UnitName) ? UnitName : (ItemUnit?.Unit?.Name ?? "");

        [JsonPropertyName("price_level_id")]
        public int PriceLevelId { get; set; }

        [JsonPropertyName("price_level_name")]
        public string PriceLevelName { get; set; }

        [JsonPropertyName("price_level")]
        public PriceLevelModel PriceLevel { get; set; }

        public string PriceLevelNameDisplay => !string.IsNullOrEmpty(PriceLevelName) ? PriceLevelName : (PriceLevel?.Name ?? "");

        [JsonPropertyName("min_qty")]
        public decimal MinQty { get; set; }

        [JsonPropertyName("unit_price")]
        public decimal UnitPrice { get; set; }

        [JsonPropertyName("selling_price")]
        public decimal SellingPrice { get; set; }

        public decimal SellingPriceDisplay => SellingPrice != 0 ? SellingPrice : UnitPrice;

        [JsonPropertyName("purchase_price")]
        public decimal PurchasePrice { get; set; }
    }

    public class ItemPriceRequest
    {
        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("price_level_id")]
        public int PriceLevelId { get; set; }

        [JsonPropertyName("min_qty")]
        public decimal MinQty { get; set; }

        [JsonPropertyName("purchase_price")]
        public decimal PurchasePrice { get; set; }

        [JsonPropertyName("selling_price")]
        public decimal SellingPrice { get; set; }

        [JsonPropertyName("unit_price")]
        public decimal UnitPrice { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }

    public class PriceHistoryModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("item_name")]
        public string ItemName { get; set; }

        [JsonPropertyName("unit_name")]
        public string UnitName { get; set; }

        [JsonPropertyName("item_unit")]
        public ItemUnitModel ItemUnit { get; set; }

        public string ItemNameDisplay => !string.IsNullOrEmpty(ItemName) ? ItemName : (ItemUnit?.Item?.Name ?? "");
        public string UnitNameDisplay => !string.IsNullOrEmpty(UnitName) ? UnitName : (ItemUnit?.Unit?.Name ?? "");

        [JsonPropertyName("price_level")]
        public PriceLevelModel PriceLevel { get; set; }

        [JsonPropertyName("price_type")]
        public string PriceType { get; set; }

        public string PriceTypeDisplay => !string.IsNullOrEmpty(PriceType) ? PriceType : (PriceLevel?.Name ?? "Jual");

        [JsonPropertyName("old_price")]
        public decimal OldPrice { get; set; }

        [JsonPropertyName("old_selling_price")]
        public decimal OldSellingPrice { get; set; }

        public decimal OldPriceDisplay => OldPrice != 0 ? OldPrice : OldSellingPrice;

        [JsonPropertyName("new_price")]
        public decimal NewPrice { get; set; }

        [JsonPropertyName("new_selling_price")]
        public decimal NewSellingPrice { get; set; }

        public decimal NewPriceDisplay => NewPrice != 0 ? NewPrice : NewSellingPrice;

        [JsonPropertyName("changed_by_name")]
        public string ChangedByName { get; set; }

        [JsonPropertyName("changed_by")]
        public UserManagementModel ChangedBy { get; set; }

        public string ChangedByNameDisplay => !string.IsNullOrEmpty(ChangedByName) ? ChangedByName : (ChangedBy?.Name ?? "Kasir/Admin");

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("changed_at")]
        public string ChangedAt { get; set; }

        public string ChangedAtDisplay => !string.IsNullOrEmpty(CreatedAt) ? CreatedAt : ChangedAt;

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }
}
