/* =========================================================================
 * MODULE   : PosDtos
 * DESKRIPSI: DTO Kasir Penjualan Langsung (POS Checkout, Check Price, & Metode Pembayaran) (PascalCase).
 * ========================================================================= */
using System;
using System.Collections.Generic;

namespace Shared.DTOs.Pos
{
    // DTO Permintaan Cek Harga Kasir (Scan Barcode / Kode / Nama)
    public class CheckPriceRequestDto
    {
        public string Barcode { get; set; } = string.Empty;
        public decimal Qty { get; set; } = 1.0m;
        public long? PriceLevelId { get; set; }
        public string PriceLevelName { get; set; }
    }

    // DTO Respon Cek Harga Kasir
    public class CheckPriceResponseDto
    {
        public long ItemId { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public long ItemUnitId { get; set; }
        public string UnitName { get; set; } = string.Empty;
        public decimal ConversionValue { get; set; } = 1.0m;
        public long? PriceLevelId { get; set; }
        public string PriceLevelName { get; set; }
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public decimal MatchedMinQty { get; set; } = 1.0m;
    }

    // DTO Payload Transaksi Pembayaran Kasir (Checkout)
    public class CheckoutRequestDto
    {
        public long? CustomerId { get; set; }
        public long StockLocationId { get; set; } = 1;
        public decimal DiscountAmount { get; set; }
        public long PaymentMethodId { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime? DueDate { get; set; }
        public List<CheckoutItemDto> Items { get; set; } = new List<CheckoutItemDto>();
    }

    // DTO Item Belanja Kasir saat Checkout
    public class CheckoutItemDto
    {
        public long ItemUnitId { get; set; }
        public decimal Qty { get; set; }
        public decimal SellingPrice { get; set; }
    }

    // DTO Respon Transaksi Kasir (Kuitansi / Receipt POS)
    public class CheckoutResponseDto
    {
        public long SaleId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal AmountPaid { get; set; }
        public decimal ChangeAmount { get; set; }
        public string CashierName { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
    }

    // DTO Metode Pembayaran (CASH, QRIS, BANK_TRANSFER)
    public class PaymentMethodDto
    {
        public long Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
    }
}
