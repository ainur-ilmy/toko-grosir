/* =========================================================================
 * MODULE   : FrmPurchaseReturnInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.Purchasing.Models;
using TokoGrosirDesktop.Modules.Purchasing.Presenters;

namespace TokoGrosirDesktop.Modules.Purchasing.Views
{
    public partial class FrmPurchaseReturnInput : BaseForm, IPurchaseReturnInputView
    {
        private readonly PurchaseReturnInputPresenter _presenter;
        private readonly PurchaseReturnModel _existingReturn;
        private readonly bool _isReadOnly;
        private bool _isDraft = false;
        private bool _isLoadingPoDetails = false;

        private List<PurchaseOrderModel> _orders;
        private List<ItemModel> _itemsMaster;
        private List<UnitModel> _unitsMaster;
        private readonly BindingList<PurchaseReturnItemRequest> _returnItems = new BindingList<PurchaseReturnItemRequest>();

        public FrmPurchaseReturnInput() : this(null, false)
        {
        }

        public FrmPurchaseReturnInput(PurchaseReturnModel existingReturn, bool isReadOnly = true)
        {
            InitializeComponent();
            _existingReturn = existingReturn;
            _isReadOnly = isReadOnly;
            _presenter = new PurchaseReturnInputPresenter(this);

            InitRefundTypes();
            SetupGridItems();
            this.Load += FrmPurchaseReturnInput_Load;
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel RefundTypes
        private void InitRefundTypes()
        {
            cmbRefundType.Items.Clear();
            cmbRefundType.Items.Add("AUTO - ⚡ Otomatis Deteksi Sistem (Potong Utang / Cash)");
            cmbRefundType.SelectedIndex = 0;
            cmbRefundType.Enabled = false;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmPurchaseReturnInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();

            if (_existingReturn != null)
            {
                ReturnStatus = _existingReturn.StatusDisplay;
                bool isLocked = _isReadOnly || _existingReturn.StatusDisplay == "POSTED" || _existingReturn.StatusDisplay == "CANCELLED";

                lblTitle.Text = isLocked ? $"📦 DETAIL RETUR PEMBELIAN - {_existingReturn.ReturnNoDisplay} ({_existingReturn.StatusDisplay})" : $"✏️ EDIT DRAFT RETUR PEMBELIAN - {_existingReturn.ReturnNoDisplay}";
                cmbPo.Enabled = !isLocked;
                cmbRefundType.Enabled = !isLocked;
                txtNotes.Text = _existingReturn.Notes ?? _existingReturn.Reason ?? "";
                txtNotes.ReadOnly = isLocked;

                if (_existingReturn.RefundType == "CASH_REFUND")
                {
                    cmbRefundType.SelectedIndex = 1;
                }
                else
                {
                    cmbRefundType.SelectedIndex = 0;
                }

                _returnItems.Clear();
                if (_existingReturn.Details != null && _existingReturn.Details.Count > 0)
                {
                    var uniqueDetails = _existingReturn.Details
                        .GroupBy(d => d.ItemUnitId > 0 ? d.ItemUnitId : d.Id)
                        .Select(g => g.First())
                        .ToList();

                    foreach (var d in uniqueDetails)
                    {
                        _returnItems.Add(new PurchaseReturnItemRequest
                        {
                            ItemUnitId = d.ItemUnitId,
                            ItemName = d.ItemName,
                            UnitName = d.UnitName,
                            PurchasedQty = d.Qty,
                            Qty = d.Qty,
                            PriceSnapshot = d.PriceSnapshot,
                            Reason = _existingReturn.Reason ?? "Barang Rusak / Kadaluarsa"
                        });
                    }
                }

                if (isLocked)
                {
                    dgvReturnItems.ReadOnly = true;
                    if (dgvReturnItems.Columns["ColDelItem"] != null)
                    {
                        dgvReturnItems.Columns["ColDelItem"].Visible = false;
                    }
                    btnSaveDraft.Visible = false;
                    btnSave.Visible = false;
                    btnCancel.Text = "❌ TUTUP";
                }

                RecalculateTotalRefund();
            }
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridItems
        private void SetupGridItems()
        {
            dgvReturnItems.AutoGenerateColumns = false;
            dgvReturnItems.DataSource = _returnItems;
            dgvReturnItems.Columns.Clear();

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ItemName",
                HeaderText = "Barang Diretur",
                Width = 180,
                ReadOnly = true
            });

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitName",
                HeaderText = "Satuan",
                Width = 90,
                ReadOnly = true
            });

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PurchasedQty",
                HeaderText = "Qty Dibeli",
                Width = 90,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Qty",
                HeaderText = "Qty Diretur ✏️",
                Width = 95,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PriceSnapshot",
                HeaderText = "Harga Beli (Rp)",
                Width = 120,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Subtotal",
                HeaderText = "Sub Total (Rp)",
                Width = 120,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Reason",
                HeaderText = "Alasan Retur Item ✏️",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = System.Drawing.Color.FromArgb(255, 255, 204),
                    SelectionBackColor = System.Drawing.Color.FromArgb(255, 243, 176),
                    SelectionForeColor = System.Drawing.Color.Black
                }
            });

            var btnDel = new DataGridViewButtonColumn
            {
                Name = "ColDelItem",
                HeaderText = "Aksi",
                Text = "🗑️ Hapus",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dgvReturnItems.Columns.Add(btnDel);

            dgvReturnItems.CellContentClick += DgvReturnItems_CellContentClick;
            dgvReturnItems.CurrentCellDirtyStateChanged += DgvReturnItems_CurrentCellDirtyStateChanged;
            dgvReturnItems.CellValueChanged += DgvReturnItems_CellValueChanged;
            cmbPo.SelectedIndexChanged += CmbPo_SelectedIndexChanged;
        }

        // Fungsi pengendali logika DgvReturnItems_CurrentCellDirtyStateChanged
        private void DgvReturnItems_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvReturnItems.IsCurrentCellDirty)
            {
                dgvReturnItems.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        // Fungsi pengendali logika DgvReturnItems_CellValueChanged
        private void DgvReturnItems_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                RecalculateTotalRefund();
            }
        }

        // Fungsi pengendali logika DgvReturnItems_CellContentClick
        private void DgvReturnItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvReturnItems.Columns[e.ColumnIndex].Name == "ColDelItem" && !_isReadOnly)
            {
                if (e.RowIndex < _returnItems.Count)
                {
                    _returnItems.RemoveAt(e.RowIndex);
                    RecalculateTotalRefund();
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ExistingReturnId => _existingReturn?.Id ?? 0;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedPurchaseOrderId
        {
            get
            {
                if (cmbPo.SelectedIndex >= 0 && _orders != null && _orders.Count > cmbPo.SelectedIndex)
                {
                    return _orders[cmbPo.SelectedIndex].Id;
                }
                return _existingReturn?.PurchaseId ?? 0;
            }
            set
            {
                if (_orders != null)
                {
                    int index = _orders.FindIndex(o => o.Id == value);
                    if (index >= 0) cmbPo.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RefundType
        {
            get
            {
                if (cmbRefundType.SelectedIndex == 1) return "CASH_REFUND";
                return "CUT_DEBT";
            }
            set
            {
                if (value == "CASH_REFUND") cmbRefundType.SelectedIndex = 1;
                else cmbRefundType.SelectedIndex = 0;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ReturnStatus
        {
            get => _isDraft ? "DRAFT" : "POSTED";
            set => _isDraft = (value == "DRAFT");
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
        public List<PurchaseReturnItemRequest> ReturnItems => new List<PurchaseReturnItemRequest>(_returnItems);

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool IsLoading
        {
            set
            {
                base.IsLoading = value;
                btnSaveDraft.Enabled = !value;
                btnSave.Enabled = !value;
                btnCancel.Enabled = !value;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPurchaseOrdersDataSource(List<PurchaseOrderModel> orders)
        {
            _orders = orders ?? new List<PurchaseOrderModel>();
            cmbPo.SelectedIndexChanged -= CmbPo_SelectedIndexChanged;
            cmbPo.Items.Clear();
            foreach (var o in _orders)
            {
                cmbPo.Items.Add($"{o.PoNoDisplay} - {o.SupplierNameDisplay} ({o.OrderDate})");
            }
            if (_existingReturn != null)
            {
                cmbPo.Items.Insert(0, $"{_existingReturn.PoNoDisplay} - {_existingReturn.SupplierNameDisplay}");
                cmbPo.SelectedIndex = 0;
            }
            else if (cmbPo.Items.Count > 0)
            {
                cmbPo.SelectedIndex = 0;
            }
            cmbPo.SelectedIndexChanged += CmbPo_SelectedIndexChanged;

            if (_existingReturn == null && cmbPo.Items.Count > 0)
            {
                CmbPo_SelectedIndexChanged(cmbPo, EventArgs.Empty);
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemsMaster(List<ItemModel> items)
        {
            _itemsMaster = items ?? new List<ItemModel>();
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetUnitsMaster(List<UnitModel> units)
        {
            _unitsMaster = units ?? new List<UnitModel>();
        }

        // Fungsi pengendali logika CmbPo_SelectedIndexChanged
        private async void CmbPo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_existingReturn != null || _isLoadingPoDetails) return;

            try
            {
                _isLoadingPoDetails = true;
                _returnItems.Clear();

                if (cmbPo.SelectedIndex >= 0 && _orders != null && cmbPo.SelectedIndex < _orders.Count)
                {
                    var selectedPo = _orders[cmbPo.SelectedIndex];
                    var po = await _presenter.GetPurchaseOrderDetailsAsync(selectedPo.Id);

                    if (po != null && po.Details != null && po.Details.Count > 0)
                    {
                        _returnItems.Clear();

                        var uniqueDetails = po.Details
                            .GroupBy(d => d.ItemUnitId > 0 ? d.ItemUnitId : (d.ItemId > 0 ? d.ItemId : d.Id))
                            .Select(g => g.First())
                            .ToList();

                        foreach (var d in uniqueDetails)
                        {
                            _returnItems.Add(new PurchaseReturnItemRequest
                            {
                                ItemUnitId = d.ItemUnitId,
                                ItemId = d.ItemId,
                                UnitId = d.UnitId,
                                ItemName = !string.IsNullOrEmpty(d.ItemName) ? d.ItemName : d.JsonItemName,
                                UnitName = !string.IsNullOrEmpty(d.UnitName) ? d.UnitName : d.JsonUnitName,
                                PurchasedQty = d.Qty,
                                Qty = d.Qty,
                                PriceSnapshot = d.PriceSnapshot,
                                Reason = "Barang Rusak / Kadaluarsa"
                            });
                        }
                    }
                }
            }
            finally
            {
                _isLoadingPoDetails = false;
                RecalculateTotalRefund();
            }
        }

        // Fungsi pengendali logika RecalculateTotalRefund
        private void RecalculateTotalRefund()
        {
            decimal total = 0;
            foreach (var item in _returnItems)
            {
                total += item.Subtotal;
            }
            lblTotalRefund.Text = $"Total Retur Pembelian: Rp {total:N0}";
        }

        // Fungsi pengendali logika CloseView
        public void CloseView(bool isSuccess)
        {
            this.DialogResult = isSuccess ? DialogResult.OK : DialogResult.Cancel;
            this.Close();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSaveDraft_Click(object sender, EventArgs e)
        {
            _isDraft = true;
            dgvReturnItems.EndEdit();
            await _presenter.SaveReturnAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            _isDraft = false;
            dgvReturnItems.EndEdit();
            await _presenter.SaveReturnAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }
    }
}
