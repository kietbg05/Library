using Library.Data.Entities;
using Library.Services;

namespace Library.WinForms.Forms;

public class ReaderForm : Form
{
    private readonly DataGridView _grid = new();
    private readonly TextBox txtName = new();
    private readonly TextBox txtPhone = new();
    private readonly TextBox txtEmail = new();
    private readonly TextBox txtAddress = new();
    private readonly TextBox txtCard = new();
    private readonly ComboBox cbStatus = new();
    private readonly TextBox txtSearch = new();

    private Reader? _selected;

    public ReaderForm()
    {
        Text = "Quản lý Độc giả";
        Width = 1000;
        Height = 650;
        StartPosition = FormStartPosition.CenterParent;

        cbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cbStatus.Items.AddRange(["Active", "Locked"]);
        cbStatus.SelectedIndex = 0;

        var pnlTop = new Panel { Dock = DockStyle.Top, Height = 90, Padding = new Padding(10) };

        var pnlForm = new TableLayoutPanel { Dock = DockStyle.Top, Height = 140, Padding = new Padding(10), ColumnCount = 6, RowCount = 2 };
        for (int i = 0; i < 6; i++) pnlForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.66f));
        pnlForm.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        pnlForm.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        AddField(pnlForm, 0, 0, "Họ tên", txtName);
        AddField(pnlForm, 1, 0, "Điện thoại", txtPhone);
        AddField(pnlForm, 2, 0, "Email", txtEmail);
        AddField(pnlForm, 3, 0, "Địa chỉ", txtAddress);
        AddField(pnlForm, 4, 0, "Mã thẻ", txtCard);
        AddField(pnlForm, 5, 0, "Trạng thái", cbStatus);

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
        var svc = new ReaderService(db);
        _grid.DataSource = await svc.ListAsync(keyword);
    }

    private void OnSelect()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Reader r) return;
        _selected = r;

        txtName.Text = r.FullName;
        txtPhone.Text = r.Phone ?? "";
        txtEmail.Text = r.Email ?? "";
        txtAddress.Text = r.Address ?? "";
        txtCard.Text = r.CardNumber;
        cbStatus.SelectedItem = r.Status;
    }

    private async Task AddAsync()
    {
        try
        {
            var r = new Reader
            {
                FullName = txtName.Text.Trim(),
                Phone = NullIfEmpty(txtPhone.Text),
                Email = NullIfEmpty(txtEmail.Text),
                Address = NullIfEmpty(txtAddress.Text),
                CardNumber = txtCard.Text.Trim(),
                Status = cbStatus.SelectedItem?.ToString() ?? "Active"
            };

            using var db = DbContextFactory.Create();
            var svc = new ReaderService(db);
            await svc.AddAsync(r);

            await LoadAsync();
            MessageBox.Show("Đã thêm độc giả.");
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
            if (_selected == null) throw new Exception("Chưa chọn độc giả.");
            var r = new Reader
            {
                Id = _selected.Id,
                FullName = txtName.Text.Trim(),
                Phone = NullIfEmpty(txtPhone.Text),
                Email = NullIfEmpty(txtEmail.Text),
                Address = NullIfEmpty(txtAddress.Text),
                CardNumber = txtCard.Text.Trim(),
                Status = cbStatus.SelectedItem?.ToString() ?? "Active"
            };

            using var db = DbContextFactory.Create();
            var svc = new ReaderService(db);
            await svc.UpdateAsync(r);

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
            if (_selected == null) throw new Exception("Chưa chọn độc giả.");
            var ok = MessageBox.Show($"Xóa độc giả: {_selected.FullName}?", "Xác nhận", MessageBoxButtons.YesNo);
            if (ok != DialogResult.Yes) return;

            using var db = DbContextFactory.Create();
            var svc = new ReaderService(db);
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
        txtName.Text = "";
        txtPhone.Text = "";
        txtEmail.Text = "";
        txtAddress.Text = "";
        txtCard.Text = "";
        cbStatus.SelectedIndex = 0;
    }

    private static string? NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
