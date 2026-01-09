using Library.WinForms.Forms;

namespace Library.WinForms;

public class MainForm : Form
{
    public MainForm()
    {
        Text = "Library Manager (.NET 8 + SQL Server)";
        Width = 1100;
        Height = 700;
        StartPosition = FormStartPosition.CenterScreen;

        var menu = new MenuStrip();

        var mCatalog = new ToolStripMenuItem("Danh mục");
        var mBooks = new ToolStripMenuItem("Sách");
        var mReaders = new ToolStripMenuItem("Độc giả");

        mBooks.Click += (_, __) => new BookForm().ShowDialog(this);
        mReaders.Click += (_, __) => new ReaderForm().ShowDialog(this);
        mCatalog.DropDownItems.Add(mBooks);
        mCatalog.DropDownItems.Add(mReaders);

        var mLoan = new ToolStripMenuItem("Mượn/Trả");
        mLoan.Click += (_, __) => new LoanForm().ShowDialog(this);

        var mReport = new ToolStripMenuItem("Báo cáo");
        var mOverdue = new ToolStripMenuItem("Quá hạn");
        mOverdue.Click += (_, __) => new OverdueReportForm().ShowDialog(this);
        mReport.DropDownItems.Add(mOverdue);

        menu.Items.AddRange([mCatalog, mLoan, mReport]);

        MainMenuStrip = menu;
        Controls.Add(menu);

        var lbl = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Text = "Chọn menu để bắt đầu (Sách / Độc giả / Mượn-Trả / Báo cáo)"
        };
        Controls.Add(lbl);
    }
}
