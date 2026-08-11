/* =========================================================================
 * MODULE   : PurchasingEntities
 * DESKRIPSI: EF Core Entities Pembelian Restock Supplier (Purchase), Detail, Pelunasan Utang, dan Retur Beli.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Shared.Enums;

namespace BeckendAPI.Entities
{
    // Entity Header Pembelian Restock Supplier
    [Table("Purchases")]
    public class Purchase
    {
        [Key]
        public long Id { get; set; }

        [Required, MaxLength(100)]
        public string PurchaseNumber { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Today;

        public long SupplierId { get; set; }

        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier Supplier { get; set; }

        public long StockLocationId { get; set; }

        [ForeignKey(nameof(StockLocationId))]
        public virtual StockLocation StockLocation { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public PurchaseStatus Status { get; set; } = PurchaseStatus.Draft;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        public DateTime? DueDate { get; set; }

        public long? CreatedBy { get; set; }

        [ForeignKey(nameof(CreatedBy))]
        public virtual User CreatedByUser { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<PurchaseDetail> Details { get; set; } = new List<PurchaseDetail>();
        public virtual ICollection<PurchasePayment> Payments { get; set; } = new List<PurchasePayment>();
        public virtual ICollection<PurchaseReturn> Returns { get; set; } = new List<PurchaseReturn>();
    }

    // Entity Detail Transaksi Pembelian Supplier
    [Table("PurchaseDetails")]
    public class PurchaseDetail
    {
        [Key]
        public long Id { get; set; }

        public long PurchaseId { get; set; }

        [ForeignKey(nameof(PurchaseId))]
        public virtual Purchase Purchase { get; set; }

        public long ItemUnitId { get; set; }

        [ForeignKey(nameof(ItemUnitId))]
        public virtual ItemUnit ItemUnit { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Qty { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PriceSnapshot { get; set; }

        [Column(TypeName = "decimal(10,4)")]
        public decimal ConversionValueSnapshot { get; set; } = 1.0m;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }
    }

    // Entity Transaksi Pelunasan Utang Pembelian ke Supplier
    [Table("PurchasePayments")]
    public class PurchasePayment
    {
        [Key]
        public long Id { get; set; }

        [Required, MaxLength(100)]
        public string PaymentNumber { get; set; }

        public long PurchaseId { get; set; }

        [ForeignKey(nameof(PurchaseId))]
        public virtual Purchase Purchase { get; set; }

        public long PaymentMethodId { get; set; }

        [ForeignKey(nameof(PaymentMethodId))]
        public virtual PaymentMethod PaymentMethod { get; set; }

        public DateTime PaidAt { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal AmountPaid { get; set; }

        public string Notes { get; set; }

        public long? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    // Entity Transaksi Retur Pembelian ke Supplier
    [Table("PurchaseReturns")]
    public class PurchaseReturn
    {
        [Key]
        public long Id { get; set; }

        [Required, MaxLength(100)]
        public string ReturnNumber { get; set; }

        public long PurchaseId { get; set; }

        [ForeignKey(nameof(PurchaseId))]
        public virtual Purchase Purchase { get; set; }

        public DateTime TransactionDate { get; set; } = DateTime.Today;

        public RefundType RefundType { get; set; } = RefundType.CutDebt;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalRefundAmount { get; set; } = 0m;

        public string Reason { get; set; }

        public long? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<PurchaseReturnDetail> Details { get; set; } = new List<PurchaseReturnDetail>();
    }

    // Entity Detail Transaksi Retur Pembelian
    [Table("PurchaseReturnDetails")]
    public class PurchaseReturnDetail
    {
        [Key]
        public long Id { get; set; }

        public long PurchaseReturnId { get; set; }

        [ForeignKey(nameof(PurchaseReturnId))]
        public virtual PurchaseReturn PurchaseReturn { get; set; }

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
