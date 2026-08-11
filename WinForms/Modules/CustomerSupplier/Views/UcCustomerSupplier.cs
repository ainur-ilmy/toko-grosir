/* =========================================================================
 * MODULE   : UcCustomerSupplier
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.CustomerSupplier.Presenters;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Views
{
    public partial class UcCustomerSupplier : UserControl, ICustomerSupplierView
    {
        private readonly CustomerSupplierPresenter _presenter;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<CustomerModel> _custGridHelper;
        private TokoGrosirDesktop.Common.Helpers.GridTableHelper<SupplierModel> _suppGridHelper;

        public UcCustomerSupplier()
        {
            InitializeComponent();
            _presenter = new CustomerSupplierPresenter(this);

            this.Load += UcCustomerSupplier_Load;
            SetupGridCustomers();
            SetupGridSuppliers();

            _custGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<CustomerModel>(dgvCustomers);
            _suppGridHelper = new TokoGrosirDesktop.Common.Helpers.GridTableHelper<SupplierModel>(dgvSuppliers);

            txtCustSearch.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await _presenter.LoadCustomersAsync();
                }
            };

            txtSuppSearch.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await _presenter.LoadSuppliersAsync();
                }
            };
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcCustomerSupplier_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridCustomers
        private void SetupGridCustomers()
        {
            dgvCustomers.AutoGenerateColumns = false;
            dgvCustomers.Columns.Clear();

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Kode Customer",
                Width = 120
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Pelanggan",
                Width = 220
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Phone",
                HeaderText = "No. Telepon",
                Width = 130
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Address",
                HeaderText = "Alamat",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PriceLevelName",
                HeaderText = "Level Harga",
                Width = 140
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreditLimit",
                HeaderText = "Limit Kredit (Rp)",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreditTermDays",
                HeaderText = "Tempo (Hari)",
                Width = 110
            });

            dgvCustomers.CellDoubleClick += DgvCustomers_CellDoubleClick;
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridSuppliers
        private void SetupGridSuppliers()
        {
            dgvSuppliers.AutoGenerateColumns = false;
            dgvSuppliers.Columns.Clear();

            dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Kode Supplier",
                Width = 120
            });

            dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Supplier / Vendor",
                Width = 220
            });

            dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Phone",
                HeaderText = "No. Telepon",
                Width = 130
            });

            dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ContactPerson",
                HeaderText = "Contact Person (CP)",
                Width = 160
            });

            dgvSuppliers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Address",
                HeaderText = "Alamat",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvSuppliers.CellDoubleClick += DgvSuppliers_CellDoubleClick;
        }

        // Fungsi pengendali logika DgvGrid_CellPainting
        private void DgvGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            var dgv = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
                bool isDelete = dgv.Columns[e.ColumnIndex].Name.Contains("Del");
                var btnColor = isDelete ? System.Drawing.Color.FromArgb(220, 53, 69) : System.Drawing.Color.FromArgb(13, 110, 253);

                using (var brush = new System.Drawing.SolidBrush(btnColor))
                {
                    var rect = e.CellBounds;
                    rect.Inflate(-2, -2);
                    e.Graphics.FillRectangle(brush, rect);
                    TextRenderer.DrawText(e.Graphics, Convert.ToString(e.FormattedValue), dgv.Font, rect, System.Drawing.Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                e.Handled = true;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CustomerSearchKeyword => txtCustSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SupplierSearchKeyword => txtSuppSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnCustSearch.Enabled;
            set
            {
                btnCustSearch.Enabled = !value;
                btnCreateCustomer.Enabled = !value;
                btnEditCustomer.Enabled = !value;
                btnDeleteCustomer.Enabled = !value;
                btnSuppSearch.Enabled = !value;
                btnCreateSupplier.Enabled = !value;
                btnEditSupplier.Enabled = !value;
                btnDeleteSupplier.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetCustomersDataSource(List<CustomerModel> customers)
        {
            if (_custGridHelper != null)
            {
                _custGridHelper.SetData(customers);
            }
            else
            {
                dgvCustomers.DataSource = null;
                dgvCustomers.DataSource = customers;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetSuppliersDataSource(List<SupplierModel> suppliers)
        {
            if (_suppGridHelper != null)
            {
                _suppGridHelper.SetData(suppliers);
            }
            else
            {
                dgvSuppliers.DataSource = null;
                dgvSuppliers.DataSource = suppliers;
            }
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCustSearch_Click(object sender, EventArgs e)
        {
            await _presenter.LoadCustomersAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateCustomer_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCustomerInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadCustomersAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnEditCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow != null && dgvCustomers.CurrentRow.DataBoundItem is CustomerModel cust)
            {
                EditCustomer(cust);
            }
            else
            {
                ShowMessage("Pilih data pelanggan pada tabel yang ingin di-edit.", "Peringatan", false);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow != null && dgvCustomers.CurrentRow.DataBoundItem is CustomerModel cust)
            {
                var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus pelanggan '{cust.Name}'?",
                    "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    await _presenter.DeleteCustomerAsync(cust.Id);
                }
            }
            else
            {
                ShowMessage("Pilih data pelanggan pada tabel yang ingin dihapus.", "Peringatan", false);
            }
        }

        // Fungsi pengendali logika DgvCustomers_CellDoubleClick
        private void DgvCustomers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCustomers.Rows[e.RowIndex].DataBoundItem is CustomerModel cust)
            {
                EditCustomer(cust);
            }
        }

        // Memperbarui perubahan data Customer yang telah disunting pengguna
        private async void EditCustomer(CustomerModel cust)
        {
            using (var frm = new FrmCustomerInput(cust.Id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadCustomersAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSuppSearch_Click(object sender, EventArgs e)
        {
            await _presenter.LoadSuppliersAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateSupplier_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSupplierInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadSuppliersAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnEditSupplier_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow != null && dgvSuppliers.CurrentRow.DataBoundItem is SupplierModel supp)
            {
                EditSupplier(supp);
            }
            else
            {
                ShowMessage("Pilih data supplier pada tabel yang ingin di-edit.", "Peringatan", false);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteSupplier_Click(object sender, EventArgs e)
        {
            if (dgvSuppliers.CurrentRow != null && dgvSuppliers.CurrentRow.DataBoundItem is SupplierModel supp)
            {
                var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus supplier '{supp.Name}'?",
                    "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    await _presenter.DeleteSupplierAsync(supp.Id);
                }
            }
            else
            {
                ShowMessage("Pilih data supplier pada tabel yang ingin dihapus.", "Peringatan", false);
            }
        }

        // Fungsi pengendali logika DgvSuppliers_CellDoubleClick
        private void DgvSuppliers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvSuppliers.Rows[e.RowIndex].DataBoundItem is SupplierModel supp)
            {
                EditSupplier(supp);
            }
        }

        // Memperbarui perubahan data Supplier yang telah disunting pengguna
        private async void EditSupplier(SupplierModel supp)
        {
            using (var frm = new FrmSupplierInput(supp.Id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadSuppliersAsync();
                }
            }
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2 || keyData == (Keys.Control | Keys.N))
            {
                if (tabControlMain.SelectedTab == tabSuppliers)
                    BtnCreateSupplier_Click(this, EventArgs.Empty);
                else
                    BtnCreateCustomer_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F3 || keyData == (Keys.Control | Keys.F))
            {
                if (tabControlMain.SelectedTab == tabSuppliers)
                {
                    txtSuppSearch.Focus();
                    txtSuppSearch.SelectAll();
                }
                else
                {
                    txtCustSearch.Focus();
                    txtCustSearch.SelectAll();
                }
                return true;
            }
            if (keyData == Keys.F4)
            {
                if (tabControlMain.SelectedTab == tabSuppliers)
                    BtnEditSupplier_Click(this, EventArgs.Empty);
                else
                    BtnEditCustomer_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F5)
            {
                if (tabControlMain.SelectedTab == tabSuppliers)
                    BtnSuppSearch_Click(this, EventArgs.Empty);
                else
                    BtnCustSearch_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F8 || keyData == Keys.Delete)
            {
                if (tabControlMain.SelectedTab == tabSuppliers)
                    BtnDeleteSupplier_Click(this, EventArgs.Empty);
                else
                    BtnDeleteCustomer_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
