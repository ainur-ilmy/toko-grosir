/* =========================================================================
 * MODULE   : FrmSalesReturnInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.Sales.Models;
using TokoGrosirDesktop.Modules.Sales.Presenters;

namespace TokoGrosirDesktop.Modules.Sales.Views
{
    public partial class FrmSalesReturnInput : BaseForm, ISalesReturnInputView
    {
        private readonly SalesReturnInputPresenter _presenter;
        private readonly SalesReturnModel _existingReturn;
        private readonly bool _isReadOnly;
        private bool _isDraft = false;

        private List<SaleSimpleModel> _sales;
        private readonly BindingList<SalesReturnItemRequest> _returnItems = new BindingList<SalesReturnItemRequest>();

        public FrmSalesReturnInput() : this(null, false)
        {
        }

        public FrmSalesReturnInput(SalesReturnModel existingReturn, bool isReadOnly = true)
        {
            InitializeComponent();
            _existingReturn = existingReturn;
            _isReadOnly = isReadOnly;
            _presenter = new SalesReturnInputPresenter(this);

            InitRefundTypes();
            SetupGridItems();
            this.Load += FrmSalesReturnInput_Load;
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel RefundTypes
        private void InitRefundTypes()
        {
            cmbRefundType.Items.Clear();
            cmbRefundType.Items.Add("AUTO - ⚡ Otomatis Deteksi Sistem (Potong Piutang / Cash)");
            cmbRefundType.SelectedIndex = 0;
            cmbRefundType.Enabled = false;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmSalesReturnInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();

            if (_existingReturn != null)
            {
                ReturnStatus = _existingReturn.StatusDisplay;
                bool isLocked = _isReadOnly || _existingReturn.StatusDisplay == "POSTED" || _existingReturn.StatusDisplay == "CANCELLED";

                lblTitle.Text = isLocked ? $"📦 DETAIL RETUR PENJUALAN - {_existingReturn.ReturnNoDisplay} ({_existingReturn.StatusDisplay})" : $"✏️ EDIT DRAFT RETUR PENJUALAN - {_existingReturn.ReturnNoDisplay}";
                cmbSale.Enabled = !isLocked;
                cmbRefundType.Enabled = !isLocked;
                txtNotes.Text = _existingReturn.Reason ?? "";
                txtNotes.ReadOnly = isLocked;

                if (_existingReturn.RefundType == "CASH")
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
                    foreach (var d in _existingReturn.Details)
                    {
                        _returnItems.Add(new SalesReturnItemRequest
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
                Width = 200,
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
                Width = 100,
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
                HeaderText = "Harga Jual (Rp)",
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
        public int SelectedSaleId
        {
            get
            {
                if (cmbSale.SelectedIndex >= 0 && _sales != null && _sales.Count > cmbSale.SelectedIndex)
                {
                    return _sales[cmbSale.SelectedIndex].Id;
                }
                return _existingReturn?.SalesId ?? 0;
            }
            set
            {
                if (_sales != null)
                {
                    int index = _sales.FindIndex(s => s.Id == value);
                    if (index >= 0) cmbSale.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RefundType
        {
            get
            {
                if (cmbRefundType.SelectedIndex == 1) return "CASH";
                return "CREDIT_NOTE";
            }
            set
            {
                if (value == "CASH") cmbRefundType.SelectedIndex = 1;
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
        public List<SalesReturnItemRequest> ReturnItems => new List<SalesReturnItemRequest>(_returnItems);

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
        public void SetSalesDataSource(List<SaleSimpleModel> sales)
        {
            _sales = sales ?? new List<SaleSimpleModel>();
            cmbSale.Items.Clear();
            foreach (var s in _sales)
            {
                string invNo = s.InvoiceNumber ?? s.SaleNumber ?? $"#{s.Id}";
                cmbSale.Items.Add($"{invNo} ({s.TransactionDate}) - Rp {s.GrandTotal:N0}");
            }
            if (_existingReturn != null)
            {
                cmbSale.Items.Insert(0, $"{_existingReturn.SaleNoDisplay}");
                cmbSale.SelectedIndex = 0;
            }
            else if (cmbSale.Items.Count > 0)
            {
                cmbSale.SelectedIndex = 0;
            }
        }

        // Fungsi pengendali logika CmbSale_SelectedIndexChanged
        private void CmbSale_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_existingReturn != null) return;

            _returnItems.Clear();
            if (cmbSale.SelectedIndex >= 0 && _sales != null && cmbSale.SelectedIndex < _sales.Count)
            {
                var sale = _sales[cmbSale.SelectedIndex];
                if (sale.Details != null && sale.Details.Count > 0)
                {
                    foreach (var d in sale.Details)
                    {
                        _returnItems.Add(new SalesReturnItemRequest
                        {
                            ItemUnitId = d.ItemUnitId,
                            ItemName = d.ItemName,
                            UnitName = d.UnitName,
                            PurchasedQty = d.Qty,
                            Qty = d.Qty,
                            PriceSnapshot = d.PriceSnapshot,
                            Reason = "Barang Rusak / Cacat"
                        });
                    }
                }
            }
            RecalculateTotalRefund();
        }

        // Fungsi pengendali logika RecalculateTotalRefund
        private void RecalculateTotalRefund()
        {
            decimal total = 0;
            foreach (var item in _returnItems)
            {
                total += item.Subtotal;
            }
            lblTotalRefund.Text = $"Total Retur Penjualan: Rp {total:N0}";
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
