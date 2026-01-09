using Library.Data;
using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Services;

public class ReaderService
{
    private readonly LibraryDbContext _db;
    public ReaderService(LibraryDbContext db) => _db = db;

    public Task<List<Reader>> ListAsync(string? keyword = null)
    {
        var q = _db.Readers.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            q = q.Where(r => r.FullName.Contains(keyword) || r.CardNumber.Contains(keyword) || (r.Phone ?? "").Contains(keyword));
        }
        return q.OrderByDescending(r => r.Id).ToListAsync();
    }

    public async Task AddAsync(Reader r)
    {
        Validate(r);
        r.CreatedAt = DateTime.Now;
        _db.Readers.Add(r);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Reader r)
    {
        Validate(r);
        var cur = await _db.Readers.FirstAsync(x => x.Id == r.Id);
        cur.FullName = r.FullName;
        cur.Phone = r.Phone;
        cur.Email = r.Email;
        cur.Address = r.Address;
        cur.CardNumber = r.CardNumber;
        cur.Status = r.Status;
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var cur = await _db.Readers.FirstAsync(x => x.Id == id);
        _db.Readers.Remove(cur);
        await _db.SaveChangesAsync();
    }

    private static void Validate(Reader r)
    {
        if (string.IsNullOrWhiteSpace(r.FullName)) throw new Exception("Tên độc giả không được trống.");
        if (string.IsNullOrWhiteSpace(r.CardNumber)) throw new Exception("Mã thẻ không được trống.");
        if (r.Status is not ("Active" or "Locked")) throw new Exception("Status chỉ nhận Active/Locked.");
    }
}
