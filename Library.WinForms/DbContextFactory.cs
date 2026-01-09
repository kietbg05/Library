using System.Configuration;
using Library.Data;
using Microsoft.EntityFrameworkCore;

namespace Library.WinForms;

public static class DbContextFactory
{
    public static LibraryDbContext Create()
    {
        var cs = ConfigurationManager.ConnectionStrings["LibraryDb"]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(cs))
            throw new Exception("Missing connection string 'LibraryDb' in App.config");

        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseSqlServer(cs)
            .Options;

        return new LibraryDbContext(options);
    }
}
