/* =========================================================================
 * MODULE   : BasePresenter
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using TokoGrosirDesktop.Common.Helpers;
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Core.Base
{
    public abstract class BasePresenter<TView> : IPresenter where TView : class, IView
    {
        protected readonly TView View;

        protected BasePresenter(TView view)
        {
            View = view ?? throw new ArgumentNullException(nameof(view));
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal halaman / modul
        public virtual Task InitializeAsync()
        {
            return Task.CompletedTask;
        }

        // Fungsi pengendali logika CatchAndReportAsync
        protected async Task CatchAndReportAsync(Func<Task> action, string defaultErrorMessage = "Terjadi kesalahan pada sistem.", string loadingMessage = "Memuat Data, Harap Tunggu...")
        {
            try
            {
                View.IsLoading = true;
                Control ownerCtrl = View as Control;
                LoadingHelper.Show(ownerCtrl, loadingMessage);

                if (action != null)
                {
                    await action();
                }
            }
            catch (Exception ex)
            {
                View.ShowMessage(ex.Message ?? defaultErrorMessage, "Error", true);
            }
            finally
            {
                LoadingHelper.Hide();
                View.IsLoading = false;
            }
        }
    }
}
