/* =========================================================================
 * MODULE   : WarehouseModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TokoGrosirDesktop.Modules.MasterBarang.Models;

namespace TokoGrosirDesktop.Modules.Warehouse.Models
{
    public class WarehouseModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("code")]
        public string JsonCode { get; set; }

        [JsonIgnore]
        public string Code => !string.IsNullOrEmpty(JsonCode) ? JsonCode : (Name != null ? Name : $"GUDANG-{Id}");

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("address")]
        public string JsonAddress { get; set; }

        [JsonIgnore]
        public string Address => !string.IsNullOrEmpty(JsonAddress) ? JsonAddress : (!string.IsNullOrEmpty(Description) ? Description : "-");
    }

    public class WarehouseRequest
    {
        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("address")]
        public string Address { get; set; }
    }

    public class InventoryStockModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("item_id")]
        public int ItemId { get; set; }

        [JsonPropertyName("item_code")]
        public string ItemCode { get; set; }

        [JsonPropertyName("item_name")]
        public string ItemName { get; set; }

        [JsonPropertyName("warehouse_id")]
        public int WarehouseId { get; set; }

        [JsonPropertyName("stock_location_id")]
        public int StockLocationId { get; set; }

        [JsonPropertyName("warehouse_name")]
        public string WarehouseName { get; set; }

        [JsonPropertyName("base_unit_name")]
        public string JsonBaseUnitName { get; set; }

        [JsonIgnore]
        public string BaseUnitName
        {
            get
            {
                if (!string.IsNullOrEmpty(JsonBaseUnitName)) return JsonBaseUnitName;
                if (Item != null && Item.ItemUnits != null)
                {
                    var baseUnit = Item.ItemUnits.Find(u => u.IsBaseUnit) ?? (Item.ItemUnits.Count > 0 ? Item.ItemUnits[0] : null);
                    if (baseUnit != null && !string.IsNullOrEmpty(baseUnit.UnitNameDisplay)) return baseUnit.UnitNameDisplay;
                }
                return "PCS";
            }
        }

        [JsonPropertyName("current_stock")]
        public decimal CurrentStock { get; set; }

        [JsonPropertyName("qty_base_unit")]
        public decimal QtyBaseUnit { get; set; }

        [JsonPropertyName("min_stock")]
        public decimal MinStock { get; set; }

        [JsonPropertyName("max_stock")]
        public decimal MaxStock { get; set; }

        [JsonPropertyName("status_stok")]
        public string JsonStatusStok { get; set; }

        [JsonPropertyName("status")]
        public string JsonStatus { get; set; }

        [JsonPropertyName("is_critical")]
        public bool IsCritical { get; set; }

        [JsonPropertyName("is_overstock")]
        public bool IsOverstock { get; set; }

        [JsonIgnore]
        public string Status
        {
            get
            {
                if (!string.IsNullOrEmpty(JsonStatusStok)) return JsonStatusStok;
                if (!string.IsNullOrEmpty(JsonStatus)) return JsonStatus;
                if (IsCritical) return "STOK KRITIS";
                if (IsOverstock) return "OVERSTOCK";
                return "NORMAL";
            }
        }

        [JsonPropertyName("item")]
        public ItemModel Item { get; set; }

        [JsonPropertyName("stock_location")]
        public WarehouseModel StockLocation { get; set; }

        [JsonIgnore]
        public string ItemCodeDisplay => !string.IsNullOrEmpty(ItemCode) ? ItemCode : Item?.Code ?? "";

        [JsonIgnore]
        public string ItemNameDisplay => !string.IsNullOrEmpty(ItemName) ? ItemName : Item?.Name ?? "";

        [JsonIgnore]
        public string WarehouseNameDisplay => !string.IsNullOrEmpty(WarehouseName) ? WarehouseName : StockLocation?.Name ?? "";

        [JsonIgnore]
        public decimal CurrentStockDisplay => CurrentStock != 0 ? CurrentStock : QtyBaseUnit;
    }

    public class StockCardModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("logged_at")]
        public string LoggedAt { get; set; }

        [JsonIgnore]
        public string LoggedAtDisplay
        {
            get
            {
                string dtStr = !string.IsNullOrEmpty(LoggedAt) ? LoggedAt : CreatedAt;
                if (DateTime.TryParse(dtStr, out var dt))
                {
                    return dt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                }
                return dtStr ?? "";
            }
        }

        [JsonPropertyName("ref_no")]
        public string RefNo { get; set; }

        [JsonPropertyName("reference_number")]
        public string ReferenceNumber { get; set; }

        [JsonIgnore]
        public string RefNoDisplay => !string.IsNullOrEmpty(RefNo) ? RefNo : ReferenceNumber;

        [JsonPropertyName("movement_type")]
        public string MovementType { get; set; } // IN, OUT, ADJUSTMENT

        [JsonPropertyName("reference_type")]
        public string ReferenceType { get; set; }

        [JsonIgnore]
        public string MovementTypeDisplay => !string.IsNullOrEmpty(MovementType) ? MovementType : ReferenceType;

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("qty_transacted")]
        public decimal QtyTransacted { get; set; }

        [JsonPropertyName("qty_in_base")]
        public decimal QtyInBase { get; set; }

        [JsonPropertyName("qty_out_base")]
        public decimal QtyOutBase { get; set; }

        [JsonIgnore]
        public decimal QtyDisplay
        {
            get
            {
                if (Qty != 0) return Qty;
                if (QtyInBase > 0) return QtyInBase;
                if (QtyOutBase > 0) return -QtyOutBase;
                return QtyTransacted;
            }
        }

        [JsonPropertyName("stock_after")]
        public decimal StockAfter { get; set; }

        [JsonPropertyName("balance_base")]
        public decimal BalanceBase { get; set; }

        [JsonIgnore]
        public decimal StockAfterDisplay => StockAfter != 0 ? StockAfter : BalanceBase;

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }

    public class StockAdjustmentRequest
    {
        [JsonPropertyName("stock_location_id")]
        public int StockLocationId { get; set; }

        [JsonPropertyName("warehouse_id")]
        public int WarehouseId { get; set; }

        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("item_id")]
        public int ItemId { get; set; }

        [JsonPropertyName("new_qty")]
        public decimal NewQty { get; set; }

        [JsonPropertyName("actual_qty")]
        public decimal ActualQty { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }

    public class StockAdjustmentModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("adjustment_no")]
        public string AdjustmentNo { get; set; }

        [JsonPropertyName("reference_number")]
        public string ReferenceNumber { get; set; }

        [JsonIgnore]
        public string AdjustmentNoDisplay => !string.IsNullOrEmpty(AdjustmentNo) ? AdjustmentNo : ReferenceNumber;

        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }

        [JsonPropertyName("logged_at")]
        public string LoggedAt { get; set; }

        [JsonIgnore]
        public string LoggedAtDisplay
        {
            get
            {
                string dtStr = !string.IsNullOrEmpty(LoggedAt) ? LoggedAt : CreatedAt;
                if (DateTime.TryParse(dtStr, out var dt))
                {
                    return dt.ToLocalTime().ToString("dd/MM/yyyy HH:mm");
                }
                return dtStr ?? "";
            }
        }

        [JsonPropertyName("stock_location")]
        public WarehouseModel StockLocation { get; set; }

        [JsonPropertyName("warehouse_name")]
        public string JsonWarehouseName { get; set; }

        [JsonIgnore]
        public string WarehouseName => StockLocation != null ? StockLocation.Name : (!string.IsNullOrEmpty(JsonWarehouseName) ? JsonWarehouseName : "-");

        [JsonPropertyName("item_unit")]
        public ItemUnitModel ItemUnit { get; set; }

        [JsonPropertyName("item_name")]
        public string JsonItemName { get; set; }

        [JsonIgnore]
        public string ItemName
        {
            get
            {
                if (ItemUnit != null && ItemUnit.Item != null && !string.IsNullOrEmpty(ItemUnit.Item.Name))
                {
                    string unitStr = !string.IsNullOrEmpty(ItemUnit.UnitNameDisplay) ? $" ({ItemUnit.UnitNameDisplay})" : "";
                    return $"{ItemUnit.Item.Name}{unitStr}";
                }
                return !string.IsNullOrEmpty(JsonItemName) ? JsonItemName : "-";
            }
        }

        [JsonPropertyName("balance_base")]
        public decimal BalanceBase { get; set; }

        [JsonPropertyName("actual_qty")]
        public decimal JsonActualQty { get; set; }

        [JsonIgnore]
        public decimal ActualQty => BalanceBase != 0 ? BalanceBase : JsonActualQty;

        [JsonPropertyName("qty_transacted")]
        public decimal QtyTransacted { get; set; }

        [JsonPropertyName("qty_in_base")]
        public decimal QtyInBase { get; set; }

        [JsonPropertyName("qty_out_base")]
        public decimal QtyOutBase { get; set; }

        [JsonIgnore]
        public decimal DifferenceQty => QtyInBase > 0 ? QtyInBase : (QtyOutBase > 0 ? -QtyOutBase : QtyTransacted);

        [JsonIgnore]
        public decimal SystemQty => ActualQty - DifferenceQty;

        [JsonPropertyName("reason")]
        public string JsonReason { get; set; }

        [JsonIgnore]
        public string Reason => !string.IsNullOrEmpty(JsonReason) ? JsonReason : "Penyesuaian Stok Opname";

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }
}
