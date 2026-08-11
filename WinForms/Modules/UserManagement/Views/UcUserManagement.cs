/* =========================================================================
 * MODULE   : UcUserManagement
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TokoGrosirDesktop.Modules.UserManagement.Models;
using TokoGrosirDesktop.Modules.UserManagement.Presenters;

namespace TokoGrosirDesktop.Modules.UserManagement.Views
{
    public partial class UcUserManagement : UserControl, IUserManagementView
    {
        private readonly UserManagementPresenter _presenter;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<UserManagementModel> _userGridHelper;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<PermissionRowModel> _permGridHelper;

        public UcUserManagement()
        {
            InitializeComponent();
            _presenter = new UserManagementPresenter(this);

            cmbFilterRole.SelectedIndex = 0;
            cmbFilterStatus.SelectedIndex = 0;
            cmbPermRole.SelectedIndex = 0;

            this.Load += UcUserManagement_Load;

            SetupGridUsers();
            SetupGridPermissions();

            _userGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<UserManagementModel>(dgvUsers);
            _permGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<PermissionRowModel>(dgvPermissions);
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcUserManagement_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridUsers
        private void SetupGridUsers()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 60
            });

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Username",
                HeaderText = "Username",
                Width = 140
            });

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Lengkap",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Role",
                HeaderText = "Role",
                Width = 130
            });

            dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsActive",
                HeaderText = "Aktif",
                Width = 70
            });

            dgvUsers.CellDoubleClick += DgvUsers_CellDoubleClick;
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridPermissions
        private void SetupGridPermissions()
        {
            dgvPermissions.AutoGenerateColumns = false;
            dgvPermissions.Columns.Clear();
            dgvPermissions.ReadOnly = false;

            dgvPermissions.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Module",
                HeaderText = "Modul System",
                Width = 160,
                ReadOnly = true
            });

            dgvPermissions.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FeatureName",
                HeaderText = "Fitur / Hak Akses Granular",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true
            });

            dgvPermissions.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsAllowed",
                HeaderText = "Di-izinkan",
                Width = 100,
                ReadOnly = false
            });
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchKeyword => txtSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FilterRole => cmbFilterRole.SelectedItem?.ToString() ?? "SEMUA";

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FilterStatus => cmbFilterStatus.SelectedItem?.ToString() ?? "SEMUA";

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedPermissionRole => cmbPermRole.SelectedItem?.ToString() ?? "ADMIN";

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnSearch.Enabled;
            set
            {
                btnSearch.Enabled = !value;
                btnCreateUser.Enabled = !value;
                btnEditUser.Enabled = !value;
                btnDeleteUser.Enabled = !value;
                btnSavePermissions.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetUsersDataSource(List<UserManagementModel> users)
        {
            if (_userGridHelper != null) _userGridHelper.SetData(users);
            else { dgvUsers.DataSource = null; dgvUsers.DataSource = users; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPermissionsDataSource(List<PermissionRowModel> permissions)
        {
            if (_permGridHelper != null) _permGridHelper.SetData(permissions);
            else { dgvPermissions.DataSource = null; dgvPermissions.DataSource = permissions; }
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSearch_Click(object sender, EventArgs e)
        {
            await _presenter.LoadUsersAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateUser_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmUserInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadUsersAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.DataBoundItem is UserManagementModel user)
            {
                EditUser(user);
            }
            else
            {
                ShowMessage("Pilih data staff pada tabel yang ingin di-edit.", "Peringatan", false);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.DataBoundItem is UserManagementModel user)
            {
                var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus / nonaktifkan staff '{user.Name}'?",
                    "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    await _presenter.DeleteUserAsync(user.Id);
                }
            }
            else
            {
                ShowMessage("Pilih data staff pada tabel yang ingin dihapus.", "Peringatan", false);
            }
        }

        // Fungsi pengendali logika DgvUsers_CellDoubleClick
        private void DgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUsers.Rows[e.RowIndex].DataBoundItem is UserManagementModel user)
            {
                EditUser(user);
            }
        }

        // Memperbarui perubahan data User yang telah disunting pengguna
        private async void EditUser(UserManagementModel user)
        {
            using (var frm = new FrmUserInput(user.Id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadUsersAsync();
                }
            }
        }

        // Fungsi pengendali logika CmbPermRole_SelectedIndexChanged
        private void CmbPermRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            _presenter.DisplaySelectedRolePermissions();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSavePermissions_Click(object sender, EventArgs e)
        {
            var rows = dgvPermissions.DataSource as List<PermissionRowModel>;
            if (rows != null)
            {
                await _presenter.SavePermissionsAsync(rows);
            }
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2 || keyData == (Keys.Control | Keys.N))
            {
                BtnCreateUser_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F4)
            {
                BtnEditUser_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F5)
            {
                BtnSearch_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F8 || keyData == Keys.Delete)
            {
                BtnDeleteUser_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
