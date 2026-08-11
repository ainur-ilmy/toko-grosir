/* =========================================================================
 * MODULE   : SalesReturnInputPresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Sales.Models;
using TokoGrosirDesktop.Modules.Sales.Services;
using TokoGrosirDesktop.Modules.Sales.Views;

namespace TokoGrosirDesktop.Modules.Sales.Presenters
{
    public class SalesReturnInputPresenter : BasePresenter<ISalesReturnInputView>
    {
        private readonly SalesApiService _salesApiService;

        public SalesReturnInputPresenter(ISalesReturnInputView view) : base(view)
        {
            _salesApiService = new SalesApiService();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public override async Task InitializeAsync()
        {
            await CatchAndReportAsync(async () =>
            {
                var sales = await _salesApiService.GetPostedSalesAsync();
                View.SetSalesDataSource(sales);
            }, "Gagal memuat rujukan faktur penjualan POS.");
        }

        // Menyimpan data Return baru ke database server backend
        public async Task SaveReturnAsync()
        {
            if (View.SelectedSaleId <= 0)
            {
                View.ShowMessage("Silakan pilih Rujukan Faktur Penjualan POS terlebih dahulu.", "Peringatan", false);
                return;
            }

            var items = View.ReturnItems;
            if (items == null || items.Count == 0)
            {
                View.ShowMessage("Minimal harus ada 1 item barang yang diretur.", "Peringatan", false);
                return;
            }

            bool hasValidQty = false;
            foreach (var item in items)
            {
                if (item.Qty > item.PurchasedQty)
                {
                    View.ShowMessage($"Kuantitas diretur ({item.Qty}) untuk barang '{item.ItemName}' melebihi kuantitas yang dibeli ({item.PurchasedQty}).", "Peringatan Qty Retur", false);
                    return;
                }

                if (item.Qty > 0)
                {
                    hasValidQty = true;
                }
            }

            if (!hasValidQty)
            {
                View.ShowMessage("Kuantitas barang diretur harus lebih besar dari 0.", "Peringatan", false);
                return;
            }

            await CatchAndReportAsync(async () =>
            {
                string retNum = $"RET-SLS-{DateTime.Now:yyyyMMddHHmmss}";

                var req = new SalesReturnRequest
                {
                    SalesId = View.SelectedSaleId,
                    ReturnNumber = retNum,
                    TransactionDate = DateTime.Now.ToString("yyyy-MM-dd"),
                    RefundType = View.RefundType,
                    Reason = View.Notes,
                    Status = View.ReturnStatus,
                    Details = items
                };

                if (View.ExistingReturnId > 0)
                {
                    await _salesApiService.UpdateSalesReturnAsync(View.ExistingReturnId, req);
                    if (View.ReturnStatus == "POSTED")
                    {
                        await _salesApiService.PostSalesReturnAsync(View.ExistingReturnId);
                    }
                    View.ShowMessage($"Nota retur penjualan berstatus {View.ReturnStatus} berhasil diproses.", "Sukses", false);
                }
                else
                {
                    await _salesApiService.CreateSalesReturnAsync(req);
                    View.ShowMessage($"Nota retur penjualan berstatus {View.ReturnStatus} berhasil diproses.", "Sukses", false);
                }

                View.CloseView(true);
            }, "Gagal menyimpan retur penjualan.");
        }
    }
}
