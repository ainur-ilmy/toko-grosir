/* =========================================================================
 * MODULE   : UcSystemSettings
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Modules.SystemSettings.Models;
using TokoGrosirDesktop.Modules.SystemSettings.Presenters;

namespace TokoGrosirDesktop.Modules.SystemSettings.Views
{
    public partial class UcSystemSettings : UserControl, ISystemSettingsView
    {
        private readonly SystemSettingsPresenter _presenter;

        public UcSystemSettings()
        {
            InitializeComponent();
            _presenter = new SystemSettingsPresenter(this);

            this.Load += UcSystemSettings_Load;
            SetupGridPaymentMethods();
            SetupGridBackups();
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcSystemSettings_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridPaymentMethods
        private void SetupGridPaymentMethods()
        {
            dgvPaymentMethods.AutoGenerateColumns = false;
            dgvPaymentMethods.Columns.Clear();

            dgvPaymentMethods.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Kode Metode",
                Width = 120
            });

            dgvPaymentMethods.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Metode Pembayaran",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPaymentMethods.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "IsActive",
                HeaderText = "Status Aktif",
                Width = 110
            });

            dgvPaymentMethods.Columns.Add(new DataGridViewCheckBoxColumn
            {
                DataPropertyName = "RequiresReference",
                HeaderText = "Butuh Ref No",
                Width = 120
            });

            var btnEdit = new DataGridViewButtonColumn
            {
                Name = "ColEditPm",
                HeaderText = "Edit",
                Text = "✏️ Edit",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dgvPaymentMethods.Columns.Add(btnEdit);

            var btnDel = new DataGridViewButtonColumn
            {
                Name = "ColDelPm",
                HeaderText = "Hapus",
                Text = "🗑️ Hapus",
                UseColumnTextForButtonValue = true,
                Width = 90
            };
            dgvPaymentMethods.Columns.Add(btnDel);
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridBackups
        private void SetupGridBackups()
        {
            dgvBackups.AutoGenerateColumns = false;
            dgvBackups.Columns.Clear();

            dgvBackups.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FileName",
                HeaderText = "Nama File Backup (.sql/.zip)",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvBackups.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreatedAt",
                HeaderText = "Waktu Backup dibuat",
                Width = 180
            });

            dgvBackups.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SizeBytes",
                HeaderText = "Ukuran File (Bytes)",
                Width = 150
            });
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StoreName
        {
            get => txtStoreName.Text;
            set => txtStoreName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StoreAddress
        {
            get => txtAddress.Text;
            set => txtAddress.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StorePhone
        {
            get => txtPhone.Text;
            set => txtPhone.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ReceiptFooter
        {
            get => txtFooter.Text;
            set => txtFooter.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnSaveStore.Enabled;
            set
            {
                btnSaveStore.Enabled = !value;
                btnCreatePaymentMethod.Enabled = !value;
                btnCreateBackup.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPaymentMethodsDataSource(List<PaymentMethodModel> list)
        {
            dgvPaymentMethods.DataSource = null;
            dgvPaymentMethods.DataSource = list;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetBackupsDataSource(List<BackupItemModel> list)
        {
            dgvBackups.DataSource = null;
            dgvBackups.DataSource = list;
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSaveStore_Click(object sender, EventArgs e)
        {
            await _presenter.SaveStoreProfileAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreatePaymentMethod_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmPaymentMethodInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadPaymentMethodsAsync();
                }
            }
        }

        // Fungsi pengendali logika DgvPaymentMethods_CellContentClick
        private async void DgvPaymentMethods_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var pm = (PaymentMethodModel)dgvPaymentMethods.Rows[e.RowIndex].DataBoundItem;
                if (dgvPaymentMethods.Columns[e.ColumnIndex].Name == "ColEditPm")
                {
                    using (var frm = new FrmPaymentMethodInput(pm.Id))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            await _presenter.LoadPaymentMethodsAsync();
                        }
                    }
                }
                else if (dgvPaymentMethods.Columns[e.ColumnIndex].Name == "ColDelPm")
                {
                    var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus metode bayar '{pm.Name}'?",
                        "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        await _presenter.DeletePaymentMethodAsync(pm.Id);
                    }
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateBackup_Click(object sender, EventArgs e)
        {
            await _presenter.CreateBackupAsync();
        }
    }
}
