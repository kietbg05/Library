using Library.Data.Entities;
using Library.Services;

namespace Library.WinForms.Forms;

public class BookForm : Form
{
    private readonly DataGridView _grid = new();
    private readonly TextBox txtISBN = new();
    private readonly TextBox txtTitle = new();
    private readonly TextBox txtAuthor = new();
    private readonly TextBox txtCategory = new();
    private readonly TextBox txtPublisher = new();
    private readonly TextBox txtYear = new();
    private readonly TextBox txtQty = new();
    private readonly TextBox txtSearch = new();

    private Book? _selected;

    public BookForm()
    {
        Text = "Quản lý Sách";
        Width = 1000;
        Height = 650;
        StartPosition = FormStartPosition.CenterParent;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(10) };
        var pnlForm = new TableLayoutPanel { Dock = DockStyle.Top, Height = 140, Padding = new Padding(10), ColumnCount = 6, RowCount = 2 };
        pnlForm.ColumnStyles.Clear();
        for (int i = 0; i < 6; i++) pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66f));
        pnlForm.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        pnlForm.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        AddField(pnlForm, 0, 0, "ISBN", txtISBN);
        AddField(pnlForm, 1, 0, "Tên sách", txtTitle);
        AddField(pnlForm, 2, 0, "Tác giả", txtAuthor);
        AddField(pnlForm, 3, 0, "Thể loại", txtCategory);
        AddField(pnlForm, 4, 0, "NXB", txtPublisher);
        AddField(pnlForm, 5, 0, "Năm", txtYear);
        AddField(pnlForm, 0, 1, "Số lượng", txtQty);

        var btnAdd = new Button { Text = "Thêm", Width = 90 };
        var btnUpdate = new Button { Text = "Sửa", Width = 90 };
        var btnDelete = new Button { Text = "Xóa", Width = 90 };
        var btnClear = new Button { Text = "Clear", Width = 90 };

        btnAdd.Click += async (_, __) => await AddAsync();
        btnUpdate.Click += async (_, __) => await UpdateAsync();
        btnDelete.Click += async (_, __) => await DeleteAsync();
        btnClear.Click += (_, __) => ClearInputs();

        var pnlBtns = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45, Padding = new Padding(10) };
        pnlBtns.Controls.AddRange([btnAdd, btnUpdate, btnDelete, btnClear]);

        var lblSearch = new Label { Text = "Tìm:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) };
        var btnSearch = new Button { Text = "Search", Width = 90 };
        btnSearch.Click += async (_, __) => await LoadAsync(txtSearch.Text);

        pnlTop.Controls.Add(lblSearch);
        txtSearch.Width = 300;
        txtSearch.Left = 40;
        pnlTop.Controls.Add(txtSearch);
        btnSearch.Left = 350;
        pnlTop.Controls.Add(btnSearch);

        _grid.Dock = DockStyle.Fill;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.SelectionChanged += (_, __) => OnSelect();

        Controls.Add(_grid);
        Controls.Add(pnlBtns);
        Controls.Add(pnlForm);
        Controls.Add(pnlTop);

        Shown += async (_, __) => await LoadAsync();
    }

    private void AddField(TableLayoutPanel pnl, int col, int row, string label, Control input)
    {
        var container = new Panel { Dock = DockStyle.Fill };
        var lbl = new Label { Text = label, Dock = DockStyle.Top, Height = 18 };
        input.Dock = DockStyle.Fill;
        container.Controls.Add(input);
        container.Controls.Add(lbl);
        pnl.Controls.Add(container, col, row);
    }

    private async Task LoadAsync(string? keyword = null)
    {
        using var db = DbContextFactory.Create();
        var svc = new BookService(db);
        _grid.DataSource = await svc.ListAsync(keyword);
    }

    private void OnSelect()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Book b) return;
        _selected = b;

        txtISBN.Text = b.ISBN;
        txtTitle.Text = b.Title;
        txtAuthor.Text = b.Author;
        txtCategory.Text = b.Category ?? "";
        txtPublisher.Text = b.Publisher ?? "";
        txtYear.Text = b.PublishYear?.ToString() ?? "";
        txtQty.Text = b.Quantity.ToString();
    }

    private async Task AddAsync()
    {
        try
        {
            var b = new Book
            {
                ISBN = txtISBN.Text.Trim(),
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Category = NullIfEmpty(txtCategory.Text),
                Publisher = NullIfEmpty(txtPublisher.Text),
                PublishYear = IntOrNull(txtYear.Text),
                Quantity = int.Parse(txtQty.Text.Trim())
            };

            using var db = DbContextFactory.Create();
            var svc = new BookService(db);
            await svc.AddAsync(b);

            await LoadAsync();
            MessageBox.Show("Đã thêm sách.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi");
        }
    }

    private async Task UpdateAsync()
    {
        try
        {
            if (_selected == null) throw new Exception("Chưa chọn sách.");
            var b = new Book
            {
                Id = _selected.Id,
                ISBN = txtISBN.Text.Trim(),
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Category = NullIfEmpty(txtCategory.Text),
                Publisher = NullIfEmpty(txtPublisher.Text),
                PublishYear = IntOrNull(txtYear.Text),
                Quantity = int.Parse(txtQty.Text.Trim())
            };

            using var db = DbContextFactory.Create();
            var svc = new BookService(db);
            await svc.UpdateAsync(b);

            await LoadAsync();
            MessageBox.Show("Đã cập nhật.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi");
        }
    }

    private async Task DeleteAsync()
    {
        try
        {
            if (_selected == null) throw new Exception("Chưa chọn sách.");
            var ok = MessageBox.Show($"Xóa sách: {_selected.Title}?", "Xác nhận", MessageBoxButtons.YesNo);
            if (ok != DialogResult.Yes) return;

            using var db = DbContextFactory.Create();
            var svc = new BookService(db);
            await svc.DeleteAsync(_selected.Id);

            ClearInputs();
            await LoadAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi");
        }
    }

    private void ClearInputs()
    {
        _selected = null;
        txtISBN.Text = "";
        txtTitle.Text = "";
        txtAuthor.Text = "";
        txtCategory.Text = "";
        txtPublisher.Text = "";
        txtYear.Text = "";
        txtQty.Text = "";
    }

    private static string? NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    private static int? IntOrNull(string s) => int.TryParse(s?.Trim(), out var v) ? v : null;
}
