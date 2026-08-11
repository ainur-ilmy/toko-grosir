/* =========================================================================
 * MODULE   : FrmItemInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using TokoGrosirDesktop.Common.Helpers;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Presenters;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;

namespace TokoGrosirDesktop.Modules.MasterBarang.Views
{
    public partial class FrmItemInput : BaseForm, IItemInputView
    {
        private readonly ItemInputPresenter _presenter;
        private readonly int? _itemId;
        private List<CategoryModel> _categories;
        private List<UnitModel> _unitsList;
        private readonly BindingList<ItemUnitModel> _itemUnits = new BindingList<ItemUnitModel>();

        public FrmItemInput(int? itemId = null)
        {
            InitializeComponent();
            _itemId = itemId;
            _presenter = new ItemInputPresenter(this);

            this.Load += FrmItemInput_Load;
            SetupGridItemUnits();
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmItemInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridItemUnits
        private void SetupGridItemUnits()
        {
            dgvItemUnits.AutoGenerateColumns = false;
            dgvItemUnits.Columns.Clear();
            dgvItemUnits.DataSource = _itemUnits;
            dgvItemUnits.CurrentCellDirtyStateChanged += DgvItemUnits_CurrentCellDirtyStateChanged;
            dgvItemUnits.CellPainting += DgvItemUnits_CellPainting;
            dgvItemUnits.DataError += DgvItemUnits_DataError;

            var colUnit = new DataGridViewComboBoxColumn
            {
                Name = "UnitId",
                DataPropertyName = "UnitId",
                HeaderText = "Nama Satuan ✏️",
                Width = 160,
                ValueMember = "Id",
                DisplayMember = "Name",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            };
            dgvItemUnits.Columns.Add(colUnit);

            dgvItemUnits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Barcode",
                HeaderText = "Barcode Kemasan ✏️",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            dgvItemUnits.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ConversionFactor",
                HeaderText = "Faktor Konversi (Base) ✏️",
                Width = 150,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            var btnDel = new DataGridViewButtonColumn
            {
                Name = "ColDelUnit",
                HeaderText = "Aksi",
                Text = "❌",
                UseColumnTextForButtonValue = true,
                Width = 70
            };
            dgvItemUnits.Columns.Add(btnDel);
        }

        // Fungsi pengendali logika DgvItemUnits_CurrentCellDirtyStateChanged
        private void DgvItemUnits_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvItemUnits.IsCurrentCellDirty)
            {
                dgvItemUnits.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // Fungsi pengendali logika DgvItemUnits_CellPainting
        private void DgvItemUnits_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvItemUnits.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
                var btnColor = System.Drawing.Color.FromArgb(220, 53, 69); // Crimson Red for Delete
                using (var brush = new System.Drawing.SolidBrush(btnColor))
                {
                    var rect = e.CellBounds;
                    rect.Inflate(-2, -2);
                    e.Graphics.FillRectangle(brush, rect);
                    TextRenderer.DrawText(e.Graphics, "❌", dgvItemUnits.Font, rect, System.Drawing.Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                e.Handled = true;
            }
        }

        // Fungsi pengendali logika DgvItemUnits_DataError
        private void DgvItemUnits_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = false;
            e.ThrowException = false;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? ItemId => _itemId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ItemCode
        {
            get => txtCode.Text;
            set => txtCode.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ItemName
        {
            get => txtName.Text;
            set => txtName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedCategoryId
        {
            get
            {
                if (cmbCategory.SelectedIndex >= 0 && _categories != null && _categories.Count > cmbCategory.SelectedIndex)
                {
                    return _categories[cmbCategory.SelectedIndex].Id;
                }
                return 0;
            }
            set
            {
                if (_categories != null)
                {
                    int index = _categories.FindIndex(c => c.Id == value);
                    if (index >= 0) cmbCategory.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedBaseUnitId
        {
            get
            {
                if (cmbBaseUnit.SelectedIndex >= 0 && _unitsList != null && _unitsList.Count > cmbBaseUnit.SelectedIndex)
                {
                    return _unitsList[cmbBaseUnit.SelectedIndex].Id;
                }
                return 0;
            }
            set
            {
                if (_unitsList != null)
                {
                    int index = _unitsList.FindIndex(u => u.Id == value);
                    if (index >= 0) cmbBaseUnit.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal MinStock
        {
            get => numMinStock.Value;
            set => numMinStock.Value = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal MaxStock
        {
            get => numMaxStock.Value;
            set => numMaxStock.Value = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<ItemUnitModel> Units
        {
            get
            {
                dgvItemUnits.EndEdit();
                return new List<ItemUnitModel>(_itemUnits);
            }
            set
            {
                _itemUnits.Clear();
                if (value != null)
                {
                    foreach (var item in value)
                    {
                        _itemUnits.Add(item);
                    }
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsEditMode
        {
            set
            {
                lblTitle.Text = value ? "Edit Katalog Barang" : "Tambah Barang Baru";
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool IsLoading
        {
            set
            {
                base.IsLoading = value;
                btnSave.Enabled = !value;
                btnSave.Text = value ? "SAVING..." : "[Ctrl+S] 💾 SIMPAN";
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetCategoriesDataSource(List<CategoryModel> categories)
        {
            _categories = categories ?? new List<CategoryModel>();
            cmbCategory.Items.Clear();
            foreach (var c in _categories)
            {
                cmbCategory.Items.Add($"{c.Code} - {c.Name}");
            }
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetBaseUnitsDataSource(List<UnitModel> units)
        {
            _unitsList = units ?? new List<UnitModel>();
            cmbBaseUnit.Items.Clear();
            foreach (var u in _unitsList)
            {
                string label = !string.IsNullOrEmpty(u.Symbol) ? $"{u.Name} ({u.Symbol})" : u.Name;
                cmbBaseUnit.Items.Add(label);
            }
            if (cmbBaseUnit.Items.Count > 0) cmbBaseUnit.SelectedIndex = 0;

            if (dgvItemUnits.Columns["UnitId"] is DataGridViewComboBoxColumn col)
            {
                col.DataSource = _unitsList;
            }
        }

        // Fungsi pengendali logika CloseView
        public void CloseView(bool isSuccess)
        {
            this.DialogResult = isSuccess ? DialogResult.OK : DialogResult.Cancel;
            this.Close();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnAddUnitRow_Click(object sender, EventArgs e)
        {
            if (_unitsList == null || _unitsList.Count == 0)
            {
                ShowMessage("Satuan kemasan belum dikonfigurasi.", "Peringatan", false);
                return;
            }

            var defaultUnit = _unitsList[0];
            _itemUnits.Add(new ItemUnitModel
            {
                UnitId = defaultUnit.Id,
                UnitName = defaultUnit.Name,
                UnitSymbol = defaultUnit.Symbol,
                Barcode = "",
                ConversionValue = 1,
                ConversionFactor = 1,
                IsBaseUnit = false
            });
        }

        // Fungsi pengendali logika DgvItemUnits_CellContentClick
        private void DgvItemUnits_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvItemUnits.Columns[e.ColumnIndex].Name == "ColDelUnit")
            {
                _itemUnits.RemoveAt(e.RowIndex);
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            await _presenter.SaveItemAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_itemId.HasValue)
            {
                await DeleteHelper.ConfirmAndDeleteAsync(this, txtName.Text, async () =>
                {
                    await _presenter.DeleteItemAsync();
                }, "barang");
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }

        // Menangani navigasi tombol pintas keyboard (Alt+1..0, F1-F12, Ctrl+B) di seluruh aplikasi
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S) || keyData == Keys.F10)
            {
                BtnSave_Click(this, EventArgs.Empty);
                return true;
            }
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
