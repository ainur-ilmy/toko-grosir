/* =========================================================================
 * MODULE   : UcMasterBarang
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Common.Helpers;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Presenters;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;

namespace TokoGrosirDesktop.Modules.MasterBarang.Views
{
    public partial class UcMasterBarang : UserControl, IMasterBarangView
    {
        private readonly MasterBarangPresenter _presenter;
        private List<CategoryModel> _filterCategories;
        private GridTableHelper<ItemModel> _gridHelper;

        public UcMasterBarang()
        {
            InitializeComponent();
            _presenter = new MasterBarangPresenter(this);

            this.Load += UcMasterBarang_Load;
            SetupGridItems();
            _gridHelper = new GridTableHelper<ItemModel>(dgvItems);
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcMasterBarang_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
            cmbCategoryFilter.SelectedIndexChanged += async (s, ev) => await _presenter.LoadItemsAsync();
            txtSearch.KeyDown += async (s, ev) =>
            {
                if (ev.KeyCode == Keys.Enter)
                {
                    ev.SuppressKeyPress = true;
                    await _presenter.LoadItemsAsync();
                }
            };
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridItems
        private void SetupGridItems()
        {
            dgvItems.AutoGenerateColumns = false;
            dgvItems.Columns.Clear();

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Kode",
                Width = 120
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Barang Katalog",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CategoryName",
                HeaderText = "Kategori",
                Width = 150
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "BaseUnitName",
                HeaderText = "Satuan Utama",
                Width = 120
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Barcode",
                HeaderText = "Barcode Primary",
                Width = 150
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MinStock",
                HeaderText = "Min Stock",
                Width = 90
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaxStock",
                HeaderText = "Max Stock",
                Width = 90
            });

            dgvItems.CellDoubleClick += DgvItems_CellDoubleClick;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchKeyword => txtSearch.Text;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SelectedCategoryId
        {
            get
            {
                if (cmbCategoryFilter.SelectedIndex > 0 && _filterCategories != null)
                {
                    return _filterCategories[cmbCategoryFilter.SelectedIndex - 1].Id;
                }
                return null;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnSearch.Enabled;
            set
            {
                btnSearch.Enabled = !value;
                btnCreateItem.Enabled = !value;
                btnEditItem.Enabled = !value;
                btnDeleteItem.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetCategoriesFilterDataSource(List<CategoryModel> categories)
        {
            _filterCategories = categories ?? new List<CategoryModel>();
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add("SEMUA KATEGORI");
            foreach (var cat in _filterCategories)
            {
                cmbCategoryFilter.Items.Add(cat.Name);
            }
            cmbCategoryFilter.SelectedIndex = 0;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemsDataSource(List<ItemModel> items)
        {
            if (_gridHelper != null)
            {
                _gridHelper.SetData(items);
            }
            else
            {
                dgvItems.DataSource = null;
                dgvItems.DataSource = items;
            }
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
            await _presenter.LoadItemsAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateItem_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmItemInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadItemsAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnEditItem_Click(object sender, EventArgs e)
        {
            await EditHelper.EditSelectedGridRowAsync<ItemModel>(
                this, dgvItems, async item => await EditItemAsync(item), "barang");
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteItem_Click(object sender, EventArgs e)
        {
            await DeleteHelper.ConfirmAndDeleteSelectedGridRowAsync<ItemModel>(
                this, dgvItems, item => item.Name, async item => await _presenter.DeleteItemAsync(item.Id), "barang");
        }

        // Fungsi pengendali logika DgvItems_CellDoubleClick
        private async void DgvItems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvItems.Rows[e.RowIndex].DataBoundItem is ItemModel item)
            {
                await EditItemAsync(item);
            }
        }

        private async System.Threading.Tasks.Task EditItemAsync(ItemModel item)
        {
            using (var frm = new FrmItemInput(item.Id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadItemsAsync();
                }
            }
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2 || keyData == (Keys.Control | Keys.N))
            {
                BtnCreateItem_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F3 || keyData == (Keys.Control | Keys.F))
            {
                txtSearch.Focus();
                txtSearch.SelectAll();
                return true;
            }
            if (keyData == Keys.F4)
            {
                BtnEditItem_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F5)
            {
                BtnSearch_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F8 || keyData == Keys.Delete)
            {
                BtnDeleteItem_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
