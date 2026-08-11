/* =========================================================================
 * MODULE   : WarehouseDtos
 * DESKRIPSI: DTO Gudang, Stok Fisik, Kartu Stok, dan Opname Stok (snake_case).
 * ========================================================================= */
using System;
using System.Text.Json.Serialization;

namespace Shared.DTOs.Warehouse
{
    // DTO Lokasi Gudang / Toko
    public class StockLocationDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; } = true;
    }

    // DTO Total Stok Fisik Barang per Lokasi Gudang (Dalam Base Unit)
    public class InventoryStockDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("item_id")]
        public long ItemId { get; set; }

        [JsonPropertyName("item_code")]
        public string ItemCode { get; set; } = string.Empty;

        [JsonPropertyName("item_name")]
        public string ItemName { get; set; } = string.Empty;

        [JsonPropertyName("base_unit_name")]
        public string BaseUnitName { get; set; } = string.Empty;

        [JsonPropertyName("stock_location_id")]
        public long StockLocationId { get; set; }

        [JsonPropertyName("stock_location_name")]
        public string StockLocationName { get; set; } = string.Empty;

        [JsonPropertyName("qty_base_unit")]
        public decimal QtyBaseUnit { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }

    // DTO Catatan Mutasi Kartu Stok Barang (Stock Card)
    public class StockCardDto
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("logged_at")]
        public DateTime LoggedAt { get; set; }

        [JsonPropertyName("item_id")]
        public long ItemId { get; set; }

        [JsonPropertyName("item_name")]
        public string ItemName { get; set; } = string.Empty;

        [JsonPropertyName("stock_location_name")]
        public string StockLocationName { get; set; } = string.Empty;

        [JsonPropertyName("reference_type")]
        public string ReferenceType { get; set; } = string.Empty;

        [JsonPropertyName("reference_number")]
        public string ReferenceNumber { get; set; }

        [JsonPropertyName("unit_name")]
        public string UnitName { get; set; } = string.Empty;

        [JsonPropertyName("qty_transacted")]
        public decimal QtyTransacted { get; set; }

        [JsonPropertyName("qty_in_base")]
        public decimal QtyInBase { get; set; }

        [JsonPropertyName("qty_out_base")]
        public decimal QtyOutBase { get; set; }

        [JsonPropertyName("balance_base")]
        public decimal BalanceBase { get; set; }

        [JsonPropertyName("created_by_name")]
        public string CreatedByName { get; set; }
    }

    // DTO Payload Penyesuaian Stok Opname Gudang
    public class StockAdjustmentDto
    {
        [JsonPropertyName("item_id")]
        public long ItemId { get; set; }

        [JsonPropertyName("stock_location_id")]
        public long StockLocationId { get; set; }

        [JsonPropertyName("actual_qty_base_unit")]
        public decimal ActualQtyBaseUnit { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }
}
