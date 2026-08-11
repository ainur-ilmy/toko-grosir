/* =========================================================================
 * MODULE   : PurchasingDtos
 * DESKRIPSI: DTO Pembelian Restock Supplier (Purchase Order), Utang, dan Retur Beli (PascalCase).
 * ========================================================================= */
using System;
using System.Collections.Generic;

namespace Shared.DTOs.Purchasing
{
    // DTO Header Transaksi Pembelian Supplier
    public class PurchaseOrderDto
    {
        public long Id { get; set; }
        public string PurchaseNumber { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public long SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public long StockLocationId { get; set; }
        public string StockLocationName { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public string Status { get; set; } = "Draft";
        public string PaymentStatus { get; set; } = "Unpaid";
        public DateTime? DueDate { get; set; }
        public string CreatedByName { get; set; }
        public List<PurchaseOrderDetailDto> Details { get; set; } = new List<PurchaseOrderDetailDto>();
    }

    // DTO Detail Item Transaksi Pembelian Supplier
    public class PurchaseOrderDetailDto
    {
        public long Id { get; set; }
        public long PurchaseId { get; set; }
        public long ItemUnitId { get; set; }
        public long ItemId { get; set; }
        public long UnitId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public decimal PriceSnapshot { get; set; }
        public decimal Subtotal { get; set; }
    }

    // Request DTO untuk Pembayaran Utang
    public class PayablePaymentRequest
    {
        public decimal Amount { get; set; }
        public decimal AmountPaid { get; set; }
        public long PaymentMethodId { get; set; }
        public string Notes { get; set; }
    }

    // DTO Transaksi Pelunasan Utang Pembelian ke Supplier
    public class PurchasePaymentDto
    {
        public long Id { get; set; }
        public string PaymentNumber { get; set; } = string.Empty;
        public long PurchaseId { get; set; }
        public long PaymentMethodId { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;
        public DateTime PaidAt { get; set; }
        public decimal AmountPaid { get; set; }
        public string Notes { get; set; }
    }

    // DTO Transaksi Retur Pembelian ke Supplier
    public class PurchaseReturnDto
    {
        public long Id { get; set; }
        public string ReturnNumber { get; set; } = string.Empty;
        public long PurchaseId { get; set; }
        public long PurchaseOrderId { get; set; }
        public string PurchaseNumber { get; set; } = string.Empty;
        public string SupplierName { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string RefundType { get; set; } = string.Empty;
        public decimal TotalRefundAmount { get; set; }
        public string Status { get; set; } = "POSTED";
        public string Reason { get; set; }
        public string Notes { get; set; }
        public List<PurchaseReturnDetailDto> Details { get; set; } = new List<PurchaseReturnDetailDto>();
    }

    // DTO Detail Item Transaksi Retur Pembelian Supplier
    public class PurchaseReturnDetailDto
    {
        public long Id { get; set; }
        public long PurchaseReturnId { get; set; }
        public long ItemUnitId { get; set; }
        public long ItemId { get; set; }
        public long UnitId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
        public decimal Qty { get; set; }
        public decimal PriceSnapshot { get; set; }
        public decimal Subtotal { get; set; }
    }
}
