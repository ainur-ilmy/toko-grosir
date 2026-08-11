/* =========================================================================
 * MODULE   : SalesDtos
 * DESKRIPSI: DTO Penjualan, Piutang Pelanggan (Receivables), Cicilan, dan Retur Penjualan (PascalCase).
 * ========================================================================= */
using System;

namespace Shared.DTOs.Sales
{
    // DTO Header Riwayat Faktur Penjualan
    public class SaleDto
    {
        public long Id { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public long? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public string Status { get; set; } = "Posted";
        public string PaymentStatus { get; set; } = "Paid";
        public DateTime? DueDate { get; set; }
        public string CreatedByName { get; set; }
    }

    // DTO Tagihan Piutang Pelanggan (Customer Receivable)
    public class CustomerReceivableDto
    {
        public long Id { get; set; }
        public long CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public long SaleId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; } = "Unpaid";
    }

    // DTO Transaksi Pelunasan / Cicilan Piutang Pelanggan
    public class ReceivablePaymentDto
    {
        public long Id { get; set; }
        public string PaymentNumber { get; set; } = string.Empty;
        public long ReceivableId { get; set; }
        public long SalesId { get; set; }
        public long PaymentMethodId { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;
        public DateTime PaidAt { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal ChangeAmount { get; set; }
        public string Notes { get; set; }
    }

    // DTO Transaksi Retur Penjualan Produk
    public class SalesReturnDto
    {
        public long Id { get; set; }
        public string ReturnNumber { get; set; } = string.Empty;
        public long SalesId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string RefundType { get; set; } = string.Empty;
        public decimal TotalRefundAmount { get; set; }
        public string Reason { get; set; }
    }
}
