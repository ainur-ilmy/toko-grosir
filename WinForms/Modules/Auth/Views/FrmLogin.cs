/* =========================================================================
 * MODULE   : FrmLogin
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Auth.Presenters;

namespace TokoGrosirDesktop.Modules.Auth.Views
{
    public partial class FrmLogin : BaseForm, ILoginView
    {
        private readonly LoginPresenter _presenter;

        public FrmLogin()
        {
            InitializeComponent();
            _presenter = new LoginPresenter(this);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Username => txtUsername.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Password => txtPassword.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool IsLoading
        {
            set
            {
                base.IsLoading = value;
                btnLogin.Enabled = !value;
                txtUsername.Enabled = !value;
                txtPassword.Enabled = !value;
                btnLogin.Text = value ? "LOGGING IN..." : "MASUK";
            }
        }

        // Fungsi pengendali logika HideView
        public void HideView()
        {
            // Intentionally no-op to prevent interrupting ShowDialog result
        }

        // Fungsi pengendali logika CloseView
        public void CloseView()
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            await _presenter.LoginAsync();
        }
    }
}
