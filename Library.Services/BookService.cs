using Library.Data;
using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Services;

public class BookService
{
    private readonly LibraryDbContext _db;
    public BookService(LibraryDbContext db) => _db = db;

    public Task<List<Book>> ListAsync(string? keyword = null)
    {
        var q = _db.Books.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            q = q.Where(b => b.Title.Contains(keyword) || b.Author.Contains(keyword) || b.ISBN.Contains(keyword));
        }
        return q.OrderByDescending(b => b.Id).ToListAsync();
    }

    public async Task AddAsync(Book b)
    {
        Validate(b);
        b.CreatedAt = DateTime.Now;
        _db.Books.Add(b);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Book b)
    {
        Validate(b);
        var cur = await _db.Books.FirstAsync(x => x.Id == b.Id);
        cur.ISBN = b.ISBN;
        cur.Title = b.Title;
        cur.Author = b.Author;
        cur.Category = b.Category;
        cur.Publisher = b.Publisher;
        cur.PublishYear = b.PublishYear;
        cur.Quantity = b.Quantity;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var cur = await _db.Books.FirstAsync(x => x.Id == id);
        _db.Books.Remove(cur);
        await _db.SaveChangesAsync();
    }

    public Task<Book?> FindByIsbnAsync(string isbn)
    {
        isbn = isbn.Trim();
        return _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.ISBN == isbn);
    }

    private static void Validate(Book b)
    {
        if (string.IsNullOrWhiteSpace(b.ISBN)) throw new Exception("ISBN không được trống.");
        if (string.IsNullOrWhiteSpace(b.Title)) throw new Exception("Tên sách không được trống.");
        if (string.IsNullOrWhiteSpace(b.Author)) throw new Exception("Tác giả không được trống.");
        if (b.Quantity < 0) throw new Exception("Số lượng không hợp lệ.");
    }
}
