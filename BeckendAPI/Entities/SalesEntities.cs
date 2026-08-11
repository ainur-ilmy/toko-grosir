/* =========================================================================
 * MODULE   : SalesEntities
 * DESKRIPSI: EF Core Entities Kasir Penjualan POS (Sale), Detail, PaymentMethod, Piutang (CustomerReceivable), dan Retur Jual.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Enums;

namespace BeckendAPI.Entities
{
    // Entity Metode Pembayaran Kasir (CASH, QRIS, BANK_TRANSFER)
    [Table("PaymentMethods")]
    public class PaymentMethod
    {
        [Key]
        public long Id { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; }

        public bool IsActive { get; set; } = true;
    }

    // Entity Header Transaksi Penjualan Faktur Kasir POS
    [Table("Sales")]
    public class Sale
    {
        [Key]
        public long Id { get; set; }

        public long? CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; }

        [Required, MaxLength(100)]
        public string InvoiceNumber { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Today;

        public long StockLocationId { get; set; }

        [ForeignKey(nameof(StockLocationId))]
        public virtual StockLocation StockLocation { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountAmount { get; set; } = 0m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal GrandTotal { get; set; }

        public SaleStatus Status { get; set; } = SaleStatus.Posted;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Paid;

        public DateTime? DueDate { get; set; }

        public long? CreatedBy { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User CreatedByUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<SaleDetail> Details { get; set; } = new List<SaleDetail>();
        public virtual ICollection<SalesPayment> Payments { get; set; } = new List<SalesPayment>();
    }

    // Entity Detail Item Belanja Kasir
    [Table("SalesDetails")]
    public class SaleDetail
    {
        [Key]
        public long Id { get; set; }

        public long SalesId { get; set; }

        [ForeignKey(nameof(SalesId))]
        public virtual Sale Sale { get; set; }

        public long ItemUnitId { get; set; }

        [ForeignKey(nameof(ItemUnitId))]
        public virtual ItemUnit ItemUnit { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceSnapshot { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PurchasePriceSnapshot { get; set; }

        [Column(TypeName = "decimal(10,4)")]
        public decimal ConversionValueSnapshot { get; set; } = 1.0m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }
    }

    // Entity Tagihan Piutang Pelanggan
    [Table("CustomerReceivables")]
    public class CustomerReceivable
    {
        [Key]
        public long Id { get; set; }

        public long CustomerId { get; set; }

        [ForeignKey(nameof(CustomerId))]
        public virtual Customer Customer { get; set; }

        public long SaleId { get; set; }

        [ForeignKey(nameof(SaleId))]
        public virtual Sale Sale { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingAmount { get; set; }

        public DateTime DueDate { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Unpaid;

        public long? CreatedBy { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User CreatedByUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }

    // Entity Pelunasan Cicilan Piutang Pelanggan
    [Table("SalesPayments")]
    public class SalesPayment
    {
        [Key]
        public long Id { get; set; }

        [Required, MaxLength(100)]
        public string PaymentNumber { get; set; }

        public long SalesId { get; set; }

        [ForeignKey(nameof(SalesId))]
        public virtual Sale Sale { get; set; }

        public long PaymentMethodId { get; set; }

        [ForeignKey(nameof(PaymentMethodId))]
        public virtual PaymentMethod PaymentMethod { get; set; }

        public DateTime PaidAt { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ChangeAmount { get; set; } = 0m;

        public string Notes { get; set; }

        public long? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    // Entity Transaksi Retur Penjualan Produk
    [Table("SalesReturns")]
    public class SalesReturn
    {
        [Key]
        public long Id { get; set; }

        [Required, MaxLength(100)]
        public string ReturnNumber { get; set; }

        public long SalesId { get; set; }

        [ForeignKey(nameof(SalesId))]
        public virtual Sale Sale { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Today;

        public RefundType RefundType { get; set; } = RefundType.Cash;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalRefundAmount { get; set; } = 0m;

        public string Reason { get; set; }

        public long? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<SalesReturnDetail> Details { get; set; } = new List<SalesReturnDetail>();
    }

    // Entity Detail Transaksi Retur Penjualan
    [Table("SalesReturnDetails")]
    public class SalesReturnDetail
    {
        [Key]
        public long Id { get; set; }

        public long SalesReturnId { get; set; }

        [ForeignKey(nameof(SalesReturnId))]
        public virtual SalesReturn SalesReturn { get; set; }

        public long ItemUnitId { get; set; }

        [ForeignKey(nameof(ItemUnitId))]
        public virtual ItemUnit ItemUnit { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceSnapshot { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }
    }
}
