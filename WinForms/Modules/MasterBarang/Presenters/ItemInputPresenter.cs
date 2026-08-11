/* =========================================================================
 * MODULE   : ItemInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop (ASP.NET & WinForms).
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Services;
using TokoGrosirDesktop.Modules.MasterBarang.Views;

namespace TokoGrosirDesktop.Modules.MasterBarang.Presenters
{
    public class ItemInputPresenter : BasePresenter<IItemInputView>
    {
        private readonly ItemApiService _apiService;
        private List<ItemUnitModel> _allExistingUnits = new List<ItemUnitModel>();

        public ItemInputPresenter(IItemInputView view) : base(view)
        {
            _apiService = new ItemApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var categories = await _apiService.GetCategoriesAsync();
                View.SetCategoriesDataSource(categories);

                var units = await _apiService.GetUnitsAsync();
                View.SetBaseUnitsDataSource(units);

                if (View.ItemId.HasValue)
                {
                    View.IsEditMode = true;
                    var item = await _apiService.GetItemByIdAsync(View.ItemId.Value);
                    if (item != null)
                    {
                        View.ItemCode = item.Code;
                        View.ItemName = item.Name;
                        View.SelectedCategoryId = item.CategoryId.GetValueOrDefault();
                        View.SelectedBaseUnitId = item.BaseUnitId.GetValueOrDefault();
                        View.MinStock = item.MinStock;
                        View.MaxStock = item.MaxStock;
                        
                        _allExistingUnits = item.ItemUnits != null && item.ItemUnits.Count > 0 ? item.ItemUnits : (item.Units ?? new List<ItemUnitModel>());

                        var gridUnits = new List<ItemUnitModel>();
                        foreach (var u in _allExistingUnits)
                        {
                            gridUnits.Add(u);
                        }
                        View.Units = gridUnits;
                    }
                }
                else
                {
                    View.IsEditMode = false;
                    View.MinStock = 5;
                    View.MaxStock = 100;
                    View.Units = new List<ItemUnitModel>();
                }
            }, "Gagal inisialisasi form barang.");
        }

        // Menyimpan data Item baru ke database server backend ASP.NET Core
        public async Task SaveItemAsync()
        {
            string code = View.ItemCode?.Trim();
            string name = View.ItemName?.Trim();
            int categoryId = View.SelectedCategoryId;
            int baseUnitId = View.SelectedBaseUnitId;
            decimal minStock = View.MinStock;
            decimal maxStock = View.MaxStock;
            var unitsFromGrid = View.Units;

            if (string.IsNullOrEmpty(code) || string.IsNullOrEmpty(name))
            {
                View.ShowMessage("Kode Barang dan Nama Barang wajib diisi.", "Peringatan", false);
                return;
            }

            if (categoryId <= 0 || baseUnitId <= 0)
            {
                View.ShowMessage("Kategori dan Satuan Dasar wajib dipilih.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var finalUnitsList = new List<ItemUnitModel>();
                bool baseUnitFoundInGrid = false;
                var fallbackBarcode = "BC-BASE-" + code;

                if (unitsFromGrid != null)
                {
                    foreach (var u in unitsFromGrid)
                    {
                        if (u.UnitId <= 0) continue;

                        if (u.UnitId == baseUnitId || u.IsBaseUnit)
                        {
                            u.UnitId = baseUnitId;
                            u.IsBaseUnit = true;
                            u.ConversionValue = 1;
                            u.ConversionFactor = 1;
                            u.MinStock = minStock;
                            u.MaxStock = maxStock;

                            string bc = !string.IsNullOrEmpty(u.Barcode) ? u.Barcode.Trim() : fallbackBarcode;
                            u.Barcode = bc;
                            u.Barcodes = new List<ItemUnitBarcodeModel>
                            {
                                new ItemUnitBarcodeModel { Barcode = bc, IsMain = true }
                            };

                            baseUnitFoundInGrid = true;
                        }
                        else
                        {
                            decimal factor = u.ConversionValue >= 1 ? u.ConversionValue : (u.ConversionFactor >= 1 ? u.ConversionFactor : 1);
                            u.ConversionValue = factor;
                            u.ConversionFactor = factor;
                            u.IsBaseUnit = false;

                            string bc = !string.IsNullOrEmpty(u.Barcode) ? u.Barcode.Trim() : fallbackBarcode;
                            u.Barcode = bc;
                            u.Barcodes = new List<ItemUnitBarcodeModel>
                            {
                                new ItemUnitBarcodeModel { Barcode = bc, IsMain = true }
                            };
                        }

                        finalUnitsList.Add(u);
                    }
                }

                if (!baseUnitFoundInGrid)
                {
                    var baseUnitObj = new ItemUnitModel
                    {
                        UnitId = baseUnitId,
                        ConversionValue = 1,
                        ConversionFactor = 1,
                        IsBaseUnit = true,
                        MinStock = minStock,
                        MaxStock = maxStock,
                        Barcode = fallbackBarcode,
                        Barcodes = new List<ItemUnitBarcodeModel>
                        {
                            new ItemUnitBarcodeModel { Barcode = fallbackBarcode, IsMain = true }
                        }
                    };

                    if (_allExistingUnits != null && _allExistingUnits.Count > 0)
                    {
                        var existingBase = _allExistingUnits.FirstOrDefault(u => u.IsBaseUnit || u.UnitId == baseUnitId);
                        if (existingBase != null && existingBase.Id.HasValue)
                        {
                            baseUnitObj.Id = existingBase.Id;
                        }
                    }
                    finalUnitsList.Insert(0, baseUnitObj);
                }

                var req = new ItemCrudRequest
                {
                    Code = code,
                    Name = name,
                    CategoryId = categoryId,
                    BaseUnitId = baseUnitId,
                    MinStock = minStock,
                    MaxStock = maxStock,
                    Units = finalUnitsList
                };

                if (View.ItemId.HasValue)
                {
                    var updated = await _apiService.UpdateItemAsync(View.ItemId.Value, req);
                    if (updated != null)
                    {
                        View.ShowMessage("Barang berhasil diperbarui.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
                else
                {
                    var created = await _apiService.CreateItemAsync(req);
                    if (created != null)
                    {
                        View.ShowMessage("Barang baru berhasil ditambahkan.", "Sukses", false);
                        View.CloseView(true);
                    }
                }
            }, "Gagal menyimpan data barang.");
        }

        // Menghapus data Item dari database server setelah konfirmasi pengguna
        public async Task DeleteItemAsync()
        {
            if (!View.ItemId.HasValue) return;

            await CatchAndReportAsync(async () =>
            {
                await _apiService.DeleteItemAsync(View.ItemId.Value);
                View.ShowMessage("Barang berhasil dihapus.", "Sukses", false);
                View.CloseView(true);
            }, "Gagal menghapus barang.");
        }
    }
}
