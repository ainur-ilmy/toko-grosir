/* =========================================================================
 * MODULE   : CategoryInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Services;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Presenters
{
    public class CategoryInputPresenter : BasePresenter<ICategoryInputView>
    {
        private readonly MasterKategoriSatuanApiService _apiService;

        public CategoryInputPresenter(ICategoryInputView view) : base(view)
        {
            _apiService = new MasterKategoriSatuanApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var parents = await _apiService.GetCategoriesAsync();
                View.SetParentCategoriesDataSource(parents);

                if (View.CategoryId.HasValue)
                {
                    View.IsEditMode = true;
                    var cat = await _apiService.GetCategoryByIdAsync(View.CategoryId.Value);
                    if (cat != null)
                    {
                        View.CategoryCode = cat.Code;
                        View.CategoryName = cat.Name;
                        View.SelectedParentId = cat.ParentId;
                    }
                }
                else
                {
                    View.IsEditMode = false;
                }
            }, "Gagal inisialisasi form kategori.");
        }

        // Menyimpan data Category baru ke database server backend
        public async Task SaveCategoryAsync()
        {
            string code = View.CategoryCode?.Trim();
            string name = View.CategoryName?.Trim();
            int? parentId = View.SelectedParentId;

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Kode dan Nama Kategori wajib diisi.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new CategoryRequest
                {
                    Code = code,
                    Name = name,
                    ParentId = parentId
                };

                if (View.CategoryId.HasValue)
                {
                    var updated = await _apiService.UpdateCategoryAsync(View.CategoryId.Value, req);
                    if (updated != null)
                    {
                        View.ShowMessage("Kategori berhasil diperbarui.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
                else
                {
                    var created = await _apiService.CreateCategoryAsync(req);
                    if (created != null)
                    {
                        View.ShowMessage("Kategori baru berhasil ditambahkan.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
            }, "Gagal menyimpan kategori.");
        }

        // Menghapus data Category dari database server setelah konfirmasi pengguna
        public async Task DeleteCategoryAsync()
        {
            if (!View.CategoryId.HasValue) return;

            await CatchAndReportAsync(async () =>
            {
                await _apiService.DeleteCategoryAsync(View.CategoryId.Value);
                View.ShowMessage("Kategori berhasil dihapus.", "Sukses", false);
                View.CloseView(true);
            }, "Gagal menghapus kategori.");
        }
    }
}
