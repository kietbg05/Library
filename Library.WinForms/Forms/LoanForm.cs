using Library.Data.Entities;
using Library.Services;

namespace Library.WinForms.Forms;

public class LoanForm : Form
{
    private readonly ComboBox cbReaders = new();
    private readonly DateTimePicker dtBorrow = new();
    private readonly DateTimePicker dtDue = new();
    private readonly TextBox txtNote = new();

    private readonly TextBox txtIsbn = new();
    private readonly NumericUpDown numQty = new();

    private readonly DataGridView gridItems = new();
    private readonly DataGridView gridBorrowing = new();

    private readonly BindingSource itemsBinding = new();
    private readonly List<LoanItemView> items = new();

    public LoanForm()
    {
        Text = "Mượn / Trả";
        Width = 1150;
        Height = 720;
        StartPosition = FormStartPosition.CenterParent;

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 330 };
        Controls.Add(split);

        // ===== TOP: CREATE LOAN =====
        var pnlTop = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        split.Panel1.Controls.Add(pnlTop);

        var row1 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
        cbReaders.Width = 260;
        dtBorrow.Width = 130;
        dtDue.Width = 130;
        txtNote.Width = 260;

        row1.Controls.AddRange([
            new Label { Text = "Độc giả:", AutoSize = true, Padding = new Padding(0, 10, 0, 0) },
            cbReaders,
            new Label { Text = "Mượn:", AutoSize = true, Padding = new Padding(10, 10, 0, 0) },
            dtBorrow,
            new Label { Text = "Hạn:", AutoSize = true, Padding = new Padding(10, 10, 0, 0) },
            dtDue,
            new Label { Text = "Ghi chú:", AutoSize = true, Padding = new Padding(10, 10, 0, 0) },
            txtNote
        ]);

        var row2 = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };
        txtIsbn.Width = 220;
        numQty.Width = 80;
        numQty.Minimum = 1;
        numQty.Maximum = 50;
        numQty.Value = 1;

        var btnAddItem = new Button { Text = "Thêm sách (theo ISBN)", Width = 170 };
        btnAddItem.Click += async (_, __) => await AddItemByIsbnAsync();

        var btnRemoveItem = new Button { Text = "Xóa dòng", Width = 100 };
        btnRemoveItem.Click += (_, __) => RemoveSelectedItem();

        var btnCreateLoan = new Button { Text = "Tạo phiếu mượn", Width = 150 };
        btnCreateLoan.Click += async (_, __) => await CreateLoanAsync();

        row2.Controls.AddRange([
            new Label { Text = "ISBN:", AutoSize = true, Padding = new Padding(0, 10, 0, 0) },
            txtIsbn,
            new Label { Text = "SL:", AutoSize = true, Padding = new Padding(10, 10, 0, 0) },
            numQty,
            btnAddItem,
            btnRemoveItem,
            btnCreateLoan
        ]);

        gridItems.Dock = DockStyle.Fill;
        gridItems.ReadOnly = true;
        gridItems.AllowUserToAddRows = false;
        gridItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridItems.MultiSelect = false;
        gridItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        itemsBinding.DataSource = items;
        gridItems.DataSource = itemsBinding;

        pnlTop.Controls.Add(gridItems);
        pnlTop.Controls.Add(row2);
        pnlTop.Controls.Add(row1);

        // ===== BOTTOM: BORROWING LIST + RETURN =====
        var pnlBottom = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        split.Panel2.Controls.Add(pnlBottom);

        var bottomTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42 };

        var btnReload = new Button { Text = "Tải danh sách đang mượn", Width = 190 };
        btnReload.Click += async (_, __) => await LoadBorrowingAsync();

        var btnReturn = new Button { Text = "Trả sách (phiếu đang chọn)", Width = 210 };
        btnReturn.Click += async (_, __) => await ReturnSelectedAsync();

        bottomTop.Controls.AddRange([btnReload, btnReturn]);

        gridBorrowing.Dock = DockStyle.Fill;
        gridBorrowing.ReadOnly = true;
        gridBorrowing.AllowUserToAddRows = false;
        gridBorrowing.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridBorrowing.MultiSelect = false;
        gridBorrowing.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        pnlBottom.Controls.Add(gridBorrowing);
        pnlBottom.Controls.Add(bottomTop);

        Shown += async (_, __) =>
        {
            dtBorrow.Value = DateTime.Today;
            dtDue.Value = DateTime.Today.AddDays(7);
            await LoadReadersAsync();
            await LoadBorrowingAsync();
        };
    }

    private async Task LoadReadersAsync()
    {
        using var db = DbContextFactory.Create();
        var svc = new ReaderService(db);
        var list = await svc.ListAsync();
        cbReaders.DisplayMember = nameof(Reader.FullName);
        cbReaders.ValueMember = nameof(Reader.Id);
        cbReaders.DataSource = list;
    }

    private async Task AddItemByIsbnAsync()
    {
        try
        {
            var isbn = txtIsbn.Text.Trim();
            if (string.IsNullOrWhiteSpace(isbn)) throw new Exception("Nhập ISBN.");

            using var db = DbContextFactory.Create();
            var bookSvc = new BookService(db);
            var book = await bookSvc.FindByIsbnAsync(isbn);
            if (book == null) throw new Exception("Không tìm thấy sách theo ISBN.");

            var qty = (int)numQty.Value;

            // merge if exists
            var existing = items.FirstOrDefault(x => x.BookId == book.Id);
            if (existing != null)
            {
                existing.Qty += qty;
            }
            else
            {
                items.Add(new LoanItemView
                {
                    BookId = book.Id,
                    ISBN = book.ISBN,
                    Title = book.Title,
                    Qty = qty
                });
            }

            itemsBinding.ResetBindings(false);
            txtIsbn.Text = "";
            numQty.Value = 1;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi");
        }
    }

    private void RemoveSelectedItem()
    {
        if (gridItems.CurrentRow?.DataBoundItem is not LoanItemView it) return;
        items.Remove(it);
        itemsBinding.ResetBindings(false);
    }

    private async Task CreateLoanAsync()
    {
        try
        {
            if (cbReaders.SelectedValue is not int readerId) throw new Exception("Chọn độc giả.");
            if (items.Count == 0) throw new Exception("Chưa có sách trong danh sách mượn.");

            using var db = DbContextFactory.Create();
            var svc = new LoanService(db);

            var loanId = await svc.CreateLoanAsync(
                readerId,
                dtBorrow.Value.Date,
                dtDue.Value.Date,
                items.Select(x => (x.BookId, x.Qty)).ToList(),
                txtNote.Text
            );

            MessageBox.Show($"Đã tạo phiếu mượn #{loanId}");
            items.Clear();
            itemsBinding.ResetBindings(false);
            txtNote.Text = "";
            await LoadBorrowingAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi");
        }
    }

    private async Task LoadBorrowingAsync()
    {
        using var db = DbContextFactory.Create();
        var svc = new LoanService(db);
        var list = await svc.ListBorrowingAsync();

        gridBorrowing.DataSource = list.Select(l => new
        {
            l.Id,
            Reader = l.Reader != null ? $"{l.Reader.FullName} ({l.Reader.CardNumber})" : l.ReaderId.ToString(),
            BorrowDate = l.BorrowDate.ToString("yyyy-MM-dd"),
            DueDate = l.DueDate.ToString("yyyy-MM-dd"),
            l.Status,
            l.Note
        }).ToList();
    }

    private async Task ReturnSelectedAsync()
    {
        try
        {
            if (gridBorrowing.CurrentRow == null) throw new Exception("Chọn 1 phiếu mượn.");
            var loanId = (int)gridBorrowing.CurrentRow.Cells["Id"].Value;

            var ok = MessageBox.Show($"Trả sách cho phiếu #{loanId} ?", "Xác nhận", MessageBoxButtons.YesNo);
            if (ok != DialogResult.Yes) return;

            using var db = DbContextFactory.Create();
            var svc = new LoanService(db);
            await svc.ReturnLoanAsync(loanId, DateTime.Today);

            MessageBox.Show("Đã trả sách. Nếu trễ hạn hệ thống đã tạo/ cập nhật tiền phạt.");
            await LoadBorrowingAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi");
        }
    }

    private class LoanItemView
    {
        public int BookId { get; set; }
        public string ISBN { get; set; } = "";
        public string Title { get; set; } = "";
        public int Qty { get; set; }
    }
}
