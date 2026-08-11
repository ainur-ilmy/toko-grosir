/* =========================================================================
 * MODULE   : FrmItemSearch
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Common.Helpers;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Services;

namespace TokoGrosirDesktop.Modules.Pos.Views
{
    public partial class FrmItemSearch : BaseForm
    {
        private readonly ItemApiService _itemApiService = new ItemApiService();
        private List<ItemModel> _allItems = new List<ItemModel>();
        private GridTableHelper<ItemModel> _gridHelper;
        public ItemModel SelectedItem { get; private set; }
        public string SelectedBarcodeOrCode { get; private set; }

        public FrmItemSearch(string initialKeyword = "")
        {
            InitializeComponent();
            txtSearch.Text = initialKeyword;
            this.Load += FrmItemSearch_Load;
            SetupGrid();
            _gridHelper = new GridTableHelper<ItemModel>(dgvItems);
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmItemSearch_Load(object sender, EventArgs e)
        {
            await LoadItemsAsync();
            txtSearch.Focus();
            if (!string.IsNullOrEmpty(txtSearch.Text))
            {
                txtSearch.SelectionStart = txtSearch.Text.Length;
            }
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel Grid
        private void SetupGrid()
        {
            dgvItems.AutoGenerateColumns = false;
            dgvItems.Columns.Clear();

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Kode Barang",
                Width = 120
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Barang",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CategoryName",
                HeaderText = "Kategori",
                Width = 130
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "BaseUnitName",
                HeaderText = "Satuan Utama",
                Width = 120
            });
        }

        private async System.Threading.Tasks.Task LoadItemsAsync()
        {
            await LoadingHelper.RunAsync(this, async () =>
            {
                try
                {
                    _allItems = await _itemApiService.GetItemsAsync();
                    FilterGrid();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Gagal memuat katalog barang: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }, "Memuat Katalog Barang POS...");
        }

        // Menyaring baris data tabel berdasarkan kata kunci pencarian secara real-time
        private void FilterGrid()
        {
            if (_gridHelper != null)
            {
                _gridHelper.SetData(_allItems);
            }
            else
            {
                string query = txtSearch.Text?.Trim().ToLower() ?? "";
                if (string.IsNullOrEmpty(query))
                {
                    dgvItems.DataSource = null;
                    dgvItems.DataSource = _allItems;
                }
                else
                {
                    var filtered = _allItems.FindAll(i =>
                        (i.Code != null && i.Code.ToLower().Contains(query)) ||
                        (i.Name != null && i.Name.ToLower().Contains(query)) ||
                        (i.CategoryName != null && i.CategoryName.ToLower().Contains(query)));

                    dgvItems.DataSource = null;
                    dgvItems.DataSource = filtered;
                }
            }
        }

        // Fungsi pengendali logika TxtSearch_TextChanged
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterGrid();
        }

        // Fungsi pengendali logika TxtSearch_KeyDown
        private void TxtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && dgvItems.Rows.Count > 0)
            {
                dgvItems.Focus();
                if (dgvItems.Rows.Count > 0) dgvItems.Rows[0].Selected = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SelectCurrentItem();
            }
        }

        // Fungsi pengendali logika DgvItems_KeyDown
        private void DgvItems_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SelectCurrentItem();
            }
        }

        // Fungsi pengendali logika DgvItems_CellDoubleClick
        private void DgvItems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                SelectCurrentItem();
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnSelect_Click(object sender, EventArgs e)
        {
            SelectCurrentItem();
        }

        // Fungsi pengendali logika SelectCurrentItem
        private void SelectCurrentItem()
        {
            if (dgvItems.CurrentRow != null && dgvItems.CurrentRow.DataBoundItem is ItemModel item)
            {
                SelectedItem = item;
                SelectedBarcodeOrCode = item.Code;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Pilih barang dari tabel terlebih dahulu.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            FilterGrid();
        }
    }
}
