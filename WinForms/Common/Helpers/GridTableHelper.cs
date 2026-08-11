/* =========================================================================
 * MODULE   : GridTableHelper
 * DESKRIPSI: Komponen antarmuka & logika pendukung aplikasi Toko Grosir Desktop.
 * PETUNJUK : Gunakan arsitektur MVP / Service Helper yang tersedia secara terpusat.
 * ========================================================================= */
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace TokoGrosirDesktop.Common.Helpers
{
    public class GridTableHelper<T> where T : class
    {
        private readonly DataGridView _grid;
        private readonly Panel _paginationHostPanel;

        private List<T> _originalSource = new List<T>();
        private List<T> _filteredSource = new List<T>();
        private List<T> _sortedSource = new List<T>();

        private int _currentPage = 1;
        private int _pageSize = 25; // Default 25 entries per page
        private string _sortProperty = null;
        private ListSortDirection _sortDirection = ListSortDirection.Ascending;
        private string _searchQuery = "";

        // UI Pagination Controls
        private Panel _pnlToolbar;
        private ComboBox _cmbPageSize;
        private TextBox _txtSearch;
        private Label _lblInfo;
        private Button _btnFirst;
        private Button _btnPrev;
        private Button _btnNext;
        private Button _btnLast;
        private Label _lblPageNav;

        public GridTableHelper(DataGridView grid, Panel paginationHostPanel = null)
        {
            _grid = grid ?? throw new ArgumentNullException(nameof(grid));
            _paginationHostPanel = paginationHostPanel;

            ConfigureGrid();
            CreatePaginationControls();
        }

        // Fungsi pengendali logika ConfigureGrid
        private void ConfigureGrid()
        {
            _grid.AllowUserToAddRows = false;
            _grid.AllowUserToDeleteRows = false;
            _grid.ReadOnly = true;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.MultiSelect = false;
            _grid.RowHeadersVisible = false;

            // Enable custom column header click for sorting
            _grid.ColumnHeaderMouseClick -= Grid_ColumnHeaderMouseClick;
            _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;
        }

        // Menyimpan data PaginationControls baru ke database server backend
        private void CreatePaginationControls()
        {
            _pnlToolbar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(8, 5, 8, 5)
            };

            FlowLayoutPanel flowLeft = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(5, 8, 5, 0)
            };

            // Left Section: Show Entries
            Label lblShow = new Label
            {
                Text = "Tampilkan:",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                Margin = new Padding(0, 5, 6, 0)
            };

            _cmbPageSize = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 75,
                Font = new Font("Segoe UI", 9F),
                Margin = new Padding(0, 1, 15, 0)
            };
            _cmbPageSize.Items.AddRange(new object[] { "10", "25", "50", "100", "Semua" });
            _cmbPageSize.SelectedIndex = 1; // Default 25
            _cmbPageSize.SelectedIndexChanged += CmbPageSize_SelectedIndexChanged;

            // Search Box Section
            Label lblSearch = new Label
            {
                Text = "🔍 Cari:",
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                Margin = new Padding(0, 5, 6, 0)
            };

            _txtSearch = new TextBox
            {
                Width = 180,
                Font = new Font("Segoe UI", 9F),
                Margin = new Padding(0, 2, 15, 0)
            };
            _txtSearch.TextChanged += TxtSearch_TextChanged;

            // Info Label
            _lblInfo = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.FromArgb(108, 117, 125),
                Margin = new Padding(0, 5, 0, 0)
            };

            flowLeft.Controls.Add(lblShow);
            flowLeft.Controls.Add(_cmbPageSize);
            flowLeft.Controls.Add(lblSearch);
            flowLeft.Controls.Add(_txtSearch);
            flowLeft.Controls.Add(_lblInfo);

            // Navigation Buttons (Far Right)
            _btnFirst = CreateNavButton("|<", 42);
            _btnPrev = CreateNavButton("<", 38);
            _lblPageNav = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Text = "Hal 1 / 1",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(13, 110, 253),
                Margin = new Padding(8, 7, 8, 0)
            };
            _btnNext = CreateNavButton(">", 38);
            _btnLast = CreateNavButton(">|", 42);

            _btnFirst.Click += (s, e) => GoToPage(1);
            _btnPrev.Click += (s, e) => GoToPage(_currentPage - 1);
            _btnNext.Click += (s, e) => GoToPage(_currentPage + 1);
            _btnLast.Click += (s, e) => GoToPage(TotalPages);

            FlowLayoutPanel flowNav = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 4, 5, 0)
            };
            flowNav.Controls.Add(_btnFirst);
            flowNav.Controls.Add(_btnPrev);
            flowNav.Controls.Add(_lblPageNav);
            flowNav.Controls.Add(_btnNext);
            flowNav.Controls.Add(_btnLast);

            _pnlToolbar.Controls.Add(flowLeft);
            _pnlToolbar.Controls.Add(flowNav);

            if (_paginationHostPanel != null)
            {
                _paginationHostPanel.Controls.Clear();
                _pnlToolbar.Dock = DockStyle.Fill;
                _paginationHostPanel.Controls.Add(_pnlToolbar);
            }
            else if (_grid.Parent != null)
            {
                _grid.Parent.Controls.Add(_pnlToolbar);
                _pnlToolbar.BringToFront();
            }
        }

        // Menyimpan data NavButton baru ke database server backend
        private Button CreateNavButton(string text, int width)
        {
            var btn = new Button
            {
                Text = text,
                Width = width,
                Height = 32,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                Margin = new Padding(3, 0, 3, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // Mengisi dan memperbarui data sumber (DataSource) ke komponen tabel DataGridView
        public void SetData(IEnumerable<T> data)
        {
            _originalSource = data != null ? data.ToList() : new List<T>();
            _currentPage = 1;
            ApplyFilterAndSort();
        }

        // Fungsi pengendali logika GetSelectedRow
        public T GetSelectedRow()
        {
            if (_grid.CurrentRow != null && _grid.CurrentRow.DataBoundItem is T item)
            {
                return item;
            }
            return null;
        }

        // Fungsi pengendali logika CmbPageSize_SelectedIndexChanged
        private void CmbPageSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            string val = _cmbPageSize.SelectedItem?.ToString();
            if (val == "Semua")
            {
                _pageSize = 0;
            }
            else if (int.TryParse(val, out int size))
            {
                _pageSize = size;
            }
            _currentPage = 1;
            RenderCurrentPage();
        }

        // Fungsi pengendali logika TxtSearch_TextChanged
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            _searchQuery = _txtSearch.Text?.Trim().ToLower() ?? "";
            _currentPage = 1;
            ApplyFilterAndSort();
        }

        // Fungsi pengendali logika Grid_ColumnHeaderMouseClick
        private void Grid_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex < 0 || e.ColumnIndex >= _grid.Columns.Count) return;

            var col = _grid.Columns[e.ColumnIndex];
            string propName = col.DataPropertyName;

            if (string.IsNullOrEmpty(propName)) return;

            if (_sortProperty == propName)
            {
                _sortDirection = _sortDirection == ListSortDirection.Ascending 
                    ? ListSortDirection.Descending 
                    : ListSortDirection.Ascending;
            }
            else
            {
                _sortProperty = propName;
                _sortDirection = ListSortDirection.Ascending;
            }

            // Update column header Glyphs/Indicators
            foreach (DataGridViewColumn c in _grid.Columns)
            {
                c.HeaderCell.SortGlyphDirection = SortOrder.None;
            }
            col.HeaderCell.SortGlyphDirection = _sortDirection == ListSortDirection.Ascending 
                ? SortOrder.Ascending 
                : SortOrder.Descending;

            ApplyFilterAndSort();
        }

        // Fungsi pengendali logika ApplyFilterAndSort
        private void ApplyFilterAndSort()
        {
            // 1. Live Global Search Filtering
            if (string.IsNullOrEmpty(_searchQuery))
            {
                _filteredSource = new List<T>(_originalSource);
            }
            else
            {
                var props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                _filteredSource = _originalSource.Where(item =>
                {
                    foreach (var prop in props)
                    {
                        var val = prop.GetValue(item);
                        if (val != null && val.ToString().ToLower().Contains(_searchQuery))
                        {
                            return true;
                        }
                    }
                    return false;
                }).ToList();
            }

            // 2. Column Sorting
            if (!string.IsNullOrEmpty(_sortProperty))
            {
                PropertyInfo prop = typeof(T).GetProperty(_sortProperty, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (prop != null)
                {
                    if (_sortDirection == ListSortDirection.Ascending)
                    {
                        _sortedSource = _filteredSource.OrderBy(x => prop.GetValue(x, null)).ToList();
                    }
                    else
                    {
                        _sortedSource = _filteredSource.OrderByDescending(x => prop.GetValue(x, null)).ToList();
                    }
                }
                else
                {
                    _sortedSource = new List<T>(_filteredSource);
                }
            }
            else
            {
                _sortedSource = new List<T>(_filteredSource);
            }

            RenderCurrentPage();
        }

        private int TotalPages
        {
            get
            {
                if (_pageSize <= 0 || _sortedSource.Count == 0) return 1;
                return (int)Math.Ceiling((double)_sortedSource.Count / _pageSize);
            }
        }

        // Fungsi pengendali logika GoToPage
        private void GoToPage(int pageNumber)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageNumber > TotalPages) pageNumber = TotalPages;
            _currentPage = pageNumber;
            RenderCurrentPage();
        }

        // Fungsi pengendali logika RenderCurrentPage
        private void RenderCurrentPage()
        {
            List<T> pageItems;
            int totalItems = _sortedSource.Count;
            int startItem = 0;
            int endItem = 0;

            if (_pageSize <= 0)
            {
                pageItems = new List<T>(_sortedSource);
                startItem = totalItems > 0 ? 1 : 0;
                endItem = totalItems;
                _lblPageNav.Text = "Hal 1 / 1";
            }
            else
            {
                if (_currentPage > TotalPages) _currentPage = TotalPages;
                int skip = (_currentPage - 1) * _pageSize;
                pageItems = _sortedSource.Skip(skip).Take(_pageSize).ToList();

                startItem = totalItems > 0 ? skip + 1 : 0;
                endItem = Math.Min(skip + _pageSize, totalItems);
                _lblPageNav.Text = $"Hal {_currentPage} / {TotalPages}";
            }

            // Bind DataGridView
            _grid.DataSource = null;
            _grid.DataSource = pageItems;

            // Update Info & Navigation UI state
            if (string.IsNullOrEmpty(_searchQuery))
            {
                _lblInfo.Text = $"Menampilkan {startItem:N0} - {endItem:N0} dari {totalItems:N0} data";
            }
            else
            {
                _lblInfo.Text = $"Menampilkan {startItem:N0} - {endItem:N0} dari {totalItems:N0} data (disaring dari {_originalSource.Count:N0} total)";
            }

            UpdateButtonState(_btnFirst, _currentPage > 1);
            UpdateButtonState(_btnPrev, _currentPage > 1);
            UpdateButtonState(_btnNext, _currentPage < TotalPages);
            UpdateButtonState(_btnLast, _currentPage < TotalPages);
        }

        // Memperbarui perubahan data ButtonState yang telah disunting pengguna
        private void UpdateButtonState(Button btn, bool enabled)
        {
            btn.Enabled = enabled;
            if (enabled)
            {
                btn.BackColor = Color.FromArgb(13, 110, 253);
                btn.ForeColor = Color.White;
                btn.Cursor = Cursors.Hand;
            }
            else
            {
                btn.BackColor = Color.FromArgb(233, 236, 239);
                btn.ForeColor = Color.FromArgb(108, 117, 125);
                btn.Cursor = Cursors.Default;
            }
        }
    }
}
