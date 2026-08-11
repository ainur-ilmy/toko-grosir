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
using TokoGrosirDesktop.Modules.MasterBarang.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.Pos.Models;
using TokoGrosirDesktop.Modules.SalesCredit.Models;
using TokoGrosirDesktop.Modules.SalesCredit.Presenters;

namespace TokoGrosirDesktop.Modules.SalesCredit.Views
{
    public partial class FrmSalesReturnInput : BaseForm, ISalesReturnInputView
    {
        private readonly SalesReturnInputPresenter _presenter;
        private List<PosTransactionModel> _transactions;
        private List<ItemModel> _itemsMaster;
        private List<UnitModel> _unitsMaster;
        private readonly BindingList<SalesReturnItemRequest> _returnItems = new BindingList<SalesReturnItemRequest>();

        public FrmSalesReturnInput()
        {
            InitializeComponent();
            _presenter = new SalesReturnInputPresenter(this);

            cmbType.SelectedIndex = 0;
            this.Load += FrmSalesReturnInput_Load;
            SetupGridItems();
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmSalesReturnInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        // Mengatur struktur kolom, lebar, penformatan sel, dan konfigurasi awal tabel GridItems
        private void SetupGridItems()
        {
            dgvReturnItems.AutoGenerateColumns = false;
            dgvReturnItems.DataSource = _returnItems;
            dgvReturnItems.Columns.Clear();

            var colItem = new DataGridViewComboBoxColumn
            {
                Name = "ItemId",
                DataPropertyName = "ItemId",
                HeaderText = "Barang Diretur",
                Width = 200,
                ValueMember = "Id",
                DisplayMember = "Name"
            };
            dgvReturnItems.Columns.Add(colItem);

            var colUnit = new DataGridViewComboBoxColumn
            {
                Name = "UnitId",
                DataPropertyName = "UnitId",
                HeaderText = "Satuan",
                Width = 100,
                ValueMember = "Id",
                DisplayMember = "Name"
            };
            dgvReturnItems.Columns.Add(colUnit);

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Qty",
                HeaderText = "Qty Retur",
                Width = 100
            });

            dgvReturnItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Reason",
                HeaderText = "Alasan Retur (Cacat/Kedaluwarsa/Batal)",
                Width = 260
            });
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedTransactionId
        {
            get
            {
                if (cmbTx.SelectedIndex >= 0 && _transactions != null && _transactions.Count > cmbTx.SelectedIndex)
                {
                    return _transactions[cmbTx.SelectedIndex].Id;
                }
                return 0;
            }
            set
            {
                if (_transactions != null)
                {
                    int index = _transactions.FindIndex(t => t.Id == value);
                    if (index >= 0) cmbTx.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RefundType
        {
            get => cmbType.SelectedIndex == 1 ? "CREDIT_NOTE" : "CASH";
            set => cmbType.SelectedIndex = value == "CREDIT_NOTE" ? 1 : 0;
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
                btnSave.Enabled = !value;
                btnCancel.Enabled = !value;
                btnSave.Text = value ? "SAVING..." : "POSTING RETUR";
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetTransactionsDataSource(List<PosTransactionModel> transactions)
        {
            _transactions = transactions ?? new List<PosTransactionModel>();
            cmbTx.Items.Clear();
            foreach (var t in _transactions)
            {
                cmbTx.Items.Add($"{t.InvoiceNo} - {t.CustomerName} ({t.TransactionDate})");
            }
            if (cmbTx.Items.Count > 0) cmbTx.SelectedIndex = 0;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetItemsMaster(List<ItemModel> items)
        {
            _itemsMaster = items ?? new List<ItemModel>();
            if (dgvReturnItems.Columns["ItemId"] is DataGridViewComboBoxColumn col)
            {
                col.DataSource = _itemsMaster;
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetUnitsMaster(List<UnitModel> units)
        {
            _unitsMaster = units ?? new List<UnitModel>();
            if (dgvReturnItems.Columns["UnitId"] is DataGridViewComboBoxColumn col)
            {
                col.DataSource = _unitsMaster;
            }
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
                _returnItems.Add(new SalesReturnItemRequest
                {
                    ItemId = _itemsMaster[0].Id,
                    UnitId = _unitsMaster[0].Id,
                    Qty = 1,
                    Reason = "Barang Rusak / Kemasan Cacat"
                });
            }
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            await _presenter.SaveReturnAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            CloseView(false);
        }
    }
}
