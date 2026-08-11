/* =========================================================================
 * MODULE   : FrmPurchaseOrderInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.CustomerSupplier.Models;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.Purchasing.Models;
using TokoGrosirDesktop.Modules.Purchasing.Presenters;
using TokoGrosirDesktop.Modules.Warehouse.Models;

namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    public partial class FrmPurchaseOrderInput : BaseForm, IPurchaseOrderInputView
    {
        private readonly PurchaseOrderInputPresenter _presenter;
        private readonly int? _purchaseOrderId;
        private readonly PurchaseOrderModel _poToEdit;
        private readonly bool _isReadOnly;

        private List<SupplierModel> _suppliers;
        private List<WarehouseModel> _warehouses;
        private List<ItemModel> _itemsMaster;
        private List<UnitModel> _unitsMaster;
        private readonly BindingList<PurchaseOrderItemRequest> _orderItems = new BindingList<PurchaseOrderItemRequest>();

        public FrmPurchaseOrderInput()
        {
            InitializeComponent();
            _presenter = new PurchaseOrderInputPresenter(this);

            this.Load += FrmPurchaseOrderInput_Load;
            SetupGridOrderItems();
        }

        public FrmPurchaseOrderInput(int? purchaseOrderId = null, PurchaseOrderModel poToEdit = null, bool isReadOnly = false) : this()
        {
            _purchaseOrderId = purchaseOrderId;
            _poToEdit = poToEdit;
            _isReadOnly = isReadOnly;
        }

        public FrmPurchaseOrderInput(PurchaseOrderModel poToEdit, bool isReadOnly = false) : this(poToEdit?.Id, poToEdit, isReadOnly)
        {
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? PurchaseOrderId => _purchaseOrderId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PurchaseOrderModel PoToEdit => _poToEdit;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsReadOnly => _isReadOnly;

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmPurchaseOrderInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridOrderItems
        private void SetupGridOrderItems()
        {
            dgvOrderItems.AutoGenerateColumns = false;
            dgvOrderItems.Columns.Clear();
            dgvOrderItems.DataSource = _orderItems;
            dgvOrderItems.CurrentCellDirtyStateChanged += DgvOrderItems_CurrentCellDirtyStateChanged;
            dgvOrderItems.CellValueChanged += DgvOrderItems_CellValueChanged;
            dgvOrderItems.CellEndEdit += DgvOrderItems_CellEndEdit;
            dgvOrderItems.CellPainting += DgvOrderItems_CellPainting;
            dgvOrderItems.CellContentClick += DgvOrderItems_CellContentClick;

            var colItem = new DataGridViewComboBoxColumn
            {
                Name = "ItemId",
                DataPropertyName = "ItemId",
                HeaderText = "Pilih Barang ✏️",
                Width = 220,
                ValueMember = "Id",
                DisplayMember = "Name",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            };
            dgvOrderItems.Columns.Add(colItem);

            var colUnit = new DataGridViewComboBoxColumn
            {
                Name = "UnitId",
                DataPropertyName = "UnitId",
                HeaderText = "Satuan ✏️",
                Width = 120,
                ValueMember = "Id",
                DisplayMember = "Name",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            };
            dgvOrderItems.Columns.Add(colUnit);

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Qty",
                HeaderText = "Jumlah ✏️",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CostPrice",
                HeaderText = "Harga Beli (Rp) ✏️",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Subtotal",
                HeaderText = "Subtotal (Rp)",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            var btnDel = new DataGridViewButtonColumn
            {
                Name = "ColDelItem",
                HeaderText = "Hapus",
                Text = "❌",
                UseColumnTextForButtonValue = true,
                Width = 70
            };
            dgvOrderItems.Columns.Add(btnDel);
        }

        // Fungsi pengendali logika DgvOrderItems_CellContentClick
        private void DgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dgvOrderItems.Columns[e.ColumnIndex].Name == "ColDelItem")
                {
                    if (e.RowIndex < _orderItems.Count)
                    {
                        _orderItems.RemoveAt(e.RowIndex);
                        RecalculateTotalAmount();
                    }
                }
            }
        }

        // Fungsi pengendali logika DgvOrderItems_CurrentCellDirtyStateChanged
        private void DgvOrderItems_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvOrderItems.IsCurrentCellDirty)
            {
                dgvOrderItems.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // Fungsi pengendali logika DgvOrderItems_CellValueChanged
        private void DgvOrderItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < _orderItems.Count)
            {
                if (dgvOrderItems.Columns[e.ColumnIndex].Name == "ItemId")
                {
                    var rowItem = _orderItems[e.RowIndex];
                    if (_itemsMaster != null)
                    {
                        var selectedItem = _itemsMaster.Find(i => i.Id == rowItem.ItemId);
                        if (selectedItem != null)
                        {
                            if (selectedItem.BaseUnitId.GetValueOrDefault() > 0)
                            {
                                rowItem.UnitId = selectedItem.BaseUnitId.GetValueOrDefault();
                            }
                            else if (_unitsMaster != null && _unitsMaster.Count > 0)
                            {
                                rowItem.UnitId = _unitsMaster[0].Id;
                            }
                        }
                    }
                }
                RecalculateTotalAmount();
            }
        }

        // Fungsi pengendali logika DgvOrderItems_CellEndEdit
        private void DgvOrderItems_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            RecalculateTotalAmount();
        }

        // Fungsi pengendali logika RecalculateTotalAmount
        public void RecalculateTotalAmount()
        {
            decimal total = 0;
            if (_orderItems != null)
            {
                foreach (var item in _orderItems)
                {
                    total += item.Subtotal;
                }
            }
            if (lblTotalAmount != null)
            {
                lblTotalAmount.Text = $"Total Belanja: Rp {total:N0}";
            }
            if (dgvOrderItems != null)
            {
                dgvOrderItems.Refresh();
            }
        }

        // Fungsi pengendali logika DgvOrderItems_CellPainting
        private void DgvOrderItems_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvOrderItems.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);
                var btnColor = System.Drawing.Color.FromArgb(220, 53, 69);
                using (var brush = new System.Drawing.SolidBrush(btnColor))
                {
                    var rect = e.CellBounds;
                    rect.Inflate(-2, -2);
                    e.Graphics.FillRectangle(brush, rect);
                    TextRenderer.DrawText(e.Graphics, Convert.ToString(e.FormattedValue), dgvOrderItems.Font, rect, System.Drawing.Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                e.Handled = true;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedSupplierId
        {
            get
            {
                if (cmbSupplier.SelectedIndex >= 0 && _suppliers != null && _suppliers.Count > cmbSupplier.SelectedIndex)
                {
                    return _suppliers[cmbSupplier.SelectedIndex].Id;
                }
                return 0;
            }
            set
            {
                if (_suppliers != null)
                {
                    int index = _suppliers.FindIndex(s => s.Id == value);
                    if (index >= 0) cmbSupplier.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedWarehouseId
        {
            get
            {
                if (cmbWarehouse.SelectedIndex >= 0 && _warehouses != null && _warehouses.Count > cmbWarehouse.SelectedIndex)
                {
                    return _warehouses[cmbWarehouse.SelectedIndex].Id;
                }
                return 0;
            }
            set
            {
                if (_warehouses != null)
                {
                    int index = _warehouses.FindIndex(w => w.Id == value);
                    if (index >= 0) cmbWarehouse.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Notes
        {
            get => txtNotes.Text;
            set => txtNotes.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<PurchaseOrderItemRequest> Items => new List<PurchaseOrderItemRequest>(_orderItems);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool IsLoading
        {
            set
            {
                base.IsLoading = value;
                btnSave.Enabled = !value;
                btnCancel.Enabled = !value;
                btnSave.Text = value ? "SAVING..." : "SIMPAN PO";
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetSuppliersDataSource(List<SupplierModel> suppliers)
        {
            _suppliers = suppliers ?? new List<SupplierModel>();
            cmbSupplier.Items.Clear();
            foreach (var s in _suppliers)
            {
                cmbSupplier.Items.Add($"{s.Code} - {s.Name}");
            }
            if (cmbSupplier.Items.Count > 0) cmbSupplier.SelectedIndex = 0;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetWarehousesDataSource(List<WarehouseModel> warehouses)
        {
            _warehouses = warehouses ?? new List<WarehouseModel>();
            cmbWarehouse.Items.Clear();
            foreach (var w in _warehouses)
            {
                cmbWarehouse.Items.Add($"{w.Code} - {w.Name}");
            }
            if (cmbWarehouse.Items.Count > 0) cmbWarehouse.SelectedIndex = 0;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemsMaster(List<ItemModel> items)
        {
            _itemsMaster = items ?? new List<ItemModel>();
            if (dgvOrderItems.Columns["ItemId"] is DataGridViewComboBoxColumn col)
            {
                col.DataSource = _itemsMaster;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetUnitsMaster(List<UnitModel> units)
        {
            _unitsMaster = units ?? new List<UnitModel>();
            if (dgvOrderItems.Columns["UnitId"] is DataGridViewComboBoxColumn col)
            {
                col.DataSource = _unitsMaster;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetOrderItems(List<PurchaseOrderItemRequest> items)
        {
            _orderItems.Clear();
            if (items != null)
            {
                foreach (var item in items)
                {
                    _orderItems.Add(item);
                }
            }
            RecalculateTotalAmount();
        }

        // Fungsi pengendali logika CloseView
        public void CloseView(bool isSuccess)
        {
            this.DialogResult = isSuccess ? DialogResult.OK : DialogResult.Cancel;
            this.Close();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            if (_itemsMaster != null && _itemsMaster.Count > 0 && _unitsMaster != null && _unitsMaster.Count > 0)
            {
                _orderItems.Add(new PurchaseOrderItemRequest
                {
                    ItemId = _itemsMaster[0].Id,
                    UnitId = _itemsMaster[0].BaseUnitId.GetValueOrDefault() > 0 ? _itemsMaster[0].BaseUnitId.GetValueOrDefault() : _unitsMaster[0].Id,
                    Qty = 10,
                    CostPrice = 10000
                });
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            dgvOrderItems.EndEdit();
            RecalculateTotalAmount();
            await _presenter.SavePurchaseOrderAsync();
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
                BtnCancel_Click(this, EventArgs.Empty);
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }
}
