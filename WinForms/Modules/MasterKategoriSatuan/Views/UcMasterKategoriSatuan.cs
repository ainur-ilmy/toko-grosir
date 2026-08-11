/* =========================================================================
 * MODULE   : UcMasterKategoriSatuan
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Common.Helpers;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Presenters;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views
{
    public partial class UcMasterKategoriSatuan : UserControl, IMasterKategoriSatuanView
    {
        private readonly MasterKategoriSatuanPresenter _presenter;
        private GridTableHelper<CategoryModel> _catGridHelper;
        private GridTableHelper<UnitModel> _unitGridHelper;

        public UcMasterKategoriSatuan()
        {
            InitializeComponent();
            _presenter = new MasterKategoriSatuanPresenter(this);

            this.Load += UcMasterKategoriSatuan_Load;

            SetupGridCategories();
            SetupGridUnits();

            _catGridHelper = new GridTableHelper<CategoryModel>(dgvCategories);
            _unitGridHelper = new GridTableHelper<UnitModel>(dgvUnits);
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void UcMasterKategoriSatuan_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridCategories
        private void SetupGridCategories()
        {
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.Columns.Clear();

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 60,
                Visible = false
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Code",
                HeaderText = "Kode Kategori",
                Width = 150
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Kategori",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ParentName",
                HeaderText = "Induk Kategori",
                Width = 200
            });

            dgvCategories.CellDoubleClick += DgvCategories_CellDoubleClick;
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridUnits
        private void SetupGridUnits()
        {
            dgvUnits.AutoGenerateColumns = false;
            dgvUnits.Columns.Clear();

            dgvUnits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Id",
                HeaderText = "ID",
                Width = 60,
                Visible = false
            });

            dgvUnits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Nama Satuan",
                Width = 250
            });

            dgvUnits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Description",
                HeaderText = "Keterangan",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            dgvUnits.CellDoubleClick += DgvUnits_CellDoubleClick;
        }

        // Fungsi pengendali logika DgvGrid_CellPainting
        private void DgvGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            var dgv = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgv.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
                var btnColor = System.Drawing.Color.FromArgb(220, 53, 69);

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
        public bool IsLoading
        {
            get => !btnCreateCategory.Enabled;
            set
            {
                btnCreateCategory.Enabled = !value;
                btnEditCategory.Enabled = !value;
                btnDeleteCategory.Enabled = !value;
                btnCreateUnit.Enabled = !value;
                btnEditUnit.Enabled = !value;
                btnDeleteUnit.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetCategoriesDataSource(List<CategoryModel> categories)
        {
            if (_catGridHelper != null)
            {
                _catGridHelper.SetData(categories);
            }
            else
            {
                dgvCategories.DataSource = null;
                dgvCategories.DataSource = categories;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetUnitsDataSource(List<UnitModel> units)
        {
            if (_unitGridHelper != null)
            {
                _unitGridHelper.SetData(units);
            }
            else
            {
                dgvUnits.DataSource = null;
                dgvUnits.DataSource = units;
            }
        }

        // Menampilkan dialog pesan pemberitahuan atau pesan kesalahan ke pengguna
        public void ShowMessage(string message, string title, bool isError)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK,
                isError ? MessageBoxIcon.Error : MessageBoxIcon.Information);
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateCategory_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmCategoryInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadCategoriesAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnEditCategory_Click(object sender, EventArgs e)
        {
            await EditHelper.EditSelectedGridRowAsync<CategoryModel>(
                this, dgvCategories, async cat => await EditCategoryAsync(cat), "kategori");
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteCategory_Click(object sender, EventArgs e)
        {
            await DeleteHelper.ConfirmAndDeleteSelectedGridRowAsync<CategoryModel>(
                this, dgvCategories, cat => cat.Name, async cat => await _presenter.DeleteCategoryAsync(cat.Id), "kategori");
        }

        // Fungsi pengendali logika DgvCategories_CellDoubleClick
        private async void DgvCategories_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCategories.Rows[e.RowIndex].DataBoundItem is CategoryModel cat)
            {
                await EditCategoryAsync(cat);
            }
        }

        private async System.Threading.Tasks.Task EditCategoryAsync(CategoryModel cat)
        {
            using (var frm = new FrmCategoryInput(cat.Id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadCategoriesAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnCreateUnit_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmUnitInput())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadUnitsAsync();
                }
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnEditUnit_Click(object sender, EventArgs e)
        {
            await EditHelper.EditSelectedGridRowAsync<UnitModel>(
                this, dgvUnits, async unit => await EditUnitAsync(unit), "satuan kemasan");
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDeleteUnit_Click(object sender, EventArgs e)
        {
            await DeleteHelper.ConfirmAndDeleteSelectedGridRowAsync<UnitModel>(
                this, dgvUnits, unit => unit.Name, async unit => await _presenter.DeleteUnitAsync(unit.Id), "satuan kemasan");
        }

        // Fungsi pengendali logika DgvUnits_CellDoubleClick
        private async void DgvUnits_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUnits.Rows[e.RowIndex].DataBoundItem is UnitModel unit)
            {
                await EditUnitAsync(unit);
            }
        }

        private async System.Threading.Tasks.Task EditUnitAsync(UnitModel unit)
        {
            using (var frm = new FrmUnitInput(unit.Id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    await _presenter.LoadUnitsAsync();
                }
            }
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F2 || keyData == (Keys.Control | Keys.N))
            {
                if (tabMain.SelectedTab == tabUnits)
                    BtnCreateUnit_Click(this, EventArgs.Empty);
                else
                    BtnCreateCategory_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F4)
            {
                if (tabMain.SelectedTab == tabUnits)
                    BtnEditUnit_Click(this, EventArgs.Empty);
                else
                    BtnEditCategory_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.F8 || keyData == Keys.Delete)
            {
                if (tabMain.SelectedTab == tabUnits)
                    BtnDeleteUnit_Click(this, EventArgs.Empty);
                else
                    BtnDeleteCategory_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
