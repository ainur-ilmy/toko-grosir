/* =========================================================================
 * MODULE   : UnitInputPresenter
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
    public class UnitInputPresenter : BasePresenter<IUnitInputView>
    {
        private readonly MasterKategoriSatuanApiService _apiService;

        public UnitInputPresenter(IUnitInputView view) : base(view)
        {
            _apiService = new MasterKategoriSatuanApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            if (View.UnitId.HasValue)
            {
                View.IsEditMode = true;
                await CatchAndReportAsync(async () =>
                {
                    var unit = await _apiService.GetUnitByIdAsync(View.UnitId.Value);
                    if (unit != null)
                    {
                        View.UnitName = unit.Name;
                        View.UnitDescription = unit.Description;
                    }
                }, "Gagal memuat detail satuan.");
            }
            else
            {
                View.IsEditMode = false;
            }
        }

        // Menyimpan data Unit baru ke database server backend
        public async Task SaveUnitAsync()
        {
            string name = View.UnitName?.Trim();
            string description = View.UnitDescription?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Nama Satuan wajib diisi.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new UnitRequest
                {
                    Name = name,
                    Symbol = name,
                    Description = description
                };

                if (View.UnitId.HasValue)
                {
                    var updated = await _apiService.UpdateUnitAsync(View.UnitId.Value, req);
                    if (updated != null)
                    {
                        View.ShowMessage("Satuan berhasil diperbarui.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
                else
                {
                    var created = await _apiService.CreateUnitAsync(req);
                    if (created != null)
                    {
                        View.ShowMessage("Satuan baru berhasil ditambahkan.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
            }, "Gagal menyimpan satuan kemasan.");
        }

        // Menghapus data Unit dari database server setelah konfirmasi pengguna
        public async Task DeleteUnitAsync()
        {
            if (!View.UnitId.HasValue) return;

            await CatchAndReportAsync(async () =>
            {
                await _apiService.DeleteUnitAsync(View.UnitId.Value);
                View.ShowMessage("Satuan berhasil dihapus.", "Sukses", false);
                View.CloseView(true);
            }, "Gagal menghapus satuan.");
        }
    }
}
