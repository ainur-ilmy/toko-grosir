/* =========================================================================
 * MODULE   : UcProfileSettings
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using TokoGrosirDesktop.Modules.Auth.Models;
using TokoGrosirDesktop.Modules.Auth.Presenters;

namespace TokoGrosirDesktop.Modules.Auth.Views
{
    public partial class UcProfileSettings : UserControl, IProfileView
    {
        private readonly ProfilePresenter _presenter;
        private string _photoPath = "";

        public UcProfileSettings()
        {
            InitializeComponent();
            _presenter = new ProfilePresenter(this);

            this.Load += UcProfileSettings_Load;
            
            SetupGridSessions();
            SetupGridActivities();
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcProfileSettings_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridSessions
        private void SetupGridSessions()
        {
            dgvSessions.AutoGenerateColumns = false;
            dgvSessions.Columns.Clear();

            dgvSessions.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "IpAddress",
                HeaderText = "IP Address",
                Width = 120
            });

            dgvSessions.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UserAgent",
                HeaderText = "Browser/Aplikasi",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvSessions.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LastActive",
                HeaderText = "Terakhir Aktif",
                Width = 180
            });

            var btnCol = new DataGridViewButtonColumn
            {
                Name = "ColAksi",
                HeaderText = "Aksi",
                Text = "Hentikan",
                UseColumnTextForButtonValue = true,
                Width = 100
            };
            dgvSessions.Columns.Add(btnCol);
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridActivities
        private void SetupGridActivities()
        {
            dgvActivities.AutoGenerateColumns = false;
            dgvActivities.Columns.Clear();

            dgvActivities.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreatedAt",
                HeaderText = "Tanggal/Waktu",
                Width = 200
            });

            dgvActivities.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Activity",
                HeaderText = "Aktivitas",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DisplayName
        {
            get => txtNewName.Text;
            set => txtNewName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Username
        {
            get => lblUsernameVal.Text;
            set => lblUsernameVal.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Role
        {
            get => lblRoleVal.Text;
            set => lblRoleVal.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NewName
        {
            get => txtNewName.Text;
            set => txtNewName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string NewPassword
        {
            get => txtNewPassword.Text;
            set => txtNewPassword.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PhotoPath
        {
            get => _photoPath;
            set => _photoPath = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PhotoUrl
        {
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    try
                    {
                        picProfile.ImageLocation = value;
                    }
                    catch
                    {
                        picProfile.Image = null;
                    }
                }
                else
                {
                    picProfile.Image = null;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnSaveProfile.Enabled;
            set
            {
                btnSaveProfile.Enabled = !value;
                btnBrowsePhoto.Enabled = !value;
                txtNewName.Enabled = !value;
                txtNewPassword.Enabled = !value;
                btnRefreshSessions.Enabled = !value;
                btnRefreshActivities.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetSessionsDataSource(List<UserSessionModel> sessions)
        {
            dgvSessions.DataSource = null;
            dgvSessions.DataSource = sessions;
            
            for (int i = 0; i < dgvSessions.Rows.Count; i++)
            {
                var session = (UserSessionModel)dgvSessions.Rows[i].DataBoundItem;
                if (session.IsCurrent)
                {
                    dgvSessions.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(233, 245, 233);
                }
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetActivitiesDataSource(List<ActivityLogModel> activities)
        {
            dgvActivities.DataSource = null;
            dgvActivities.DataSource = activities;
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnBrowsePhoto_Click(object sender, EventArgs e)
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _photoPath = openFileDialog.FileName;
                    picProfile.Image = Image.FromFile(_photoPath);
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSaveProfile_Click(object sender, EventArgs e)
        {
            await _presenter.UpdateProfileAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnRefreshSessions_Click(object sender, EventArgs e)
        {
            await _presenter.LoadSessionsAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnRefreshActivities_Click(object sender, EventArgs e)
        {
            await _presenter.LoadActivitiesAsync();
        }

        // Fungsi pengendali logika DgvSessions_CellContentClick
        private async void DgvSessions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSessions.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                var session = (UserSessionModel)dgvSessions.Rows[e.RowIndex].DataBoundItem;
                if (session.IsCurrent)
                {
                    ShowMessage("Anda tidak dapat menghentikan sesi yang sedang aktif digunakan.", "Peringatan", false);
                    return;
                }

                var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghentikan sesi ini ({session.IpAddress})?", 
                    "Konfirmasi Sesi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (confirm == DialogResult.Yes)
                {
                    await _presenter.RevokeSessionAsync(session.Id);
                }
            }
        }
    }
}
