/* =========================================================================
 * MODULE   : WarehouseInputPresenter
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
    public class WarehouseInputPresenter : BasePresenter<IWarehouseInputView>
    {
        private readonly WarehouseApiService _apiService;

        public WarehouseInputPresenter(IWarehouseInputView view) : base(view)
        {
            _apiService = new WarehouseApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            if (View.WarehouseToEdit != null)
            {
                View.IsEditMode = true;
                View.WarehouseCode = View.WarehouseToEdit.Code;
                View.WarehouseName = View.WarehouseToEdit.Name;
                View.Address = View.WarehouseToEdit.Address;
            }
            else
            {
                View.IsEditMode = false;
            }
            await Task.CompletedTask;
        }

        // Menyimpan data Warehouse baru ke database server backend
        public async Task SaveWarehouseAsync()
        {
            string code = View.WarehouseCode?.Trim();
            string name = View.WarehouseName?.Trim();
            string address = View.Address?.Trim();

            if (string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Nama Gudang wajib diisi.", "Peringatan", false);
                return;
            }

            if (string.IsNullOrEmpty(code))
            {
                code = name;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new WarehouseRequest
                {
                    Code = code,
                    Name = name,
                    Description = address,
                    Address = address
                };

                if (View.WarehouseId.HasValue)
                {
                    var updated = await _apiService.UpdateWarehouseAsync(View.WarehouseId.Value, req);
                    if (updated != null)
                    {
                        View.ShowMessage("Data gudang berhasil diperbarui.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
                else
                {
                    var created = await _apiService.CreateWarehouseAsync(req);
                    if (created != null)
                    {
                        View.ShowMessage("Gudang baru berhasil ditambahkan.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
            }, "Gagal menyimpan lokasi gudang.");
        }
    }
}
