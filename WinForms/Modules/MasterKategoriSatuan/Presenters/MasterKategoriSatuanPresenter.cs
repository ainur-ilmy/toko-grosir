/* =========================================================================
 * MODULE   : MasterKategoriSatuanPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Services;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Presenters
{
    public class MasterKategoriSatuanPresenter : BasePresenter<IMasterKategoriSatuanView>
    {
        private readonly MasterKategoriSatuanApiService _apiService;

        public MasterKategoriSatuanPresenter(IMasterKategoriSatuanView view) : base(view)
        {
            _apiService = new MasterKategoriSatuanApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await LoadCategoriesAsync();
            await LoadUnitsAsync();
        }

        // Memuat data Categories dari backend API dan memperbarui tabel
        public async Task LoadCategoriesAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var categories = await _apiService.GetCategoriesAsync();
                View.SetCategoriesDataSource(categories);
            }, "Gagal memuat daftar kategori.");
        }

        // Menghapus data Category dari database server setelah konfirmasi pengguna
        public async Task<bool> DeleteCategoryAsync(int id)
        {
            bool isSuccess = await _apiService.DeleteCategoryAsync(id);
            if (isSuccess)
            {
                await LoadCategoriesAsync();
            }
            return isSuccess;
        }

        // Memuat data Units dari backend API dan memperbarui tabel
        public async Task LoadUnitsAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var units = await _apiService.GetUnitsAsync();
                View.SetUnitsDataSource(units);
            }, "Gagal memuat daftar satuan.");
        }

        // Menghapus data Unit dari database server setelah konfirmasi pengguna
        public async Task<bool> DeleteUnitAsync(int id)
        {
            bool isSuccess = await _apiService.DeleteUnitAsync(id);
            if (isSuccess)
            {
                await LoadUnitsAsync();
            }
            return isSuccess;
        }
    }
}
