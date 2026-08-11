/* =========================================================================
 * MODULE   : PosModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;

namespace TokoGrosirDesktop.Modules.Pos.Models
{
    public class PosScanResultModel
    {
        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("item_id")]
        public int ItemId { get; set; }

        [JsonPropertyName("barcode")]
        public string Barcode { get; set; }

        [JsonPropertyName("item_code")]
        public string ItemCode { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        public string CodeDisplay => !string.IsNullOrEmpty(ItemCode) ? ItemCode : Code;

        [JsonPropertyName("item_name")]
        public string ItemName { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        public string NameDisplay => !string.IsNullOrEmpty(ItemName) ? ItemName : Name;

        [JsonPropertyName("unit_id")]
        public int UnitId { get; set; }

        [JsonPropertyName("unit_name")]
        public string UnitName { get; set; }

        [JsonPropertyName("selling_price")]
        public decimal SellingPrice { get; set; }

        [JsonPropertyName("calculated_price")]
        public decimal CalculatedPrice { get; set; }

        public decimal PriceDisplay => SellingPrice != 0 ? SellingPrice : CalculatedPrice;

        [JsonPropertyName("available_stock")]
        public decimal AvailableStock { get; set; }

        [JsonPropertyName("conversion_value")]
        public decimal ConversionValue { get; set; } = 1;

        [JsonPropertyName("price_level_id")]
        public int PriceLevelId { get; set; } = 1;

        private string _priceLevelName;

        [JsonPropertyName("price_level_name")]
        public string PriceLevelName
        {
            get
            {
                if (!string.IsNullOrEmpty(_priceLevelName)) return _priceLevelName;
                if (PriceLevel != null && !string.IsNullOrEmpty(PriceLevel.Name)) return PriceLevel.Name;
                return "ECER";
            }
            set => _priceLevelName = value;
        }

        [JsonPropertyName("price_level")]
        public PriceLevelModel PriceLevel { get; set; }
    }

    public class PosCartItemModel
    {
        public int ItemUnitId { get; set; }
        public int ItemId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public int PriceLevelId { get; set; } = 1;
        public string PriceLevelName { get; set; } = "ECER";
        public decimal Qty { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal SubTotal => (Qty * UnitPrice) - DiscountAmount;
        public List<ItemUnitModel> AvailableUnits { get; set; } = new List<ItemUnitModel>();

        // Fungsi pengendali logika GetAvailablePriceLevelNames
        public List<string> GetAvailablePriceLevelNames()
        {
            var levels = new List<string>();
            if (AvailableUnits != null && AvailableUnits.Count > 0)
            {
                foreach (var u in AvailableUnits)
                {
                    if (u.Prices != null && u.Prices.Count > 0)
                    {
                        foreach (var p in u.Prices)
                        {
                            string lvlName = !string.IsNullOrEmpty(p.PriceLevelNameDisplay)
                                ? p.PriceLevelNameDisplay
                                : (p.PriceLevel?.Name ?? "ECER");
                            if (!string.IsNullOrEmpty(lvlName) && !levels.Contains(lvlName))
                            {
                                levels.Add(lvlName);
                            }
                        }
                    }
                }
            }

            if (levels.Count == 0)
            {
                levels.AddRange(new[] { "ECER", "GROSIR", "PARTAI" });
            }

            return levels;
        }

        // Fungsi pengendali logika GetAvailableUnitsForPriceLevel
        public List<string> GetAvailableUnitsForPriceLevel(string priceLevelName)
        {
            var unitNames = new List<string>();
            if (AvailableUnits != null && AvailableUnits.Count > 0)
            {
                foreach (var u in AvailableUnits)
                {
                    string uName = u.UnitNameDisplay;
                    if (string.IsNullOrEmpty(uName)) continue;

                    if (string.IsNullOrEmpty(priceLevelName))
                    {
                        if (!unitNames.Contains(uName)) unitNames.Add(uName);
                        continue;
                    }

                    bool hasLevel = false;
                    if (u.Prices != null && u.Prices.Count > 0)
                    {
                        hasLevel = u.Prices.Exists(p =>
                            (!string.IsNullOrEmpty(p.PriceLevelNameDisplay) && p.PriceLevelNameDisplay.Equals(priceLevelName, System.StringComparison.OrdinalIgnoreCase)) ||
                            (p.PriceLevel != null && p.PriceLevel.Name.Equals(priceLevelName, System.StringComparison.OrdinalIgnoreCase))
                        );
                    }

                    if (hasLevel || u.Prices == null || u.Prices.Count == 0)
                    {
                        if (!unitNames.Contains(uName)) unitNames.Add(uName);
                    }
                }
            }

            if (unitNames.Count == 0 && !string.IsNullOrEmpty(UnitName))
            {
                unitNames.Add(UnitName);
            }

            return unitNames;
        }

        // Fungsi pengendali logika ApplyPriceTiering
        public string ApplyPriceTiering(bool isExplicitLevelChange = false)
        {
            if (AvailableUnits == null || AvailableUnits.Count == 0) return null;

            var targetUnit = AvailableUnits.Find(u => u.UnitNameDisplay == UnitName)
                          ?? AvailableUnits.Find(u => u.Unit != null && u.Unit.Name == UnitName)
                          ?? AvailableUnits[0];

            if (targetUnit == null) return null;

            ItemUnitId = targetUnit.Id ?? ItemUnitId;
            UnitId = targetUnit.UnitId > 0 ? targetUnit.UnitId : UnitId;
            UnitName = targetUnit.UnitNameDisplay;

            if (targetUnit.Prices == null || targetUnit.Prices.Count == 0)
            {
                if (targetUnit.ConversionValue > 1)
                {
                    var baseUnit = AvailableUnits.Find(u => u.IsBaseUnit || u.ConversionValue == 1);
                    if (baseUnit != null && baseUnit.Prices != null && baseUnit.Prices.Count > 0)
                    {
                        UnitPrice = baseUnit.Prices[0].SellingPrice * targetUnit.ConversionValue;
                    }
                }
                return null;
            }

            string warningMsg = null;

            // 1. Check if targetUnit has explicit price for current PriceLevelName
            var levelPrice = targetUnit.Prices.Find(p =>
                (!string.IsNullOrEmpty(p.PriceLevelNameDisplay) && p.PriceLevelNameDisplay.Equals(PriceLevelName, System.StringComparison.OrdinalIgnoreCase)) ||
                (p.PriceLevel != null && p.PriceLevel.Name.Equals(PriceLevelName, System.StringComparison.OrdinalIgnoreCase))
            );

            if (levelPrice != null)
            {
                PriceLevelId = levelPrice.PriceLevelId;
                decimal minQty = (decimal)levelPrice.MinQty;
                if (Qty < minQty)
                {
                    Qty = minQty;
                    warningMsg = $"Qty disesuaikan ke minimal {minQty:N0} {UnitName} untuk Level Harga {PriceLevelName}.";
                }
                UnitPrice = levelPrice.SellingPriceDisplay;
            }
            else
            {
                // 2. Fallback to tier matching MinQty <= Qty
                ItemPriceModel bestTier = null;
                foreach (var p in targetUnit.Prices)
                {
                    if ((decimal)p.MinQty <= Qty)
                    {
                        if (bestTier == null || p.MinQty > bestTier.MinQty) bestTier = p;
                    }
                }
                if (bestTier == null && targetUnit.Prices.Count > 0) bestTier = targetUnit.Prices[0];

                if (bestTier != null)
                {
                    PriceLevelId = bestTier.PriceLevelId;
                    PriceLevelName = !string.IsNullOrEmpty(bestTier.PriceLevelNameDisplay) ? bestTier.PriceLevelNameDisplay : (bestTier.PriceLevel?.Name ?? "ECER");
                    UnitPrice = bestTier.SellingPriceDisplay;
                }
            }

            return warningMsg;
        }
    }

    public class PosPaymentDetailRequest
    {
        [JsonPropertyName("payment_method_id")]
        public int PaymentMethodId { get; set; }

        [JsonPropertyName("payment_method_name")]
        public string PaymentMethodName { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("reference_no")]
        public string ReferenceNo { get; set; }
    }

    public class PosCartPayloadItem
    {
        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("discount")]
        public decimal Discount { get; set; }

        [JsonPropertyName("discount_amount")]
        public decimal DiscountAmount { get; set; }
    }

    public class PosTransactionItemRequest
    {
        [JsonPropertyName("item_id")]
        public int ItemId { get; set; }

        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("unit_id")]
        public int UnitId { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("unit_price")]
        public decimal UnitPrice { get; set; }

        [JsonPropertyName("discount_amount")]
        public decimal DiscountAmount { get; set; }
    }

    public class PosTransactionRequest
    {
        [JsonPropertyName("stock_location_id")]
        public int StockLocationId { get; set; }

        [JsonPropertyName("customer_id")]
        public int? CustomerId { get; set; }

        [JsonPropertyName("discount_amount")]
        public decimal DiscountAmount { get; set; }

        [JsonPropertyName("cash_paid")]
        public decimal CashPaid { get; set; }

        [JsonPropertyName("payment_method_id")]
        public int PaymentMethodId { get; set; }

        [JsonPropertyName("cart")]
        public List<PosCartPayloadItem> Cart { get; set; } = new List<PosCartPayloadItem>();

        [JsonPropertyName("warehouse_id")]
        public int WarehouseId { get; set; }

        [JsonPropertyName("is_credit")]
        public bool IsCredit { get; set; }

        [JsonPropertyName("due_date")]
        public string DueDate { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }

        [JsonPropertyName("items")]
        public List<PosTransactionItemRequest> Items { get; set; } = new List<PosTransactionItemRequest>();

        [JsonPropertyName("payments")]
        public List<PosPaymentDetailRequest> Payments { get; set; } = new List<PosPaymentDetailRequest>();
    }

    public class PosTransactionModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("invoice_no")]
        public string InvoiceNo { get; set; }

        [JsonPropertyName("invoice_number")]
        public string InvoiceNumber { get; set; }

        public string InvoiceNoDisplay => !string.IsNullOrEmpty(InvoiceNo) ? InvoiceNo : InvoiceNumber;

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        [JsonPropertyName("customer_name")]
        public string CustomerName { get; set; }

        [JsonPropertyName("customer")]
        public CustomerModel Customer { get; set; }

        public string CustomerNameDisplay => !string.IsNullOrEmpty(CustomerName) ? CustomerName : (Customer?.Name ?? "");

        [JsonPropertyName("grand_total")]
        public decimal GrandTotal { get; set; }

        [JsonPropertyName("total_amount")]
        public decimal TotalAmount { get; set; }

        public decimal TotalAmountDisplay => GrandTotal != 0 ? GrandTotal : TotalAmount;

        [JsonPropertyName("payment_status")]
        public string PaymentStatus { get; set; } // PAID, PARTIAL, UNPAID

        [JsonPropertyName("is_credit")]
        public bool IsCredit { get; set; }
    }

    public class PosReceiptModel
    {
        [JsonPropertyName("store_name")]
        public string StoreName { get; set; }

        [JsonPropertyName("store_address")]
        public string StoreAddress { get; set; }

        [JsonPropertyName("store_phone")]
        public string StorePhone { get; set; }

        [JsonPropertyName("invoice_no")]
        public string InvoiceNo { get; set; }

        [JsonPropertyName("cashier_name")]
        public string CashierName { get; set; }

        [JsonPropertyName("date_time")]
        public string DateTime { get; set; }

        [JsonPropertyName("customer_name")]
        public string CustomerName { get; set; }

        [JsonPropertyName("items")]
        public List<PosCartItemModel> Items { get; set; } = new List<PosCartItemModel>();

        [JsonPropertyName("subtotal")]
        public decimal Subtotal { get; set; }

        [JsonPropertyName("discount")]
        public decimal Discount { get; set; }

        [JsonPropertyName("grand_total")]
        public decimal GrandTotal { get; set; }

        [JsonPropertyName("paid_amount")]
        public decimal PaidAmount { get; set; }

        [JsonPropertyName("change_amount")]
        public decimal ChangeAmount { get; set; }

        [JsonPropertyName("receipt_footer")]
        public string ReceiptFooter { get; set; }
    }
}
