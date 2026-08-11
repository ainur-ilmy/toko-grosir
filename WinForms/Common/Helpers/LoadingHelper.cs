/* =========================================================================
 * MODULE   : LoadingHelper
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using TokoGrosirDesktop.Common.Forms;

namespace TokoGrosirDesktop.Common.Helpers
{
    public static class LoadingHelper
    {
        private static FrmSpinner _activeSpinner;
        private static readonly object _lock = new object();

        // Menampilkan form indikator loading spinner melayang di tengah layar aktif
        public static void Show(Control owner = null, string message = "Memuat Data, Harap Tunggu...")
        {
            lock (_lock)
            {
                if (_activeSpinner != null && !_activeSpinner.IsDisposed)
                {
                    _activeSpinner.UpdateMessage(message);
                    return;
                }

                _activeSpinner = new FrmSpinner(message);

                Form parentForm = (owner is Form f) ? f : (owner?.FindForm() ?? Form.ActiveForm);
                System.Drawing.Rectangle bounds;

                if (parentForm != null && parentForm.IsHandleCreated && !parentForm.IsDisposed && parentForm.Visible && parentForm.WindowState != FormWindowState.Minimized)
                {
                    bounds = parentForm.Bounds;
                }
                else
                {
                    bounds = Screen.PrimaryScreen.WorkingArea;
                }

                int centerX = bounds.X + (bounds.Width - _activeSpinner.Width) / 2;
                int centerY = bounds.Y + (bounds.Height - _activeSpinner.Height) / 2;

                _activeSpinner.StartPosition = FormStartPosition.Manual;
                _activeSpinner.Location = new System.Drawing.Point(centerX, centerY);

                if (parentForm != null && parentForm.IsHandleCreated && !parentForm.IsDisposed && parentForm.Visible)
                {
                    _activeSpinner.Show(parentForm);
                }
                else
                {
                    _activeSpinner.Show();
                }

                _activeSpinner.Refresh();
                Application.DoEvents();
            }
        }

        // Menutup dan membersihkan form indikator loading spinner dari layar
        public static void Hide()
        {
            lock (_lock)
            {
                if (_activeSpinner != null && !_activeSpinner.IsDisposed)
                {
                    _activeSpinner.Close();
                    _activeSpinner.Dispose();
                    _activeSpinner = null;
                }
            }
        }

        // Menjalankan tugas async dengan menampilkan spinner loading melayang otomatis (try-catch-finally)
        public static async Task RunAsync(Control owner, Func<Task> workAsync, string message = "Memuat Data, Harap Tunggu...")
        {
            try
            {
                Show(owner, message);
                if (workAsync != null)
                {
                    await workAsync();
                }
            }
            finally
            {
                Hide();
            }
        }

        public static async Task<T> RunAsync<T>(Control owner, Func<Task<T>> workAsync, string message = "Memuat Data, Harap Tunggu...")
        {
            try
            {
                Show(owner, message);
                if (workAsync != null)
                {
                    return await workAsync();
                }
                return default;
            }
            finally
            {
                Hide();
            }
        }
    }
}
