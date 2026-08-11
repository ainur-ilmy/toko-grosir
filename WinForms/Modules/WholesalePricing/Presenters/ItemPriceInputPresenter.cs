/* =========================================================================
 * MODULE   : ItemPriceInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Services;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Services;
using TokoGrosirDesktop.Modules.WholesalePricing.Views;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Presenters
{
    public class ItemPriceInputPresenter : BasePresenter<IItemPriceInputView>
    {
        private readonly PricingApiService _apiService;
        private readonly ItemApiService _itemApiService;

        public ItemPriceInputPresenter(IItemPriceInputView view) : base(view)
        {
            _apiService = new PricingApiService();
            _itemApiService = new ItemApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var levels = await _apiService.GetPriceLevelsAsync();
                View.SetPriceLevelsDataSource(levels);

                if (View.SelectedItemId > 0)
                {
                    var item = await _itemApiService.GetItemByIdAsync(View.SelectedItemId);
                    if (item != null)
                    {
                        var units = (item.ItemUnits != null && item.ItemUnits.Count > 0) ? item.ItemUnits : item.Units;
                        View.SetItemUnitsDataSource(units);
                    }
                }
            }, "Gagal inisialisasi form tier harga.");
        }

        // Menyimpan data ItemPrice baru ke database server backend
        public async Task SaveItemPriceAsync()
        {
            int itemUnitId = View.SelectedItemUnitId;
            int priceLevelId = View.SelectedPriceLevelId;
            decimal minQty = View.MinQty;
            decimal unitPrice = View.UnitPrice;

            if (itemUnitId <= 0 || priceLevelId <= 0 || unitPrice <= 0)
            {
                View.ShowMessage("Satuan, Level Harga, dan Harga Jual wajib diisi dengan benar.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                var req = new ItemPriceRequest
                {
                    ItemUnitId = itemUnitId,
                    PriceLevelId = priceLevelId,
                    MinQty = minQty,
                    PurchasePrice = 0,
                    SellingPrice = unitPrice,
                    UnitPrice = unitPrice,
                    Reason = "Setting Harga Tiering Grosir"
                };

                var created = await _apiService.SaveItemPriceAsync(req);
                if (created != null)
                {
                    View.ShowMessage("Harga tiering grosir berhasil disimpan.", "Sukses", false);
                    View.CloseView(true);
                }
            }, "Gagal menyimpan harga tiering.");
        }
    }
}
