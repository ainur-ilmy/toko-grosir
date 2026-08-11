/* =========================================================================
 * MODULE   : PriceLevelInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Services;
using TokoGrosirDesktop.Modules.WholesalePricing.Views;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Presenters
{
    public class PriceLevelInputPresenter : BasePresenter<IPriceLevelInputView>
    {
        private readonly PricingApiService _apiService;

        public PriceLevelInputPresenter(IPriceLevelInputView view) : base(view)
        {
            _apiService = new PricingApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            if (View.LevelId.HasValue)
            {
                View.IsEditMode = true;
                await CatchAndReportAsync(async () =>
                {
                    var level = await _apiService.GetPriceLevelByIdAsync(View.LevelId.Value);
                    if (level != null)
                    {
                        View.LevelCode = level.Code ?? level.Name;
                        View.LevelName = level.Name;
                        View.Description = level.Description;
                    }
                }, "Gagal memuat detail level harga.");
            }
            else
            {
                View.IsEditMode = false;
            }
        }

        // Menyimpan data PriceLevel baru ke database server backend
        public async Task SavePriceLevelAsync()
        {
            string code = View.LevelCode?.Trim();
            string name = View.LevelName?.Trim();
            string desc = View.Description?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Nama Level Harga wajib diisi.", "Peringatan", false);
                return;
            }

            if (string.IsNullOrEmpty(code))
            {
                code = name;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new PriceLevelRequest
                {
                    Code = code,
                    Name = name,
                    Description = desc
                };

                if (View.LevelId.HasValue)
                {
                    var updated = await _apiService.UpdatePriceLevelAsync(View.LevelId.Value, req);
                    if (updated != null)
                    {
                        View.ShowMessage("Level harga berhasil diperbarui.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
                else
                {
                    var created = await _apiService.CreatePriceLevelAsync(req);
                    if (created != null)
                    {
                        View.ShowMessage("Level harga baru berhasil dibuat.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
            }, "Gagal menyimpan level harga.");
        }
    }
}
