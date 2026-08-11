/* =========================================================================
 * MODULE   : FrmCategoryInput
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using TokoGrosirDesktop.Core.Base;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Models;
using TokoGrosirDesktop.Modules.MasterKategoriSatuan.Presenters;

namespace TokoGrosirDesktop.Modules.MasterKategoriSatuan.Views
{
    public partial class FrmCategoryInput : BaseForm, ICategoryInputView
    {
        private readonly CategoryInputPresenter _presenter;
        private readonly int? _categoryId;
        private List<CategoryModel> _parentCategories;

        public FrmCategoryInput(int? categoryId = null)
        {
            InitializeComponent();
            _categoryId = categoryId;
            _presenter = new CategoryInputPresenter(this);

            this.Load += FrmCategoryInput_Load;
        }

        // Event handler saat form atau modul pertama kali dimuat dan dibuka di layar
        private async void FrmCategoryInput_Load(object sender, EventArgs e)
        {
            await _presenter.InitializeAsync();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? CategoryId => _categoryId;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CategoryCode
        {
            get => txtCode.Text;
            set => txtCode.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CategoryName
        {
            get => txtName.Text;
            set => txtName.Text = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int? SelectedParentId
        {
            get
            {
                if (cmbParent.SelectedIndex > 0 && _parentCategories != null)
                {
                    return _parentCategories[cmbParent.SelectedIndex - 1].Id;
                }
                return null;
            }
            set
            {
                if (value.HasValue && _parentCategories != null)
                {
                    int index = _parentCategories.FindIndex(c => c.Id == value.Value);
                    if (index >= 0)
                    {
                        cmbParent.SelectedIndex = index + 1;
                        return;
                    }
                }
                cmbParent.SelectedIndex = 0;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsEditMode
        {
            set
            {
                lblTitle.Text = value ? "Edit Kategori Barang" : "Tambah Kategori Barang";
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
        public void SetParentCategoriesDataSource(List<CategoryModel> categories)
        {
            _parentCategories = categories ?? new List<CategoryModel>();
            cmbParent.Items.Clear();
            cmbParent.Items.Add("-- Tanpa Induk (Kategori Utama) --");
            foreach (var c in _parentCategories)
            {
                cmbParent.Items.Add($"{c.Code} - {c.Name}");
            }
            cmbParent.SelectedIndex = 0;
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
            await _presenter.SaveCategoryAsync();
        }

        // Event handler saat tombol diklik oleh pengguna di layar
        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_categoryId.HasValue)
            {
                var confirm = MessageBox.Show($"Apakah Anda yakin ingin menghapus kategori '{txtName.Text}'?",
                    "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    await _presenter.DeleteCategoryAsync();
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
