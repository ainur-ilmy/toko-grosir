/* =========================================================================
 * MODULE   : SupplierInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.CustomerSupplier.Services;
using TokoGrosirDesktop.Modules.CustomerSupplier.Views;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Presenters
{
    public class SupplierInputPresenter : BasePresenter<ISupplierInputView>
    {
        private readonly CustomerSupplierApiService _apiService;

        public SupplierInputPresenter(ISupplierInputView view) : base(view)
        {
            _apiService = new CustomerSupplierApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            if (View.SupplierId.HasValue)
            {
                View.IsEditMode = true;
                await CatchAndReportAsync(async () =>
                {
                    var s = await _apiService.GetSupplierByIdAsync(View.SupplierId.Value);
                    if (s != null)
                    {
                        View.SupplierCode = s.Code;
                        View.SupplierName = s.Name;
                        View.Phone = s.Phone;
                        View.Address = s.Address;
                        View.ContactPerson = s.ContactPerson;
                    }
                }, "Gagal memuat detail supplier.");
            }
            else
            {
                View.IsEditMode = false;
            }
        }

        // Menyimpan data Supplier baru ke database server backend
        public async Task SaveSupplierAsync()
        {
            string code = View.SupplierCode?.Trim();
            string name = View.SupplierName?.Trim();
            string phone = View.Phone?.Trim();
            string address = View.Address?.Trim();
            string cp = View.ContactPerson?.Trim();

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Kode dan Nama Supplier wajib diisi.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new SupplierRequest
                {
                    Code = code,
                    Name = name,
                    Phone = phone,
                    Address = address,
                    ContactPerson = cp
                };

                if (View.SupplierId.HasValue)
                {
                    var updated = await _apiService.UpdateSupplierAsync(View.SupplierId.Value, req);
                    if (updated != null)
                    {
                        View.ShowMessage("Data supplier berhasil diperbarui.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
                else
                {
                    var created = await _apiService.CreateSupplierAsync(req);
                    if (created != null)
                    {
                        View.ShowMessage("Supplier baru berhasil ditambahkan.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
            }, "Gagal menyimpan data supplier.");
        }

        // Menghapus data Supplier dari database server setelah konfirmasi pengguna
        public async Task DeleteSupplierAsync()
        {
            if (!View.SupplierId.HasValue) return;

            await CatchAndReportAsync(async () =>
            {
                await _apiService.DeleteSupplierAsync(View.SupplierId.Value);
                View.ShowMessage("Data supplier berhasil dihapus.", "Sukses", false);
                View.CloseView(true);
            }, "Gagal menghapus supplier.");
        }
    }
}
