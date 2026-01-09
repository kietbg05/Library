using Library.Services;

namespace Library.WinForms.Forms;

public class OverdueReportForm : Form
{
    private readonly DataGridView grid = new();
    private readonly Button btnReload = new();

    public OverdueReportForm()
    {
        Text = "Báo cáo Quá hạn";
        Width = 950;
        Height = 600;
        StartPosition = FormStartPosition.CenterParent;

        btnReload.Text = "Tải lại";
        btnReload.Dock = DockStyle.Top;
        btnReload.Height = 40;
        btnReload.Click += async (_, __) => await LoadAsync();

        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        Controls.Add(grid);
        Controls.Add(btnReload);

        Shown += async (_, __) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        using var db = DbContextFactory.Create();
        var svc = new LoanService(db);
        var list = await svc.ListOverdueAsync(DateTime.Today);

        grid.DataSource = list.Select(l => new
        {
            l.Id,
            Reader = l.Reader != null ? $"{l.Reader.FullName} ({l.Reader.CardNumber})" : l.ReaderId.ToString(),
            BorrowDate = l.BorrowDate.ToString("yyyy-MM-dd"),
            DueDate = l.DueDate.ToString("yyyy-MM-dd"),
            OverdueDays = (DateTime.Today.Date - l.DueDate.Date).Days,
            l.Note
        }).ToList();
    }
}
