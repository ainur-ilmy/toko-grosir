/* =========================================================================
 * MODULE   : SalesReturnModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TokoGrosirDesktop.Modules.Sales.Models
{
    public class SalesReturnModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("return_number")]
        public string ReturnNumber { get; set; }

        [JsonPropertyName("sales_id")]
        public int SalesId { get; set; }

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        [JsonPropertyName("refund_type")]
        public string RefundType { get; set; }

        [JsonPropertyName("total_refund_amount")]
        public decimal TotalRefundAmount { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("sale_no")]
        public string SaleNo { get; set; }

        [JsonPropertyName("customer_name")]
        public string CustomerName { get; set; }

        [JsonPropertyName("sale")]
        public SaleSimpleModel Sale { get; set; }

        [JsonPropertyName("details")]
        public List<SalesReturnDetailModel> Details { get; set; }

        public string ReturnNoDisplay => ReturnNumber ?? $"RET-SLS-#{Id}";
        public string SaleNoDisplay => !string.IsNullOrEmpty(SaleNo) ? SaleNo : (Sale?.InvoiceNumber ?? Sale?.SaleNumber ?? $"#{SalesId}");
        public string CustomerNameDisplay => !string.IsNullOrEmpty(CustomerName) ? CustomerName : "Pelanggan Umum (Cash)";

        public string StatusDisplay => !string.IsNullOrEmpty(Status) ? Status : "POSTED";
        public bool IsEditable => StatusDisplay == "DRAFT";

        public string RefundTypeDisplay
        {
            get
            {
                if (RefundType == "CREDIT_NOTE") return "✂️ Potong Piutang";
                return "💵 Cash Refund";
            }
        }

        public string ReturnDateDisplay
        {
            get
            {
                if (DateTime.TryParse(TransactionDate, out var dt))
                {
                    return dt.ToString("dd-MM-yyyy");
                }
                return TransactionDate ?? "-";
            }
        }
    }

    public class SalesReturnDetailModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("sales_return_id")]
        public int SalesReturnId { get; set; }

        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("price_snapshot")]
        public decimal PriceSnapshot { get; set; }

        [JsonPropertyName("subtotal")]
        public decimal Subtotal { get; set; }

        [JsonPropertyName("item_unit")]
        public ItemUnitSimpleModel ItemUnit { get; set; }

        public string ItemName => ItemUnit?.Item?.Name ?? $"Item #{ItemUnitId}";
        public string UnitName => ItemUnit?.Unit?.Name ?? "Pcs";
    }

    public class ItemUnitSimpleModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("item_id")]
        public int ItemId { get; set; }

        [JsonPropertyName("unit_id")]
        public int UnitId { get; set; }

        [JsonPropertyName("item")]
        public ItemBaseModel Item { get; set; }

        [JsonPropertyName("unit")]
        public UnitBaseModel Unit { get; set; }
    }

    public class ItemBaseModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class UnitBaseModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class SalesReturnRequest
    {
        [JsonPropertyName("sales_id")]
        public int SalesId { get; set; }

        [JsonPropertyName("return_number")]
        public string ReturnNumber { get; set; }

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        [JsonPropertyName("refund_type")]
        public string RefundType { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("details")]
        public List<SalesReturnItemRequest> Details { get; set; }
    }

    public class SalesReturnItemRequest
    {
        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("price_snapshot")]
        public decimal PriceSnapshot { get; set; }

        public int ItemId { get; set; }
        public int UnitId { get; set; }
        public string ItemName { get; set; }
        public string UnitName { get; set; }
        public decimal PurchasedQty { get; set; }
        public string Reason { get; set; }
        public decimal Subtotal => Qty * PriceSnapshot;
    }
}
