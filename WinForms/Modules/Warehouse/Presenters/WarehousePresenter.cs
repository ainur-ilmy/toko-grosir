/* =========================================================================
 * MODULE   : WarehousePresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Warehouse.Services;
using TokoGrosirDesktop.Modules.Warehouse.Views;

namespace TokoGrosirDesktop.Modules.Warehouse.Presenters
{
    public class WarehousePresenter : BasePresenter<IWarehouseView>
    {
        private readonly WarehouseApiService _apiService;

        public WarehousePresenter(IWarehouseView view) : base(view)
        {
            _apiService = new WarehouseApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                await LoadWarehousesAsync();
                var items = await _apiService.GetItemsAsync();
                View.SetItemsComboDataSource(items);
                await LoadInventoryStocksAsync();
                await LoadCriticalStocksAsync();
                await LoadStockAdjustmentsAsync();
            }, "Gagal inisialisasi logistik gudang.");
        }

        // Memuat data Warehouses dari backend API dan memperbarui tabel
        public async Task LoadWarehousesAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var list = await _apiService.GetWarehousesAsync();
                View.SetWarehousesDataSource(list);
                View.SetWarehousesFilterDataSource(list);
            }, "Gagal memuat daftar lokasi gudang.");
        }

        // Menghapus data Warehouse dari database server setelah konfirmasi pengguna
        public async Task DeleteWarehouseAsync(int id)
        {
            await CatchAndReportAsync(async () =>
            {
                bool success = await _apiService.DeleteWarehouseAsync(id);
                if (success)
                {
                    View.ShowMessage("Lokasi gudang berhasil dihapus.", "Sukses", false);
                    await LoadWarehousesAsync();
                }
            }, "Gagal menghapus lokasi gudang.");
        }

        // Memuat data InventoryStocks dari backend API dan memperbarui tabel
        public async Task LoadInventoryStocksAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var list = await _apiService.GetInventoryStocksAsync(View.StockSearchKeyword, View.SelectedWarehouseFilterId);
                if (list != null)
                {
                    View.SetInventoryStocksDataSource(list);
                }
            }, "Gagal memuat stok barang.");
        }

        // Memuat data CriticalStocks dari backend API dan memperbarui tabel
        public async Task LoadCriticalStocksAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var list = await _apiService.GetCriticalStocksAsync();
                View.SetCriticalStocksDataSource(list);
            }, "Gagal memuat notifikasi stok kritis.");
        }

        // Memuat data StockCards dari backend API dan memperbarui tabel
        public async Task LoadStockCardsAsync()
        {
            if (!View.SelectedCardItemId.HasValue || View.SelectedCardItemId.Value <= 0)
            {
                View.SetStockCardsDataSource(new System.Collections.Generic.List<Models.StockCardModel>());
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var cards = await _apiService.GetStockCardsAsync(View.SelectedCardItemId.Value, View.SelectedWarehouseFilterId);
                View.SetStockCardsDataSource(cards);
            }, "Gagal memuat kartu stok digital.");
        }

        // Memuat data StockAdjustments dari backend API dan memperbarui tabel
        public async Task LoadStockAdjustmentsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var adjustments = await _apiService.GetStockAdjustmentsAsync();
                View.SetStockAdjustmentsDataSource(adjustments);
            }, "Gagal memuat histori penyesuaian stok opname.");
        }
    }
}
