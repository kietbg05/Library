namespace Library.Data.Entities;

public class Book
{
    public int Id { get; set; }
    public string ISBN { get; set; } = "";
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string? Category { get; set; }
    public string? Publisher { get; set; }
    public int? PublishYear { get; set; }
    public int Quantity { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class Reader
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string CardNumber { get; set; } = "";
    public string Status { get; set; } = "Active"; // Active/Locked
    public DateTime CreatedAt { get; set; }
}

public class Loan
{
    public int Id { get; set; }
    public int ReaderId { get; set; }
    public Reader? Reader { get; set; }

    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }

    public string Status { get; set; } = "Borrowing"; // Borrowing/Returned
    public string? Note { get; set; }

    public List<LoanItem> Items { get; set; } = new();
    public Fine? Fine { get; set; }
}

public class LoanItem
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public Loan? Loan { get; set; }

    public int BookId { get; set; }
    public Book? Book { get; set; }

    public int Qty { get; set; }
}

public class Fine
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public Loan? Loan { get; set; }

    public decimal Amount { get; set; }
    public bool Paid { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}
