CREATE DATABASE LibraryDB;
GO
USE LibraryDB;
GO

CREATE TABLE Books (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    ISBN          NVARCHAR(20)  NOT NULL UNIQUE,
    Title         NVARCHAR(200) NOT NULL,
    Author        NVARCHAR(150) NOT NULL,
    Category      NVARCHAR(100) NULL,
    Publisher     NVARCHAR(150) NULL,
    PublishYear   INT NULL,
    Quantity      INT NOT NULL DEFAULT 0,
    CreatedAt     DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE Readers (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    FullName    NVARCHAR(150) NOT NULL,
    Phone       NVARCHAR(20) NULL,
    Email       NVARCHAR(120) NULL,
    Address     NVARCHAR(250) NULL,
    CardNumber  NVARCHAR(30) NOT NULL UNIQUE,
    Status      NVARCHAR(20) NOT NULL DEFAULT N'Active', -- Active/Locked
    CreatedAt   DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO

CREATE TABLE Loans (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    ReaderId    INT NOT NULL,
    BorrowDate  DATE NOT NULL,
    DueDate     DATE NOT NULL,
    ReturnDate  DATE NULL,
    Status      NVARCHAR(20) NOT NULL DEFAULT N'Borrowing', -- Borrowing/Returned
    Note        NVARCHAR(250) NULL,
    CONSTRAINT FK_Loans_Readers FOREIGN KEY (ReaderId) REFERENCES Readers(Id)
);
GO

CREATE TABLE LoanItems (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    LoanId   INT NOT NULL,
    BookId   INT NOT NULL,
    Qty      INT NOT NULL DEFAULT 1,
    CONSTRAINT FK_LoanItems_Loans FOREIGN KEY (LoanId) REFERENCES Loans(Id),
    CONSTRAINT FK_LoanItems_Books FOREIGN KEY (BookId) REFERENCES Books(Id)
);
GO

CREATE TABLE Fines (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    LoanId    INT NOT NULL UNIQUE,
    Amount    DECIMAL(18,2) NOT NULL DEFAULT 0,
    Paid      BIT NOT NULL DEFAULT 0,
    Reason    NVARCHAR(250) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Fines_Loans FOREIGN KEY (LoanId) REFERENCES Loans(Id)
);
GO

CREATE TABLE Users (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Username     NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    Role         NVARCHAR(20) NOT NULL DEFAULT 'Staff' -- Admin/Staff
);
GO

CREATE INDEX IX_Books_Title ON Books(Title);
CREATE INDEX IX_Loans_ReaderId ON Loans(ReaderId);
CREATE INDEX IX_LoanItems_LoanId ON LoanItems(LoanId);
GO

-- Seed sample data (optional)
INSERT INTO Books (ISBN, Title, Author, Category, Publisher, PublishYear, Quantity)
VALUES
(N'9780132350884', N'Clean Code', N'Robert C. Martin', N'Software', N'Prentice Hall', 2008, 5),
(N'9780201633610', N'Design Patterns', N'GoF', N'Software', N'Addison-Wesley', 1994, 3);

INSERT INTO Readers (FullName, Phone, Email, Address, CardNumber, Status)
VALUES
(N'Nguyễn Văn A', N'0900000001', N'a@example.com', N'HCM', N'CARD0001', N'Active'),
(N'Trần Thị B', N'0900000002', N'b@example.com', N'HN', N'CARD0002', N'Active');
GO
