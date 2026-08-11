/* =========================================================================
 * MODULE   : PurchaseReturnInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Linq;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Purchasing.Models;
using TokoGrosirDesktop.Modules.Purchasing.Services;
using TokoGrosirDesktop.Modules.Purchasing.Views;

namespace TokoGrosirDesktop.Modules.Purchasing.Presenters
{
    public class PurchaseReturnInputPresenter : BasePresenter<IPurchaseReturnInputView>
    {
        private readonly PurchasingApiService _apiService;

        public PurchaseReturnInputPresenter(IPurchaseReturnInputView view) : base(view)
        {
            _apiService = new PurchasingApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var orders = await _apiService.GetPurchaseOrdersAsync();
                if (orders != null)
                {
                    // Filter HANYA PO yang berstatus POSTED / RECEIVED yang dapat di-retur
                    var postedOrders = orders.Where(o => o.Status == "POSTED" || o.Status == "RECEIVED").ToList();
                    View.SetPurchaseOrdersDataSource(postedOrders);
                }

                var items = await _apiService.GetItemsAsync();
                View.SetItemsMaster(items);

                var units = await _apiService.GetUnitsAsync();
                View.SetUnitsMaster(units);
            }, "Gagal inisialisasi form retur pembelian.");
        }

        // Mengambil detail lengkap barang yang dibeli pada nota PO tertentu
        public async Task<PurchaseOrderModel> GetPurchaseOrderDetailsAsync(int poId)
        {
            return await _apiService.GetPurchaseOrderByIdAsync(poId);
        }

        // Menyimpan data Return baru ke database server backend
        public async Task SaveReturnAsync()
        {
            int poId = View.SelectedPurchaseOrderId;
            var items = View.ReturnItems;
            string notes = View.Notes?.Trim();

            if (poId <= 0)
            {
                View.ShowMessage("Purchase Order (PO) rujukan wajib dipilih.", "Peringatan", false);
                return;
            }

            if (items == null || items.Count == 0)
            {
                View.ShowMessage("Minimal harus ada 1 barang yang diretur.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new PurchaseReturnRequest
                {
                    PurchaseOrderId = poId,
                    PurchaseId = poId,
                    TransactionDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    RefundType = View.RefundType ?? "CUT_DEBT",
                    Status = View.ReturnStatus ?? "POSTED",
                    Notes = notes,
                    Details = items,
                    Items = items
                };

                PurchaseReturnModel res = null;
                if (View.ExistingReturnId > 0)
                {
                    res = await _apiService.UpdatePurchaseReturnAsync(View.ExistingReturnId, req);
                }
                else
                {
                    res = await _apiService.CreatePurchaseReturnAsync(req);
                }

                if (res != null)
                {
                    View.ShowMessage("Transaksi retur pembelian supplier berhasil disimpan.", "Sukses", false);
                    View.CloseView(true);
                }
            }, "Gagal menyimpan retur pembelian.");
        }
    }
}
