/* =========================================================================
 * MODULE   : WholesalePricingPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.WholesalePricing.Services;
using TokoGrosirDesktop.Modules.WholesalePricing.Views;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Presenters
{
    public class WholesalePricingPresenter : BasePresenter<IWholesalePricingView>
    {
        private readonly PricingApiService _apiService;

        public WholesalePricingPresenter(IWholesalePricingView view) : base(view)
        {
            _apiService = new PricingApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                await LoadPriceLevelsAsync();
                var items = await _apiService.GetItemsAsync();
                View.SetItemsComboDataSource(items);
                await LoadPriceHistoriesAsync();
            }, "Gagal inisialisasi modul harga grosir.");
        }

        // Memuat data PriceLevels dari backend API dan memperbarui tabel
        public async Task LoadPriceLevelsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var levels = await _apiService.GetPriceLevelsAsync();
                View.SetPriceLevelsDataSource(levels);
            }, "Gagal memuat level harga.");
        }

        // Menghapus data PriceLevel dari database server setelah konfirmasi pengguna
        public async Task<bool> DeletePriceLevelAsync(int id)
        {
            bool success = await _apiService.DeletePriceLevelAsync(id);
            if (success)
            {
                await LoadPriceLevelsAsync();
            }
            return success;
        }

        // Memuat data ItemPrices dari backend API dan memperbarui tabel
        public async Task LoadItemPricesAsync()
        {
            if (!View.SelectedItemId.HasValue || View.SelectedItemId.Value <= 0)
            {
                View.SetItemPricesDataSource(new System.Collections.Generic.List<Models.ItemPriceModel>());
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var prices = await _apiService.GetItemPricesAsync(View.SelectedItemId.Value);
                View.SetItemPricesDataSource(prices);
            }, "Gagal memuat matriks harga tiering barang.");
        }

        // Menghapus data ItemPrice dari database server setelah konfirmasi pengguna
        public async Task<bool> DeleteItemPriceAsync(int id)
        {
            bool success = false;
            await CatchAndReportAsync(async () =>
            {
                bool deleted = await _apiService.DeleteItemPriceAsync(id);
                if (deleted)
                {
                    View.ShowMessage("Tier harga barang berhasil dihapus.", "Sukses", false);
                    await LoadItemPricesAsync();
                    success = true;
                }
            }, "Gagal menghapus tier harga.");
            return success;
        }

        // Memuat data PriceHistories dari backend API dan memperbarui tabel
        public async Task LoadPriceHistoriesAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var histories = await _apiService.GetPriceHistoriesAsync(View.SelectedItemId);
                View.SetPriceHistoriesDataSource(histories);
            }, "Gagal memuat riwayat fluktuasi harga.");
        }
    }
}
