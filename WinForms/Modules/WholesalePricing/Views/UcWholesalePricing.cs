/* =========================================================================
 * MODULE   : UcWholesalePricing
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Common.Helpers;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;
using TokoGrosirDesktop.Modules.WholesalePricing.Presenters;

namespace TokoGrosirDesktop.Modules.WholesalePricing.Views
{
    public partial class UcWholesalePricing : UserControl, IWholesalePricingView
    {
        private readonly WholesalePricingPresenter _presenter;
        private List<ItemModel> _items;
        private GridTableHelper<PriceLevelModel> _levelGridHelper;
        private GridTableHelper<ItemPriceModel> _priceGridHelper;
        private GridTableHelper<PriceHistoryModel> _historyGridHelper;

        public UcWholesalePricing()
        {
            InitializeComponent();
            _presenter = new WholesalePricingPresenter(this);

            this.Load += UcWholesalePricing_Load;
            SetupGridLevels();
            SetupGridPrices();
            SetupGridHistories();

            _levelGridHelper = new GridTableHelper<PriceLevelModel>(dgvPriceLevels);
            _priceGridHelper = new GridTableHelper<ItemPriceModel>(dgvItemPrices);
            _historyGridHelper = new GridTableHelper<PriceHistoryModel>(dgvPriceHistories);
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcWholesalePricing_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridLevels
        private void SetupGridLevels()
        {
            dgvPriceLevels.AutoGenerateColumns = false;
            dgvPriceLevels.Columns.Clear();
            dgvPriceLevels.CellDoubleClick -= DgvPriceLevels_CellDoubleClick;
            dgvPriceLevels.CellDoubleClick += DgvPriceLevels_CellDoubleClick;

            dgvPriceLevels.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Visible = false
            });

            dgvPriceLevels.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Kode Level",
                Width = 140
            });

            dgvPriceLevels.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Level Harga",
                Width = 240
            });

            dgvPriceLevels.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Description",
                HeaderText = "Keterangan",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridPrices
        private void SetupGridPrices()
        {
            dgvItemPrices.AutoGenerateColumns = false;
            dgvItemPrices.Columns.Clear();
            dgvItemPrices.CellDoubleClick -= DgvItemPrices_CellDoubleClick;
            dgvItemPrices.CellDoubleClick += DgvItemPrices_CellDoubleClick;

            dgvItemPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Visible = false
            });

            dgvItemPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PriceLevelNameDisplay",
                HeaderText = "Kode / Level Harga",
                Width = 180
            });

            dgvItemPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitNameDisplay",
                HeaderText = "Satuan Kemasan",
                Width = 140
            });

            dgvItemPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MinQty",
                HeaderText = "Minimal Qty Belanja",
                Width = 150
            });

            dgvItemPrices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SellingPriceDisplay",
                HeaderText = "Harga Jual / Unit (Rp)",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridHistories
        private void SetupGridHistories()
        {
            dgvPriceHistories.AutoGenerateColumns = false;
            dgvPriceHistories.Columns.Clear();

            dgvPriceHistories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ChangedAtDisplay",
                HeaderText = "Tanggal Perubahan",
                Width = 160
            });

            dgvPriceHistories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ItemNameDisplay",
                HeaderText = "Nama Barang",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvPriceHistories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitNameDisplay",
                HeaderText = "Satuan",
                Width = 110
            });

            dgvPriceHistories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PriceTypeDisplay",
                HeaderText = "Tipe",
                Width = 120
            });

            dgvPriceHistories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OldPriceDisplay",
                HeaderText = "Harga Lama (Rp)",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvPriceHistories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NewPriceDisplay",
                HeaderText = "Harga Baru (Rp)",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2" }
            });

            dgvPriceHistories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ChangedByNameDisplay",
                HeaderText = "Diubah Oleh",
                Width = 150
            });
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SelectedItemId
        {
            get
            {
                if (cmbItems.SelectedIndex >= 0 && _items != null && _items.Count > cmbItems.SelectedIndex)
                {
                    return _items[cmbItems.SelectedIndex].Id;
                }
                return null;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsLoading
        {
            get => !btnCreateLevel.Enabled;
            set
            {
                btnCreateLevel.Enabled = !value;
                btnEditLevel.Enabled = !value;
                btnDeleteLevel.Enabled = !value;
                btnCreateItemPrice.Enabled = !value;
                if (btnEditItemPrice != null) btnEditItemPrice.Enabled = !value;
                if (btnDeleteItemPrice != null) btnDeleteItemPrice.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPriceLevelsDataSource(List<PriceLevelModel> levels)
        {
            if (_levelGridHelper != null) _levelGridHelper.SetData(levels);
            else { dgvPriceLevels.DataSource = null; dgvPriceLevels.DataSource = levels; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemsComboDataSource(List<ItemModel> items)
        {
            _items = items ?? new List<ItemModel>();
            cmbItems.Items.Clear();
            foreach (var i in _items)
            {
                cmbItems.Items.Add($"{i.Code} - {i.Name}");
            }
            if (cmbItems.Items.Count > 0) cmbItems.SelectedIndex = 0;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemPricesDataSource(List<ItemPriceModel> itemPrices)
        {
            if (_priceGridHelper != null) _priceGridHelper.SetData(itemPrices);
            else { dgvItemPrices.DataSource = null; dgvItemPrices.DataSource = itemPrices; }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPriceHistoriesDataSource(List<PriceHistoryModel> histories)
        {
            if (_historyGridHelper != null) _historyGridHelper.SetData(histories);
            else { dgvPriceHistories.DataSource = null; dgvPriceHistories.DataSource = histories; }
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateLevel_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmPriceLevelInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadPriceLevelsAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnEditLevel_Click(object sender, EventArgs e)
        {
            await EditHelper.EditSelectedGridRowAsync<PriceLevelModel>(
                this,
                dgvPriceLevels,
                async level =>
                {
                    using (var frm = new FrmPriceLevelInput(level.Id))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            await _presenter.LoadPriceLevelsAsync();
                        }
                    }
                },
                "level harga"
            );
        }

        // Fungsi pengendali logika DgvPriceLevels_CellDoubleClick
        private void DgvPriceLevels_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnEditLevel_Click(sender, e);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteLevel_Click(object sender, EventArgs e)
        {
            await DeleteHelper.ConfirmAndDeleteSelectedGridRowAsync<PriceLevelModel>(
                this,
                dgvPriceLevels,
                level => level.Name,
                async level =>
                {
                    return await _presenter.DeletePriceLevelAsync(level.Id);
                },
                "level harga"
            );
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (tabControlMain.SelectedTab == tabPriceLevels)
            {
                if (keyData == Keys.F2 || keyData == (Keys.Control | Keys.N))
                {
                    BtnCreateLevel_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F4)
                {
                    BtnEditLevel_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F8 || keyData == Keys.Delete)
                {
                    BtnDeleteLevel_Click(this, EventArgs.Empty);
                    return true;
                }
            }
            else if (tabControlMain.SelectedTab == tabTieringPrices)
            {
                if (keyData == Keys.F2 || keyData == (Keys.Control | Keys.N))
                {
                    BtnCreateItemPrice_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F4)
                {
                    BtnEditItemPrice_Click(this, EventArgs.Empty);
                    return true;
                }
                if (keyData == Keys.F8 || keyData == Keys.Delete)
                {
                    BtnDeleteItemPrice_Click(this, EventArgs.Empty);
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Fungsi pengendali logika CmbItems_SelectedIndexChanged
        private async void CmbItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            await _presenter.LoadItemPricesAsync();
            await _presenter.LoadPriceHistoriesAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateItemPrice_Click(object sender, EventArgs e)
        {
            if (!SelectedItemId.HasValue || SelectedItemId.Value <= 0)
            {
                ShowMessage("Pilih barang terlebih dahulu.", "Peringatan", false);
                return;
            }

            using (var frm = new FrmItemPriceInput(SelectedItemId.Value))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadItemPricesAsync();
                    await _presenter.LoadPriceHistoriesAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnEditItemPrice_Click(object sender, EventArgs e)
        {
            if (!SelectedItemId.HasValue || SelectedItemId.Value <= 0)
            {
                ShowMessage("Pilih barang terlebih dahulu.", "Peringatan", false);
                return;
            }

            await EditHelper.EditSelectedGridRowAsync<ItemPriceModel>(
                this,
                dgvItemPrices,
                async itemPrice =>
                {
                    using (var frm = new FrmItemPriceInput(SelectedItemId.Value, itemPrice))
                    {
                        if (frm.ShowDialog() == DialogResult.OK)
                        {
                            await _presenter.LoadItemPricesAsync();
                            await _presenter.LoadPriceHistoriesAsync();
                        }
                    }
                },
                "tier harga"
            );
        }

        // Fungsi pengendali logika DgvItemPrices_CellDoubleClick
        private void DgvItemPrices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                BtnEditItemPrice_Click(sender, e);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteItemPrice_Click(object sender, EventArgs e)
        {
            await DeleteHelper.ConfirmAndDeleteSelectedGridRowAsync<ItemPriceModel>(
                this,
                dgvItemPrices,
                p => $"{p.PriceLevelNameDisplay} ({p.UnitNameDisplay} - Min Qty: {p.MinQty})",
                async p =>
                {
                    return await _presenter.DeleteItemPriceAsync(p.Id);
                },
                "tier harga"
            );
        }
    }
}
