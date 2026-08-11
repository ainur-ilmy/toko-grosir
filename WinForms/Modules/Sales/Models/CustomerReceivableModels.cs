/* =========================================================================
 * MODULE   : CustomerReceivableModels
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TokoGrosirDesktop.Modules.Sales.Models
{
    public class CustomerReceivableModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("customer_id")]
        public int CustomerId { get; set; }

        [JsonPropertyName("sale_id")]
        public int SaleId { get; set; }

        [JsonPropertyName("total_amount")]
        public decimal TotalAmount { get; set; }

        [JsonPropertyName("remaining_amount")]
        public decimal RemainingAmount { get; set; }

        [JsonPropertyName("due_date")]
        public string DueDate { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("customer")]
        public CustomerSimpleModel Customer { get; set; }

        [JsonPropertyName("sale")]
        public SaleSimpleModel Sale { get; set; }

        public string CustomerNameDisplay => Customer?.Name ?? "Pelanggan Umum (Cash)";
        public string SaleNoDisplay => Sale?.InvoiceNumber ?? Sale?.SaleNumber ?? $"#{SaleId}";
        public string FormattedTotal => $"Rp {TotalAmount:N0}";
        public string FormattedRemaining => $"Rp {RemainingAmount:N0}";

        public string StatusDisplay
        {
            get
            {
                if (Status == "PAID") return "LUNAS";
                if (Status == "PARTIAL") return "SEBAGIAN";
                return "BELUM LUNAS";
            }
        }

        public string DueDateDisplay
        {
            get
            {
                if (DateTime.TryParse(DueDate, out var dt))
                {
                    return dt.ToString("dd-MM-yyyy");
                }
                return DueDate ?? "-";
            }
        }
    }

    public class CustomerSimpleModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("phone")]
        public string Phone { get; set; }
    }

    public class SaleSimpleModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("invoice_number")]
        public string InvoiceNumber { get; set; }

        [JsonPropertyName("sale_number")]
        public string SaleNumber { get; set; }

        [JsonPropertyName("transaction_date")]
        public string TransactionDate { get; set; }

        [JsonPropertyName("grand_total")]
        public decimal GrandTotal { get; set; }

        [JsonPropertyName("details")]
        public List<SaleDetailSimpleModel> Details { get; set; }
    }

    public class SaleDetailSimpleModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("sales_id")]
        public int SalesId { get; set; }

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

    public class ReceivablePaymentRequest
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("payment_method_id")]
        public int PaymentMethodId { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }

    public class SalesPaymentHistoryModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("payment_number")]
        public string PaymentNumber { get; set; }

        [JsonPropertyName("sales_id")]
        public int SalesId { get; set; }

        [JsonPropertyName("payment_method_id")]
        public int PaymentMethodId { get; set; }

        [JsonPropertyName("paid_at")]
        public string PaidAt { get; set; }

        [JsonPropertyName("amount_paid")]
        public decimal AmountPaid { get; set; }

        [JsonPropertyName("notes")]
        public string Notes { get; set; }

        [JsonPropertyName("payment_method")]
        public PaymentMethodSimpleModel PaymentMethod { get; set; }

        public string PaymentMethodNameDisplay => PaymentMethod?.Name ?? "Tunai / Transfer";
        public string FormattedAmount => $"Rp {AmountPaid:N0}";

        public string PaidAtDisplay
        {
            get
            {
                if (DateTime.TryParse(PaidAt, out var dt))
                {
                    return dt.ToString("dd-MM-yyyy HH:mm");
                }
                return PaidAt ?? "-";
            }
        }
    }

    public class PaymentMethodSimpleModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }
}
