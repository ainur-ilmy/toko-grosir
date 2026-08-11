/* =========================================================================
 * MODULE   : SystemEnums
 * DESKRIPSI: Definisi Enum terpusat standar .NET (PascalCase).
 * PETUNJUK : Gunakan Enum ini di seluruh DTO, WinForms UI, Web API, Web UI, dan Mobile.
 * ========================================================================= */
namespace Shared.Enums
{
    // Enum peran otorisasi pengguna (Multi-level Authorization)
    public enum UserRole
    {
        SuperAdmin = 1,
        Admin = 2,
        Gudang = 3,
        Kasir = 4
    }

    // Enum status produk barang katalog
    public enum ItemStatus
    {
        Draft = 1,
        Ready = 2,
        Locked = 3
    }

    // Enum status transaksi pembelian restock supplier
    public enum PurchaseStatus
    {
        Draft = 1,
        Posted = 2,
        Canceled = 3
    }

    // Enum status transaksi penjualan POS
    public enum SaleStatus
    {
        Posted = 1,
        Canceled = 2
    }

    // Enum status pembayaran piutang / utang
    public enum PaymentStatus
    {
        Unpaid = 1,
        Partial = 2,
        Paid = 3
    }

    // Enum tipe pengembalian retur jual / beli
    public enum RefundType
    {
        Cash = 1,
        CreditNote = 2,
        CutDebt = 3,
        CashRefund = 4
    }

    // Enum tipe transaksi mutasi kartu stok gudang
    public enum StockReferenceType
    {
        Purchase = 1,
        Sale = 2,
        SaleReturn = 3,
        PurchaseReturn = 4,
        Adjustment = 5
    }
}
