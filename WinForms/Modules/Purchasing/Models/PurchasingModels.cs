/* =========================================================================
 * MODULE   : PurchasingModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Purchasing.Models
{
    public class PurchaseOrderModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("po_no")]
        public string PoNo { get; set; }

        [JsonPropertyName("purchase_number")]
        public string PurchaseNumber { get; set; }

        [JsonIgnore]
        public string PoNoDisplay => !string.IsNullOrEmpty(PoNo) ? PoNo : PurchaseNumber;

        [JsonPropertyName("order_date")]
        public string OrderDate { get; set; }

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        [JsonIgnore]
        public string OrderDateDisplay => !string.IsNullOrEmpty(OrderDate) ? OrderDate : TransactionDate;

        [JsonPropertyName("supplier_id")]
        public int SupplierId { get; set; }

        [JsonPropertyName("supplier_name")]
        public string SupplierName { get; set; }

        [JsonPropertyName("supplier")]
        public SupplierModel Supplier { get; set; }

        [JsonIgnore]
        public string SupplierNameDisplay => !string.IsNullOrEmpty(SupplierName) ? SupplierName : Supplier?.Name ?? "";

        [JsonPropertyName("warehouse_id")]
        public int WarehouseId { get; set; }

        [JsonPropertyName("stock_location_id")]
        public int StockLocationId { get; set; }

        [JsonPropertyName("warehouse_name")]
        public string WarehouseName { get; set; }

        [JsonPropertyName("stock_location")]
        public WarehouseModel StockLocation { get; set; }

        [JsonIgnore]
        public string WarehouseNameDisplay => !string.IsNullOrEmpty(WarehouseName) ? WarehouseName : StockLocation?.Name ?? "";

        [JsonPropertyName("total_amount")]
        public decimal TotalAmount { get; set; }

        [JsonPropertyName("paid_amount")]
        public decimal PaidAmount { get; set; }

        [JsonPropertyName("remaining_amount")]
        public decimal RemainingAmount { get; set; }

        [JsonIgnore]
        public string FormattedTotalAmount => $"Rp {TotalAmount:N0}";

        [JsonIgnore]
        public string FormattedPaidAmount => $"Rp {PaidAmount:N0}";

        [JsonIgnore]
        public string FormattedRemainingAmount => $"Rp {RemainingAmount:N0}";

        [JsonPropertyName("status")]
        public string Status { get; set; } // DRAFT, POSTED, CANCELLED

        [JsonPropertyName("payment_status")]
        public string PaymentStatus { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }

        [JsonPropertyName("details")]
        public List<PurchaseOrderDetailModel> Details { get; set; } = new List<PurchaseOrderDetailModel>();
    }

    public class PurchaseOrderDetailModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("purchase_id")]
        public int PurchaseId { get; set; }

        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("item_id")]
        public int? JsonItemId { get; set; }

        [JsonPropertyName("unit_id")]
        public int? JsonUnitId { get; set; }

        [JsonPropertyName("item_name")]
        public string JsonItemName { get; set; }

        [JsonPropertyName("unit_name")]
        public string JsonUnitName { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("price_snapshot")]
        public decimal PriceSnapshot { get; set; }

        [JsonPropertyName("subtotal")]
        public decimal Subtotal { get; set; }

        [JsonPropertyName("item_unit")]
        public ItemUnitModel ItemUnit { get; set; }

        [JsonIgnore]
        public int ItemId => JsonItemId.HasValue && JsonItemId.Value > 0 ? JsonItemId.Value : (ItemUnit?.ItemId ?? 0);

        [JsonIgnore]
        public int UnitId => JsonUnitId.HasValue && JsonUnitId.Value > 0 ? JsonUnitId.Value : (ItemUnit?.UnitId ?? 0);

        [JsonIgnore]
        public string ItemName => !string.IsNullOrEmpty(JsonItemName) ? JsonItemName : (ItemUnit?.Item?.Name ?? "");

        [JsonIgnore]
        public string UnitName => !string.IsNullOrEmpty(JsonUnitName) ? JsonUnitName : (ItemUnit?.Unit?.Name ?? "");

        [JsonIgnore]
        public decimal CostPrice => PriceSnapshot;
    }

    public class PurchaseOrderItemRequest
    {
        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("item_id")]
        public int ItemId { get; set; }

        [JsonPropertyName("unit_id")]
        public int UnitId { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        private decimal _costPrice;

        [JsonPropertyName("price_snapshot")]
        public decimal PriceSnapshot
        {
            get => _costPrice;
            set => _costPrice = value;
        }

        [JsonPropertyName("cost_price")]
        public decimal CostPrice
        {
            get => _costPrice;
            set => _costPrice = value;
        }

        [JsonIgnore]
        public decimal Subtotal => Qty * CostPrice;
    }

    public class PurchaseOrderRequest
    {
        [JsonPropertyName("purchase_number")]
        public string PurchaseNumber { get; set; }

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        [JsonPropertyName("supplier_id")]
        public int SupplierId { get; set; }

        [JsonPropertyName("stock_location_id")]
        public int StockLocationId { get; set; }

        [JsonPropertyName("warehouse_id")]
        public int WarehouseId { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }

        [JsonPropertyName("details")]
        public List<PurchaseOrderItemRequest> Details { get; set; } = new List<PurchaseOrderItemRequest>();

        [JsonPropertyName("items")]
        public List<PurchaseOrderItemRequest> Items { get; set; } = new List<PurchaseOrderItemRequest>();
    }

    public class PurchasePaymentHistoryModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("payment_number")]
        public string PaymentNumber { get; set; }

        [JsonPropertyName("purchase_id")]
        public int PurchaseId { get; set; }

        [JsonPropertyName("paid_at")]
        public string PaidAt { get; set; }

        [JsonPropertyName("amount_paid")]
        public decimal AmountPaid { get; set; }

        [JsonPropertyName("payment_method_id")]
        public int PaymentMethodId { get; set; }

        [JsonPropertyName("payment_method")]
        public PaymentMethodModel PaymentMethod { get; set; }

        [JsonIgnore]
        public string PaymentMethodName => PaymentMethod?.Name ?? "Tunai / Cash";

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }

    public class SupplierPayableModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("invoice_no")]
        public string InvoiceNo { get; set; }

        [JsonPropertyName("purchase_number")]
        public string PurchaseNumber { get; set; }

        [JsonIgnore]
        public string InvoiceNoDisplay => !string.IsNullOrEmpty(PurchaseNumber) ? PurchaseNumber : (!string.IsNullOrEmpty(InvoiceNo) ? InvoiceNo : $"PO-{Id}");

        [JsonPropertyName("supplier_name")]
        public string SupplierName { get; set; }

        [JsonPropertyName("supplier")]
        public SupplierModel Supplier { get; set; }

        [JsonIgnore]
        public string SupplierNameDisplay => !string.IsNullOrEmpty(SupplierName) ? SupplierName : Supplier?.Name ?? "";

        [JsonPropertyName("total_amount")]
        public decimal TotalAmount { get; set; }

        [JsonPropertyName("payments")]
        public List<PurchasePaymentHistoryModel> Payments { get; set; } = new List<PurchasePaymentHistoryModel>();

        private decimal? _paidAmount;

        [JsonPropertyName("paid_amount")]
        public decimal PaidAmount
        {
            get
            {
                if (_paidAmount.HasValue && _paidAmount.Value > 0) return _paidAmount.Value;
                if (Payments != null && Payments.Count > 0)
                {
                    return Payments.Sum(p => p.AmountPaid);
                }
                return _paidAmount ?? 0;
            }
            set => _paidAmount = value;
        }

        private decimal? _remainingAmount;

        [JsonPropertyName("remaining_amount")]
        public decimal RemainingAmount
        {
            get
            {
                if (_remainingAmount.HasValue && _remainingAmount.Value >= 0 && PaidAmount > 0) return _remainingAmount.Value;
                return Math.Max(0, TotalAmount - PaidAmount);
            }
            set => _remainingAmount = value;
        }

        [JsonIgnore]
        public string FormattedTotalAmount => $"Rp {TotalAmount:N0}";

        [JsonIgnore]
        public string FormattedPaidAmount => $"Rp {PaidAmount:N0}";

        [JsonIgnore]
        public string FormattedRemainingAmount => $"Rp {RemainingAmount:N0}";

        [JsonPropertyName("due_date")]
        public string DueDate { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("payment_status")]
        public string PaymentStatus { get; set; }

        [JsonIgnore]
        public string StatusDisplay
        {
            get
            {
                if (!string.IsNullOrEmpty(PaymentStatus)) return PaymentStatus;
                if (RemainingAmount <= 0 && TotalAmount > 0) return "PAID";
                if (PaidAmount > 0) return "PARTIAL";
                return "UNPAID";
            }
        }
    }

    public class PayablePaymentRequest
    {
        [JsonPropertyName("purchase_id")]
        public int PurchaseId { get; set; }

        [JsonPropertyName("paid_at")]
        public string PaidAt { get; set; }

        [JsonPropertyName("amount_paid")]
        public decimal AmountPaid { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("payment_method_id")]
        public int PaymentMethodId { get; set; }

        [JsonPropertyName("payment_method")]
        public string PaymentMethod { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }

    public class PaymentMethodModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("is_active")]
        public bool IsActive { get; set; }
    }

    public class PurchaseReturnModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("return_no")]
        public string ReturnNo { get; set; }

        [JsonPropertyName("return_number")]
        public string ReturnNumber { get; set; }

        [JsonIgnore]
        public string ReturnNoDisplay => !string.IsNullOrEmpty(ReturnNo) ? ReturnNo : ReturnNumber;

        [JsonPropertyName("return_date")]
        public string ReturnDate { get; set; }

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        [JsonIgnore]
        public string ReturnDateDisplay => !string.IsNullOrEmpty(ReturnDate) ? ReturnDate : TransactionDate;

        [JsonPropertyName("purchase_id")]
        public int PurchaseId { get; set; }

        [JsonPropertyName("po_no")]
        public string PoNo { get; set; }

        [JsonPropertyName("purchase")]
        public PurchaseOrderModel Purchase { get; set; }

        [JsonIgnore]
        public string PoNoDisplay => !string.IsNullOrEmpty(PoNo) ? PoNo : (Purchase?.PoNoDisplay ?? $"PO-{PurchaseId}");

        [JsonPropertyName("supplier_name")]
        public string SupplierName { get; set; }

        [JsonIgnore]
        public string SupplierNameDisplay => !string.IsNullOrEmpty(SupplierName) ? SupplierName : (Purchase?.SupplierNameDisplay ?? "");

        [JsonPropertyName("total_refund_amount")]
        public decimal TotalRefundAmount { get; set; }

        [JsonIgnore]
        public string FormattedTotalRefundAmount => $"Rp {TotalRefundAmount:N0}";

        [JsonPropertyName("refund_type")]
        public string RefundType { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonIgnore]
        public string StatusDisplay => !string.IsNullOrEmpty(Status) ? Status : "POSTED";

        [JsonIgnore]
        public bool IsEditable => StatusDisplay == "DRAFT";

        [JsonPropertyName("notes")]
        public string Notes { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("details")]
        public List<PurchaseReturnDetailModel> Details { get; set; } = new List<PurchaseReturnDetailModel>();
    }

    public class PurchaseReturnDetailModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("purchase_return_id")]
        public int PurchaseReturnId { get; set; }

        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("price_snapshot")]
        public decimal PriceSnapshot { get; set; }

        [JsonPropertyName("subtotal")]
        public decimal Subtotal { get; set; }

        [JsonPropertyName("item_unit")]
        public ItemUnitModel ItemUnit { get; set; }

        [JsonIgnore]
        public string ItemName => ItemUnit?.Item?.Name ?? "";

        [JsonIgnore]
        public string UnitName => ItemUnit?.Unit?.Name ?? "";
    }

    public class PurchaseReturnItemRequest
    {
        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("item_id")]
        public int ItemId { get; set; }

        [JsonPropertyName("unit_id")]
        public int UnitId { get; set; }

        [JsonIgnore]
        public string ItemName { get; set; }

        [JsonIgnore]
        public string UnitName { get; set; }

        [JsonIgnore]
        public decimal PurchasedQty { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        private decimal _priceSnapshot;

        [JsonPropertyName("price_snapshot")]
        public decimal PriceSnapshot
        {
            get => _priceSnapshot;
            set => _priceSnapshot = value;
        }

        [JsonPropertyName("cost_price")]
        public decimal CostPrice
        {
            get => _priceSnapshot;
            set => _priceSnapshot = value;
        }

        [JsonIgnore]
        public decimal Subtotal => Qty * PriceSnapshot;

        [JsonPropertyName("reason")]
        public string Reason { get; set; } = "Barang Rusak / Kadaluarsa";
    }

    public class PurchaseReturnRequest
    {
        [JsonPropertyName("purchase_order_id")]
        public int PurchaseOrderId { get; set; }

        [JsonPropertyName("purchase_id")]
        public int PurchaseId { get; set; }

        [JsonPropertyName("return_number")]
        public string ReturnNumber { get; set; }

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        [JsonPropertyName("refund_type")]
        public string RefundType { get; set; } = "CUT_DEBT";

        [JsonPropertyName("status")]
        public string Status { get; set; } = "POSTED";

        [JsonPropertyName("notes")]
        public string Notes { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("details")]
        public List<PurchaseReturnItemRequest> Details { get; set; } = new List<PurchaseReturnItemRequest>();

        [JsonPropertyName("items")]
        public List<PurchaseReturnItemRequest> Items { get; set; } = new List<PurchaseReturnItemRequest>();
    }
}
