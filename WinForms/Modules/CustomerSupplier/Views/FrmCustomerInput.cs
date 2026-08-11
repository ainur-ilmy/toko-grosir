/* =========================================================================
 * MODULE   : FrmCustomerInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.CustomerSupplier.Presenters;
using TokoGrosirDesktop.Modules.WholesalePricing.Models;

namespace TokoGrosirDesktop.Modules.CustomerSupplier.Views
{
    public partial class FrmCustomerInput : BaseForm, ICustomerInputView
    {
        private readonly CustomerInputPresenter _presenter;
        private readonly int? _customerId;
        private List<PriceLevelModel> _priceLevels;

        public FrmCustomerInput(int? customerId = null)
        {
            InitializeComponent();
            _customerId = customerId;
            _presenter = new CustomerInputPresenter(this);

            this.Load += FrmCustomerInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmCustomerInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? CustomerId => _customerId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CustomerCode
        {
            get => txtCode.Text;
            set => txtCode.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CustomerName
        {
            get => txtName.Text;
            set => txtName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Phone
        {
            get => txtPhone.Text;
            set => txtPhone.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Address
        {
            get => txtAddress.Text;
            set => txtAddress.Text = value;
        }

        private int _targetPriceLevelId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedPriceLevelId
        {
            get
            {
                if (cmbPriceLevel.SelectedIndex >= 0 && _priceLevels != null && _priceLevels.Count > cmbPriceLevel.SelectedIndex)
                {
                    return _priceLevels[cmbPriceLevel.SelectedIndex].Id;
                }
                return _targetPriceLevelId;
            }
            set
            {
                _targetPriceLevelId = value;
                if (_priceLevels != null)
                {
                    int index = _priceLevels.FindIndex(l => l.Id == value);
                    if (index >= 0) cmbPriceLevel.SelectedIndex = index;
                }
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal CreditLimit
        {
            get => numCreditLimit.Value;
            set => numCreditLimit.Value = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CreditTermDays
        {
            get => (int)numCreditTerm.Value;
            set => numCreditTerm.Value = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsEditMode
        {
            set
            {
                lblTitle.Text = value ? "Edit Data Pelanggan" : "Tambah Pelanggan Baru";
                btnDelete.Visible = value;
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
                btnCancel.Enabled = !value;
                btnDelete.Enabled = !value;
                btnSave.Text = value ? "SAVING..." : "SIMPAN";
            }
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetPriceLevelsDataSource(List<PriceLevelModel> levels)
        {
            _priceLevels = levels ?? new List<PriceLevelModel>();
            cmbPriceLevel.Items.Clear();
            foreach (var l in _priceLevels)
            {
                cmbPriceLevel.Items.Add($"{l.Code} - {l.Name}");
            }
            if (_targetPriceLevelId > 0 && _priceLevels.Count > 0)
            {
                int index = _priceLevels.FindIndex(l => l.Id == _targetPriceLevelId);
                if (index >= 0) cmbPriceLevel.SelectedIndex = index;
                else if (cmbPriceLevel.Items.Count > 0) cmbPriceLevel.SelectedIndex = 0;
            }
            else if (cmbPriceLevel.Items.Count > 0)
            {
                cmbPriceLevel.SelectedIndex = 0;
            }
        }

        // Fungsi pengendali logika CloseView
        public void CloseView(bool isSuccess)
        {
            this.DialogResult = isSuccess ? DialogResult.OK : DialogResult.Cancel;
            this.Close();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnSave_Click(object sender, EventArgs e)
        {
            await _presenter.SaveCustomerAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_customerId.HasValue)
            {
                var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus pelanggan '{txtName.Text}'?",
                    "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    await _presenter.DeleteCustomerAsync();
                }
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
            if (keyData == Keys.F8)
            {
                if (btnDelete.Visible && btnDelete.Enabled)
                {
                    BtnDelete_Click(this, EventArgs.Empty);
                    return true;
                }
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
