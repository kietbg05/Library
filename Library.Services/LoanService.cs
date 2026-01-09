using Library.Data;
using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Services;

public class LoanService
{
    private readonly LibraryDbContext _db;
    public LoanService(LibraryDbContext db) => _db = db;

    public int MaxBooksPerLoan { get; set; } = 5;
    public decimal FinePerDay { get; set; } = 2000m;

    public async Task<int> CreateLoanAsync(int readerId, DateTime borrowDate, DateTime dueDate, List<(int bookId, int qty)> items, string? note = null)
    {
        if (items.Count == 0) throw new Exception("Danh sách sách mượn trống.");
        if (items.Sum(x => x.qty) > MaxBooksPerLoan) throw new Exception($"Chỉ được mượn tối đa {MaxBooksPerLoan} cuốn.");

        var reader = await _db.Readers.FirstOrDefaultAsync(r => r.Id == readerId);
        if (reader == null) throw new Exception("Không tìm thấy độc giả.");
        if (reader.Status == "Locked") throw new Exception("Thẻ đang bị khóa, không thể mượn.");

        foreach (var (bookId, qty) in items)
        {
            var book = await _db.Books.FirstOrDefaultAsync(b => b.Id == bookId);
            if (book == null) throw new Exception($"Không tìm thấy sách Id={bookId}");
            if (qty <= 0) throw new Exception("Số lượng mượn phải > 0.");
            if (book.Quantity < qty) throw new Exception($"Sách '{book.Title}' không đủ tồn (còn {book.Quantity}).");
        }

        using var tx = await _db.Database.BeginTransactionAsync();

        foreach (var (bookId, qty) in items)
        {
            var book = await _db.Books.FirstAsync(b => b.Id == bookId);
            book.Quantity -= qty;
        }

        var loan = new Loan
        {
            ReaderId = readerId,
            BorrowDate = borrowDate.Date,
            DueDate = dueDate.Date,
            Status = "Borrowing",
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            Items = items.Select(x => new LoanItem { BookId = x.bookId, Qty = x.qty }).ToList()
        };

        _db.Loans.Add(loan);
        await _db.SaveChangesAsync();
        await tx.CommitAsync();

        return loan.Id;
    }

    public async Task ReturnLoanAsync(int loanId, DateTime returnDate)
    {
        var loan = await _db.Loans
            .Include(l => l.Items)
            .FirstOrDefaultAsync(l => l.Id == loanId);

        if (loan == null) throw new Exception("Không tìm thấy phiếu mượn.");
        if (loan.Status == "Returned") throw new Exception("Phiếu này đã trả rồi.");

        using var tx = await _db.Database.BeginTransactionAsync();

        foreach (var it in loan.Items)
        {
            var book = await _db.Books.FirstAsync(b => b.Id == it.BookId);
            book.Quantity += it.Qty;
        }

        loan.ReturnDate = returnDate.Date;
        loan.Status = "Returned";

        var overdueDays = (returnDate.Date - loan.DueDate.Date).Days;
        if (overdueDays > 0)
        {
            var fineAmount = overdueDays * FinePerDay;

            var fine = await _db.Fines.FirstOrDefaultAsync(f => f.LoanId == loan.Id);
            if (fine == null)
            {
                fine = new Fine
                {
                    LoanId = loan.Id,
                    Amount = fineAmount,
                    Paid = false,
                    Reason = $"Trễ hạn {overdueDays} ngày",
                    CreatedAt = DateTime.Now
                };
                _db.Fines.Add(fine);
            }
            else
            {
                fine.Amount = fineAmount;
                fine.Reason = $"Trễ hạn {overdueDays} ngày";
            }
        }

        await _db.SaveChangesAsync();
        await tx.CommitAsync();
    }

    public Task<List<Loan>> ListBorrowingAsync()
    {
        return _db.Loans.AsNoTracking()
            .Include(l => l.Reader)
            .Where(l => l.Status == "Borrowing")
            .OrderByDescending(l => l.Id)
            .ToListAsync();
    }

    public Task<List<Loan>> ListOverdueAsync(DateTime today)
    {
        return _db.Loans.AsNoTracking()
            .Include(l => l.Reader)
            .Where(l => l.Status == "Borrowing" && l.DueDate < today.Date)
            .OrderBy(l => l.DueDate)
            .ToListAsync();
    }
}
