/* =========================================================================
 * MODULE   : FrmMain
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Drawing;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Session;
using TokoGrosirDesktop.Modules.Auth.Views;
using TokoGrosirDesktop.Modules.CustomerSupplier.Views;
using TokoGrosirDesktop.Modules.MasterBarang.Views;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views;
using TokoGrosirDesktop.Modules.Pos.Views;
using TokoGrosirDesktop.Modules.Purchasing.Views;
using TokoGrosirDesktop.Modules.Reporting.Views;
using TokoGrosirDesktop.Modules.Sales.Views;
using TokoGrosirDesktop.Modules.SalesCredit.Views;
using TokoGrosirDesktop.Modules.SystemSettings.Views;
using TokoGrosirDesktop.Modules.UserManagement.Views;
using TokoGrosirDesktop.Modules.Warehouse.Views;
using TokoGrosirDesktop.Modules.WholesalePricing.Views;

namespace TokoGrosirDesktop
{
    public partial class FrmMain : Form
    {
        private UserControl _activeModule;
        private bool _isSidebarCollapsed = false;

        public FrmMain()
        {
            InitializeComponent();
            this.Load += FrmMain_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private void FrmMain_Load(object sender, EventArgs e)
        {
            try
            {
                lblUserSession.Text = $"User: {SessionManager.Name ?? "Admin"} ({SessionManager.Role ?? "STAFF"})";
                LoadModule(new UcPos());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Gagal memuat layar utama: {ex.Message}", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Mengganti modul aktif yang ditampilkan pada area layar utama aplikasi
        private void LoadModule(UserControl uc)
        {
            if (uc == null) return;
            try
            {
                panelMainContent.SuspendLayout();
                panelMainContent.Controls.Clear();
                if (_activeModule != null && !_activeModule.IsDisposed)
                {
                    _activeModule.Dispose();
                }
                _activeModule = uc;
                _activeModule.Dock = DockStyle.Fill;
                panelMainContent.Controls.Add(_activeModule);
                panelMainContent.ResumeLayout(true);
            }
            catch (Exception ex)
            {
                panelMainContent.ResumeLayout(true);
                MessageBox.Show($"Gagal memuat modul: {ex.Message}", "Error Modul", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mengubah mode tampilan sidebar antara ringkas (compact 60px) dan penuh (260px)
        private void BtnToggleSidebar_Click(object sender, EventArgs e)
        {
            ToggleSidebar();
        }

        // Mengubah mode tampilan sidebar antara ringkas (compact 60px) dan penuh (260px)
        private void ToggleSidebar()
        {
            _isSidebarCollapsed = !_isSidebarCollapsed;
            panelSidebar.SuspendLayout();

            if (_isSidebarCollapsed)
            {
                panelSidebar.Width = 60;
                btnToggleSidebar.Location = new Point(10, 10);
                btnToggleSidebar.Text = "▶";
                lblBrand.Visible = false;
                lblUserSession.Visible = false;

                btnNavPos.Text = "💳";
                btnNavBarang.Text = "📦";
                btnNavKategori.Text = "🏷️";
                btnNavHarga.Text = "💲";
                btnNavEntitas.Text = "👥";
                btnNavWarehouse.Text = "🏬";
                btnNavPurchasing.Text = "🛒";
                btnNavSalesCredit.Text = "📜";
                btnNavUsers.Text = "🔑";
                btnNavSettings.Text = "⚙️";
                btnNavReports.Text = "📊";
                btnLogout.Text = "🚪";

                btnNavPos.Size = new Size(44, 42);
                btnNavBarang.Size = new Size(44, 42);
                btnNavKategori.Size = new Size(44, 42);
                btnNavHarga.Size = new Size(44, 42);
                btnNavEntitas.Size = new Size(44, 42);
                btnNavWarehouse.Size = new Size(44, 42);
                btnNavPurchasing.Size = new Size(44, 42);
                btnNavSalesCredit.Size = new Size(44, 42);
                btnNavUsers.Size = new Size(44, 42);
                btnNavSettings.Size = new Size(44, 42);
                btnNavReports.Size = new Size(44, 42);
                btnLogout.Size = new Size(44, 45);

                btnNavPos.TextAlign = ContentAlignment.MiddleCenter;
                btnNavBarang.TextAlign = ContentAlignment.MiddleCenter;
                btnNavKategori.TextAlign = ContentAlignment.MiddleCenter;
                btnNavHarga.TextAlign = ContentAlignment.MiddleCenter;
                btnNavEntitas.TextAlign = ContentAlignment.MiddleCenter;
                btnNavWarehouse.TextAlign = ContentAlignment.MiddleCenter;
                btnNavPurchasing.TextAlign = ContentAlignment.MiddleCenter;
                btnNavSalesCredit.TextAlign = ContentAlignment.MiddleCenter;
                btnNavUsers.TextAlign = ContentAlignment.MiddleCenter;
                btnNavSettings.TextAlign = ContentAlignment.MiddleCenter;
                btnNavReports.TextAlign = ContentAlignment.MiddleCenter;
                btnLogout.TextAlign = ContentAlignment.MiddleCenter;
            }
            else
            {
                panelSidebar.Width = 260;
                btnToggleSidebar.Location = new Point(215, 10);
                btnToggleSidebar.Text = "◀";
                lblBrand.Visible = true;
                lblUserSession.Visible = true;

                btnNavPos.Text = "💳 Kasir POS";
                btnNavBarang.Text = "📦 Katalog Barang";
                btnNavKategori.Text = "🏷️ Kategori & Satuan";
                btnNavHarga.Text = "💲 Harga Grosir Tiering";
                btnNavEntitas.Text = "👥 Customer Supplier";
                btnNavWarehouse.Text = "🏬 Stok Warehouse";
                btnNavPurchasing.Text = "🛒 Purchasing PO";
                btnNavSalesCredit.Text = "📜 Piutang Retur Sales";
                btnNavUsers.Text = "🔑 User Management";
                btnNavSettings.Text = "⚙️ System Settings";
                btnNavReports.Text = "📊 Laporan Analitik";
                btnLogout.Text = "🚪 KELUAR / LOGOUT";

                btnNavPos.Size = new Size(240, 42);
                btnNavBarang.Size = new Size(240, 42);
                btnNavKategori.Size = new Size(240, 42);
                btnNavHarga.Size = new Size(240, 42);
                btnNavEntitas.Size = new Size(240, 42);
                btnNavWarehouse.Size = new Size(240, 42);
                btnNavPurchasing.Size = new Size(240, 42);
                btnNavSalesCredit.Size = new Size(240, 42);
                btnNavUsers.Size = new Size(240, 42);
                btnNavSettings.Size = new Size(240, 42);
                btnNavReports.Size = new Size(240, 42);
                btnLogout.Size = new Size(240, 45);

                btnNavPos.TextAlign = ContentAlignment.MiddleLeft;
                btnNavBarang.TextAlign = ContentAlignment.MiddleLeft;
                btnNavKategori.TextAlign = ContentAlignment.MiddleLeft;
                btnNavHarga.TextAlign = ContentAlignment.MiddleLeft;
                btnNavEntitas.TextAlign = ContentAlignment.MiddleLeft;
                btnNavWarehouse.TextAlign = ContentAlignment.MiddleLeft;
                btnNavPurchasing.TextAlign = ContentAlignment.MiddleLeft;
                btnNavSalesCredit.TextAlign = ContentAlignment.MiddleLeft;
                btnNavUsers.TextAlign = ContentAlignment.MiddleLeft;
                btnNavSettings.TextAlign = ContentAlignment.MiddleLeft;
                btnNavReports.TextAlign = ContentAlignment.MiddleLeft;
                btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            }

            panelSidebar.ResumeLayout(true);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavPos_Click(object sender, EventArgs e) => LoadModule(new UcPos());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavBarang_Click(object sender, EventArgs e) => LoadModule(new UcMasterBarang());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavKategori_Click(object sender, EventArgs e) => LoadModule(new UcMasterKategoriSatuan());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavHarga_Click(object sender, EventArgs e) => LoadModule(new UcWholesalePricing());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavEntitas_Click(object sender, EventArgs e) => LoadModule(new UcCustomerSupplier());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavWarehouse_Click(object sender, EventArgs e) => LoadModule(new UcWarehouse());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavPurchasing_Click(object sender, EventArgs e) => LoadModule(new UcPurchasing());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavSalesCredit_Click(object sender, EventArgs e) => LoadModule(new UcSales());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavUsers_Click(object sender, EventArgs e) => LoadModule(new UcUserManagement());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavSettings_Click(object sender, EventArgs e) => LoadModule(new UcSystemSettings());
        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnNavReports_Click(object sender, EventArgs e) => LoadModule(new UcReporting());

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Apakah Anda yakin ingin keluar dari aplikasi?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                SessionManager.Clear();
                this.Close();
            }
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.B) || keyData == Keys.F11)
            {
                ToggleSidebar();
                return true;
            }
            if (keyData == (Keys.Alt | Keys.D1)) { BtnNavPos_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.D2)) { BtnNavBarang_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.D3)) { BtnNavKategori_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.D4)) { BtnNavHarga_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.D5)) { BtnNavEntitas_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.D6)) { BtnNavWarehouse_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.D7)) { BtnNavPurchasing_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.D8)) { BtnNavSalesCredit_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.D9)) { BtnNavUsers_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.D0)) { BtnNavSettings_Click(this, EventArgs.Empty); return true; }
            if (keyData == (Keys.Alt | Keys.L)) { BtnLogout_Click(this, EventArgs.Empty); return true; }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
