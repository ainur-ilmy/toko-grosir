/* =========================================================================
 * MODULE   : MasterBarangPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Services;
using TokoGrosirDesktop.Modules.MasterBarang.Views;

namespace TokoGrosirDesktop.Modules.MasterBarang.Presenters
{
    public class MasterBarangPresenter : BasePresenter<IMasterBarangView>
    {
        private readonly ItemApiService _apiService;

        public MasterBarangPresenter(IMasterBarangView view) : base(view)
        {
            _apiService = new ItemApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var categories = await _apiService.GetCategoriesAsync();
                View.SetCategoriesFilterDataSource(categories);
                await LoadItemsAsync();
            }, "Gagal inisialisasi master barang.");
        }

        // Memuat data Items dari backend API dan memperbarui tabel
        public async Task LoadItemsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                string search = View.SearchKeyword;
                int? categoryId = View.SelectedCategoryId;

                var items = await _apiService.GetItemsAsync(search, categoryId);
                if (items != null)
                {
                    View.SetItemsDataSource(items);
                }
            }, "Gagal memuat katalog barang.");
        }

        // Menghapus data Item dari database server setelah konfirmasi pengguna
        public async Task<bool> DeleteItemAsync(int id)
        {
            bool isSuccess = await _apiService.DeleteItemAsync(id);
            if (isSuccess)
            {
                await LoadItemsAsync();
            }
            return isSuccess;
        }
    }
}
