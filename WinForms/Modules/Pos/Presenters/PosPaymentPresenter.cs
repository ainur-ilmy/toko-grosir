/* =========================================================================
 * MODULE   : PosPaymentPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.Pos.Services;
using TokoGrosirDesktop.Modules.Pos.Views;

namespace TokoGrosirDesktop.Modules.Pos.Presenters
{
    public class PosPaymentPresenter : BasePresenter<IPosPaymentView>
    {
        private readonly PosApiService _apiService;
        private readonly int _customerId;
        private readonly int _warehouseId;
        private readonly List<PosCartItemModel> _cartItems;

        public PosPaymentPresenter(IPosPaymentView view, int customerId, int warehouseId, List<PosCartItemModel> cartItems) : base(view)
        {
            _apiService = new PosApiService();
            _customerId = customerId;
            _warehouseId = warehouseId;
            _cartItems = cartItems;
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var methods = await _apiService.GetPaymentMethodsAsync();
                View.SetPaymentMethodsMaster(methods);
            }, "Gagal memuat daftar metode pembayaran.");
        }

        // Memproses transaksi pembayaran kasir POS, menyimpan nota faktur, dan mengurangi stok gudang
        public async Task ProcessCheckoutAsync()
        {
            if (View.IsCredit && _customerId <= 0)
            {
                View.ShowMessage("Transaksi Tempo / Piutang WAJIB memilih data Pelanggan terdaftar!\n\nSilakan tutup jendela ini, lalu pilih Pelanggan pada layar Kasir POS sebelum memproses transaksi piutang.", "Peringatan Pelanggan", false);
                return;
            }

            if (!View.IsCredit && View.TotalPaid < View.GrandTotal)
            {
                View.ShowMessage("Pembayaran tunai/non-tunai masih kurang dari Total Belanja.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                decimal totalItemDiscount = 0;
                var cartPayload = new List<PosCartPayloadItem>();
                foreach (var c in _cartItems)
                {
                    totalItemDiscount += c.DiscountAmount;
                    cartPayload.Add(new PosCartPayloadItem
                    {
                        ItemUnitId = c.ItemUnitId,
                        Qty = c.Qty,
                        Discount = c.DiscountAmount,
                        DiscountAmount = c.DiscountAmount
                    });
                }

                int firstPaymentMethodId = 1;
                if (View.Payments != null && View.Payments.Count > 0)
                {
                    firstPaymentMethodId = View.Payments[0].PaymentMethodId;
                }

                var req = new PosTransactionRequest
                {
                    StockLocationId = _warehouseId,
                    WarehouseId = _warehouseId,
                    CustomerId = _customerId > 0 ? (int?)_customerId : null,
                    DiscountAmount = totalItemDiscount,
                    CashPaid = View.TotalPaid,
                    PaymentMethodId = firstPaymentMethodId,
                    Cart = cartPayload,
                    IsCredit = View.IsCredit,
                    DueDate = View.DueDate,
                    Notes = View.Notes?.Trim()
                };

                var res = await _apiService.CreateTransactionAsync(req);
                if (res != null)
                {
                    View.ShowMessage($"Transaksi POS No Invoice: '{res.InvoiceNoDisplay}' BERHASIL diproses!", "Sukses Kasir", false);
                    View.CloseView(true);
                }
            }, "Gagal memproses transaksi kasir POS.");
        }
    }
}
