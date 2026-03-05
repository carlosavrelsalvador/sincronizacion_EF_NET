/* ============================================================
   DATABASE SCRIPT - DummyData
   SQL Server
   ============================================================ */

/* ============================================================
   TABLA: Roles
   ============================================================ */
IF OBJECT_ID('dbo.Roles', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Roles (
        RoleId INT IDENTITY(1,1) PRIMARY KEY,
        RoleName VARCHAR(50) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Roles_IsActive DEFAULT 1,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Roles_CreatedAt DEFAULT SYSDATETIME(),
        CONSTRAINT UQ_Roles_RoleName UNIQUE (RoleName)
    );
END
GO

/* ============================================================
   TABLA: Users
   ============================================================ */
IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username VARCHAR(50) NOT NULL,
        Email VARCHAR(150) NOT NULL,
        PasswordHash VARBINARY(64) NOT NULL,
        PasswordSalt VARBINARY(32) NOT NULL,
        RoleId INT NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT 1,
        IsLocked BIT NOT NULL CONSTRAINT DF_Users_IsLocked DEFAULT 0,
        FailedAttempts INT NOT NULL CONSTRAINT DF_Users_FailedAttempts DEFAULT 0,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME(),
        LastLogin DATETIME2 NULL,
        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT UQ_Users_Email UNIQUE (Email),
        CONSTRAINT FK_Users_Role FOREIGN KEY (RoleId)
            REFERENCES dbo.Roles(RoleId)
    );
END
GO

/* ============================================================
   TABLA: Products
   ============================================================ */
IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        Price DECIMAL(18,2) NOT NULL,
        InStock BIT NOT NULL
    );
END
GO

/* ============================================================
   INDICES
   ============================================================ */
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Users_Email'
      AND object_id = OBJECT_ID('dbo.Users')
)
BEGIN
    CREATE INDEX IX_Users_Email ON dbo.Users (Email);
END
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_Users_Username'
      AND object_id = OBJECT_ID('dbo.Users')
)
BEGIN
    CREATE INDEX IX_Users_Username ON dbo.Users (Username);
END
GO

