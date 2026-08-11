/* =========================================================================
 * MODULE   : BaseForm
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Interfaces;

namespace TokoGrosirDesktop.Core.Base
{
    public class BaseForm : Form, IView
    {
        private bool _isLoading;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual bool IsLoading
        {
            get => _isLoading;
            set => _isLoading = value;
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public virtual void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }
    }
}
