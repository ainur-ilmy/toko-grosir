/* =========================================================================
 * MODULE   : SalesCreditModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.Pos.Models;

namespace TokoGrosirDesktop.Modules.SalesCredit.Models
{
    public class CustomerReceivableModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("invoice_no")]
        public string InvoiceNo { get; set; }

        [JsonPropertyName("sale_id")]
        public int SaleId { get; set; }

        [JsonPropertyName("sale")]
        public PosTransactionModel Sale { get; set; }

        public string InvoiceNoDisplay => !string.IsNullOrEmpty(InvoiceNo) ? InvoiceNo : (Sale?.InvoiceNumber ?? $"INV-REC-{Id}");

        [JsonPropertyName("customer_name")]
        public string CustomerName { get; set; }

        [JsonPropertyName("customer")]
        public CustomerModel Customer { get; set; }

        public string CustomerNameDisplay => !string.IsNullOrEmpty(CustomerName) ? CustomerName : (Customer?.Name ?? "");

        [JsonPropertyName("total_amount")]
        public decimal TotalAmount { get; set; }

        [JsonPropertyName("paid_amount")]
        public decimal PaidAmount { get; set; }

        [JsonPropertyName("remaining_amount")]
        public decimal RemainingAmount { get; set; }

        public decimal PaidAmountDisplay => PaidAmount > 0 ? PaidAmount : (TotalAmount - RemainingAmount);

        [JsonPropertyName("due_date")]
        public string DueDate { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } // UNPAID, PARTIAL, PAID
    }

    public class ReceivablePaymentRequest
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("payment_method_id")]
        public int PaymentMethodId { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }

    public class SalesReturnModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("return_no")]
        public string ReturnNo { get; set; }

        [JsonPropertyName("return_number")]
        public string ReturnNumber { get; set; }

        public string ReturnNoDisplay => !string.IsNullOrEmpty(ReturnNo) ? ReturnNo : ReturnNumber;

        [JsonPropertyName("return_date")]
        public string ReturnDate { get; set; }

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        public string ReturnDateDisplay => !string.IsNullOrEmpty(ReturnDate) ? ReturnDate : TransactionDate;

        [JsonPropertyName("invoice_no")]
        public string InvoiceNo { get; set; }

        [JsonPropertyName("sale")]
        public PosTransactionModel Sale { get; set; }

        public string InvoiceNoDisplay => !string.IsNullOrEmpty(InvoiceNo) ? InvoiceNo : (Sale?.InvoiceNumber ?? "");

        [JsonPropertyName("customer_name")]
        public string CustomerName { get; set; }

        public string CustomerNameDisplay => !string.IsNullOrEmpty(CustomerName) ? CustomerName : (Sale?.Customer?.Name ?? "");

        [JsonPropertyName("total_refund_amount")]
        public decimal TotalRefundAmount { get; set; }

        [JsonPropertyName("refund_type")]
        public string RefundType { get; set; } // CASH, CREDIT_NOTE

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }

    public class SalesReturnItemRequest
    {
        [JsonPropertyName("item_id")]
        public int ItemId { get; set; }

        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("unit_id")]
        public int UnitId { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }

    public class SalesReturnRequest
    {
        [JsonPropertyName("sales_id")]
        public int SalesId { get; set; }

        [JsonPropertyName("transaction_id")]
        public int TransactionId { get; set; }

        [JsonPropertyName("item_unit_id")]
        public int ItemUnitId { get; set; }

        [JsonPropertyName("qty")]
        public decimal Qty { get; set; }

        [JsonPropertyName("refund_type")]
        public string RefundType { get; set; } // CASH, CREDIT_NOTE

        [JsonPropertyName("reason")]
        public string Reason { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }

        [JsonPropertyName("items")]
        public List<SalesReturnItemRequest> Items { get; set; } = new List<SalesReturnItemRequest>();
    }
}
