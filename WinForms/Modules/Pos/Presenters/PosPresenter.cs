/* =========================================================================
 * MODULE   : PosPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Services;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.Pos.Services;
using TokoGrosirDesktop.Modules.Pos.Views;

namespace TokoGrosirDesktop.Modules.Pos.Presenters
{
    public class PosPresenter : BasePresenter<IPosView>
    {
        private readonly PosApiService _apiService;
        private readonly ItemApiService _itemApiService;

        public PosPresenter(IPosView view) : base(view)
        {
            _apiService = new PosApiService();
            _itemApiService = new ItemApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var customers = await _apiService.GetCustomersAsync();
                View.SetCustomersDataSource(customers);

                var warehouses = await _apiService.GetWarehousesAsync();
                View.SetWarehousesDataSource(warehouses);
            }, "Gagal inisialisasi kasir POS.");
        }

        // Fungsi pengendali logika ScanBarcodeAsync
        public async Task ScanBarcodeAsync()
        {
            string barcode = View.BarcodeScanInput?.Trim();
            if (string.IsNullOrEmpty(barcode)) return;

            await CatchAndReportAsync(async () =>
            {
                int? customerId = View.SelectedCustomerId > 0 ? (int?)View.SelectedCustomerId : null;
                var res = await _apiService.ScanBarcodeAsync(barcode, customerId);

                if (res != null)
                {
                    List<ItemUnitModel> availableUnits = new List<ItemUnitModel>();
                    try
                    {
                        var itemDetail = await _itemApiService.GetItemByIdAsync(res.ItemId);
                        if (itemDetail != null)
                        {
                            availableUnits = itemDetail.ItemUnits != null && itemDetail.ItemUnits.Count > 0
                                ? itemDetail.ItemUnits
                                : (itemDetail.Units ?? new List<ItemUnitModel>());
                        }
                    }
                    catch
                    {
                        // Fallback if item detail API call fails
                    }

                    if (availableUnits.Count == 0)
                    {
                        availableUnits.Add(new ItemUnitModel
                        {
                            Id = res.ItemUnitId,
                            ItemId = res.ItemId,
                            UnitId = res.UnitId,
                            UnitName = res.UnitName,
                            Barcode = res.Barcode,
                            ConversionFactor = 1,
                            IsBaseUnit = true
                        });
                    }

                    // Prioritize Satuan Utama (Base Unit) when initially adding to cart
                    var baseUnitModel = availableUnits.FirstOrDefault(u => u.IsBaseUnit) 
                                     ?? availableUnits.FirstOrDefault(u => u.ConversionValue == 1 || u.ConversionFactor == 1) 
                                     ?? availableUnits.FirstOrDefault();

                    if (baseUnitModel != null)
                    {
                        PosScanResultModel baseScanRes = null;
                        if (!string.IsNullOrEmpty(baseUnitModel.Barcode))
                        {
                            baseScanRes = await _apiService.ScanBarcodeAsync(baseUnitModel.Barcode, customerId);
                        }

                        if (baseScanRes != null)
                        {
                            res = baseScanRes;
                        }
                        else
                        {
                            string baseUnitName = !string.IsNullOrEmpty(baseUnitModel.UnitName) ? baseUnitModel.UnitName : (baseUnitModel.Unit?.Name ?? res.UnitName);
                            decimal basePrice = res.PriceDisplay;
                            if (res.ConversionValue > 1 && (baseUnitModel.ConversionValue == 1 || baseUnitModel.ConversionFactor == 1))
                            {
                                basePrice = res.PriceDisplay / res.ConversionValue;
                            }

                            res.ItemUnitId = baseUnitModel.Id ?? res.ItemUnitId;
                            res.UnitId = baseUnitModel.UnitId > 0 ? baseUnitModel.UnitId : res.UnitId;
                            res.UnitName = baseUnitName;
                            res.SellingPrice = basePrice;
                            res.CalculatedPrice = basePrice;
                        }
                    }

                    var newItem = new PosCartItemModel
                    {
                        ItemUnitId = res.ItemUnitId,
                        ItemId = res.ItemId,
                        Code = res.CodeDisplay,
                        Name = res.NameDisplay,
                        UnitId = res.UnitId,
                        UnitName = res.UnitName,
                        PriceLevelId = res.PriceLevelId > 0 ? res.PriceLevelId : 1,
                        PriceLevelName = !string.IsNullOrEmpty(res.PriceLevelName) ? res.PriceLevelName : "ECER",
                        Qty = 1,
                        UnitPrice = res.PriceDisplay,
                        DiscountAmount = 0,
                        AvailableUnits = availableUnits
                    };
                    newItem.ApplyPriceTiering(false);

                    View.AddOrUpdateCartItem(newItem);
                    View.BarcodeScanInput = string.Empty;
                    View.UpdateCartGrid();
                }
                else
                {
                    View.ShowMessage($"Barang dengan barcode '{barcode}' tidak ditemukan.", "Peringatan", false);
                }
            }, "Gagal melakukan scan barcode.");
        }

        // Fungsi pengendali logika ChangeItemUnitAsync
        public async Task ChangeItemUnitAsync(PosCartItemModel cartItem, string selectedUnitName)
        {
            if (cartItem == null || string.IsNullOrEmpty(selectedUnitName)) return;

            await CatchAndReportAsync(async () =>
            {
                cartItem.UnitName = selectedUnitName;
                cartItem.ApplyPriceTiering(false);
                View.UpdateCartGrid();
                await Task.CompletedTask;
            }, "Gagal merubah satuan barang kasir.");
        }

        // Fungsi pengendali logika ChangePriceLevelAsync
        public async Task ChangePriceLevelAsync(PosCartItemModel cartItem, string selectedPriceLevelName)
        {
            if (cartItem == null || string.IsNullOrEmpty(selectedPriceLevelName)) return;

            await CatchAndReportAsync(async () =>
            {
                cartItem.PriceLevelName = selectedPriceLevelName;
                string warning = cartItem.ApplyPriceTiering(true);
                View.UpdateCartGrid();
                if (!string.IsNullOrEmpty(warning))
                {
                    View.ShowMessage(warning, "Ketentuan Qty Minimal", false);
                }
                await Task.CompletedTask;
            }, "Gagal merubah level harga barang kasir.");
        }

        // Fungsi pengendali logika OnCartItemQtyChangedAsync
        public async Task OnCartItemQtyChangedAsync(PosCartItemModel cartItem)
        {
            if (cartItem == null) return;

            await CatchAndReportAsync(async () =>
            {
                cartItem.ApplyPriceTiering(false);
                View.UpdateCartGrid();
                await Task.CompletedTask;
            }, "Gagal kalkulasi ulang tiering harga.");
        }

        // Fungsi pengendali logika RecalculatePricesAsync
        public async Task RecalculatePricesAsync()
        {
            if (View.CartItems == null || View.CartItems.Count == 0) return;

            await CatchAndReportAsync(async () =>
            {
                foreach (var item in View.CartItems)
                {
                    item.ApplyPriceTiering(false);
                }
                View.UpdateCartGrid();
                await Task.CompletedTask;
            }, "Gagal kalkulasi ulang harga grosir customer.");
        }
    }
}
