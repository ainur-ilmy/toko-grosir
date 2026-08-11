/* =========================================================================
 * MODULE   : StockAdjustmentInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Warehouse.Models;
using TokoGrosirDesktop.Modules.Warehouse.Services;
using TokoGrosirDesktop.Modules.Warehouse.Views;

namespace TokoGrosirDesktop.Modules.Warehouse.Presenters
{
    public class StockAdjustmentInputPresenter : BasePresenter<IStockAdjustmentInputView>
    {
        private readonly WarehouseApiService _apiService;

        public StockAdjustmentInputPresenter(IStockAdjustmentInputView view) : base(view)
        {
            _apiService = new WarehouseApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var warehouses = await _apiService.GetWarehousesAsync();
                View.SetWarehousesDataSource(warehouses);

                var items = await _apiService.GetItemsAsync();
                View.SetItemsDataSource(items);
            }, "Gagal inisialisasi form stock opname.");
        }

        // Menyimpan data Adjustment baru ke database server backend
        public async Task SaveAdjustmentAsync()
        {
            int warehouseId = View.SelectedWarehouseId;
            int itemId = View.SelectedItemId;
            decimal actualQty = View.ActualQty;
            string reason = View.Reason?.Trim();
            string notes = View.Notes?.Trim();

            if (warehouseId <= 0 || itemId <= 0)
            {
                View.ShowMessage("Gudang dan Barang wajib dipilih.", "Peringatan", false);
                return;
            }

            if (string.IsNullOrEmpty(reason))
            {
                View.ShowMessage("Alasan penyesuaian stok opname wajib diisi.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new StockAdjustmentRequest
                {
                    StockLocationId = warehouseId,
                    WarehouseId = warehouseId,
                    ItemId = itemId,
                    NewQty = actualQty,
                    ActualQty = actualQty,
                    Reason = reason,
                    Notes = notes
                };

                var res = await _apiService.CreateStockAdjustmentAsync(req);
                if (res != null)
                {
                    View.ShowMessage("Penyesuaian stok opname berhasil disimpan.", "Sukses", false);
                    View.CloseView(true);
                }
            }, "Gagal menyimpan penyesuaian stok.");
        }
    }
}
