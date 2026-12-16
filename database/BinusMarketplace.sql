IF DB_ID(N'BinusMarketplaceDb') IS NULL CREATE DATABASE BinusMarketplaceDb;
GO
USE BinusMarketplaceDb;
GO

DROP TABLE IF EXISTS Notifications;
DROP TABLE IF EXISTS Comments;
DROP TABLE IF EXISTS ProductImages;
DROP TABLE IF EXISTS Products;
DROP TABLE IF EXISTS Users;
GO

/* ===================== DDL ===================== */
CREATE TABLE Users (
    Id               INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
    Username         NVARCHAR(50)  NOT NULL,
    PasswordHash     NVARCHAR(200) NOT NULL,
    FirstName        NVARCHAR(50)  NOT NULL,
    LastName         NVARCHAR(50)  NOT NULL,
    BirthDate        DATE          NOT NULL,
    Gender           NVARCHAR(10)  NOT NULL,
    PhoneNumber      NVARCHAR(20)  NOT NULL,
    Address          NVARCHAR(255) NOT NULL,
    PhotoPath        NVARCHAR(255) NULL,
    LastActiveAt     DATETIME2     NULL,
    FailedLoginCount INT           NOT NULL CONSTRAINT DF_Users_Failed DEFAULT 0,
    LockoutEnd       DATETIME2     NULL,
    CreatedAt        DATETIME2     NOT NULL
);
CREATE UNIQUE INDEX IX_Users_Username ON Users(Username);

CREATE TABLE Products (
    Id          INT IDENTITY(1,1) CONSTRAINT PK_Products PRIMARY KEY,
    SellerId    INT            NOT NULL CONSTRAINT FK_Products_Users REFERENCES Users(Id),
    Name        NVARCHAR(150)  NOT NULL,
    Price       DECIMAL(18,2)  NOT NULL,
    Description NVARCHAR(2000) NOT NULL,
    IsSold      BIT            NOT NULL CONSTRAINT DF_Products_IsSold DEFAULT 0,
    CreatedAt   DATETIME2      NOT NULL,
    UpdatedAt   DATETIME2      NULL
);
CREATE INDEX IX_Products_SellerId ON Products(SellerId);
CREATE INDEX IX_Products_IsSold_CreatedAt ON Products(IsSold, CreatedAt);

CREATE TABLE ProductImages (
    Id        INT IDENTITY(1,1) CONSTRAINT PK_ProductImages PRIMARY KEY,
    ProductId INT          NOT NULL CONSTRAINT FK_ProductImages_Products REFERENCES Products(Id) ON DELETE CASCADE,
    FilePath  NVARCHAR(255) NOT NULL,
    SortOrder INT          NOT NULL
);
CREATE INDEX IX_ProductImages_ProductId ON ProductImages(ProductId);

CREATE TABLE Comments (
    Id        INT IDENTITY(1,1) CONSTRAINT PK_Comments PRIMARY KEY,
    ProductId INT          NOT NULL CONSTRAINT FK_Comments_Products REFERENCES Products(Id) ON DELETE CASCADE,
    UserId    INT          NOT NULL CONSTRAINT FK_Comments_Users REFERENCES Users(Id),
    Text      NVARCHAR(500) NOT NULL,
    CreatedAt DATETIME2    NOT NULL
);
CREATE INDEX IX_Comments_ProductId ON Comments(ProductId);
CREATE INDEX IX_Comments_UserId ON Comments(UserId);

CREATE TABLE Notifications (
    Id             INT IDENTITY(1,1) CONSTRAINT PK_Notifications PRIMARY KEY,
    RecipientId    INT          NOT NULL CONSTRAINT FK_Notifications_Recipient REFERENCES Users(Id),
    SenderId       INT          NOT NULL CONSTRAINT FK_Notifications_Sender REFERENCES Users(Id),
    ProductId      INT          NOT NULL CONSTRAINT FK_Notifications_Products REFERENCES Products(Id) ON DELETE CASCADE,
    MessagePreview NVARCHAR(200) NOT NULL,
    IsRead         BIT          NOT NULL CONSTRAINT DF_Notifications_IsRead DEFAULT 0,
    CreatedAt      DATETIME2    NOT NULL
);
CREATE INDEX IX_Notifications_Recipient_CreatedAt ON Notifications(RecipientId, CreatedAt);
CREATE INDEX IX_Notifications_SenderId ON Notifications(SenderId);
CREATE INDEX IX_Notifications_ProductId ON Notifications(ProductId);
GO



INSERT INTO Users (Username, PasswordHash, FirstName, LastName, BirthDate, Gender, PhoneNumber, Address, LastActiveAt, CreatedAt) VALUES
(N'steven_alokie25', N'100000.sRXW5oMCjQPcj/9/1uPOmA==.SAWgKc7bdwH2jProyC8XpmZMKs6X9jqyN2xzaeWaAVY=', N'Steven', N'', '2001-05-14', N'Male', N'081234567890', N'Jl. Daan mogot Blok G No. 77', DATEADD(MINUTE, -5, SYSUTCDATETIME()), SYSUTCDATETIME()),
(N'john_doe', N'100000.mWgrZiFmzY5K3GDUPGe3qA==.gw9ie2GPe8byEedj0lL4wzoZLHFe61I4dbmjZR5xiWY=', N'John', N'Doe', '1999-03-02', N'Male', N'081200000002', N'Jl. Kebon Jeruk Raya No. 27, Jakarta Barat', DATEADD(MINUTE, -120, SYSUTCDATETIME()), SYSUTCDATETIME()),
(N'alex_b', N'100000.sWpPyM4/R3HKP/nZZqk1Lw==.8q7rtVR0NyxXQIcBY+p43Owa7Q2R8BIlVdqNWoSUqug=', N'Alex', N'B', '2000-11-21', N'Male', N'081200000003', N'Jl. Syahdan No. 9, Jakarta Barat', DATEADD(MINUTE, -30, SYSUTCDATETIME()), SYSUTCDATETIME()),
(N'jane_s', N'100000.jNqQ0rl1SDOvnaJ3niI/IQ==.3RbXKaSeYge2Jh1kwkCInIMc54+meHBom17KxOQKHKI=', N'Jane', N'S', '2002-07-09', N'Female', N'081200000004', N'Jl. Anggrek Neli Murni No. 3, Jakarta Barat', DATEADD(MINUTE, -60, SYSUTCDATETIME()), SYSUTCDATETIME());

INSERT INTO Products (SellerId, Name, Price, Description, IsSold, CreatedAt) VALUES
(1, N'Raket Padel Hirostar Alien Pro', 2500000, N'Raket padel Hirostar Alien Pro (Tolito Aguirre Signature) dirancang khusus untuk pemain agresif yang ingin mendominasi area net.

Spesifikasi & Kondisi Barang:
- Tipe Permainan: Power & Attack
- Fitur Khusus: Anti-Vibration Core
- Kondisi: Bekas pakai (pre-loved), masih sangat solid
- Kelengkapan: Dilengkapi grip hitam bawaan', 0, DATEADD(MINUTE, -10, SYSUTCDATETIME())),
(1, N'Raket Padel Metalbone CTRL 3.4 2025', 3500000, N'Raket padel Adidas Metalbone CTRL 3.4 2025, kondisi sangat baik, lengkap dengan tas dan tag asli.', 0, DATEADD(MINUTE, -20, SYSUTCDATETIME())),
(2, N'Crocs Classic Clog', 300000, N'Edisi One Piece Thousand Sunny, kondisi pristine dan tidak pernah dipakai, hanya untuk koleksi display.', 0, DATEADD(MINUTE, -30, SYSUTCDATETIME())),
(4, N'iPhone 15 1TB', 18000000, N'iPhone 15 1TB, fullset, kondisi mulus, battery health 100%.', 0, DATEADD(MINUTE, -40, SYSUTCDATETIME())),
(3, N'Yamaha R6 2012', 100000000, N'Yamaha R6 tahun 2012, pajak hidup, surat lengkap, kondisi terawat.', 0, DATEADD(MINUTE, -50, SYSUTCDATETIME())),
(2, N'Sepatu tennis Lotto', 1500000, N'Sepatu tennis Lotto ukuran 42, dipakai 2 kali, kondisi seperti baru.', 0, DATEADD(MINUTE, -60, SYSUTCDATETIME())),
(4, N'Mechanical Keyboard Keychron K2', 950000, N'Keyboard mechanical Keychron K2 switch brown, wireless, kondisi mulus.', 0, DATEADD(MINUTE, -70, SYSUTCDATETIME())),
(3, N'Monitor LG 24 inch IPS', 1200000, N'Monitor LG 24 inch IPS 75Hz, tidak ada dead pixel, lengkap kabel HDMI.', 0, DATEADD(MINUTE, -80, SYSUTCDATETIME())),
(2, N'Sepeda Lipat Pacific', 2800000, N'Sepeda lipat Pacific 16 inch, jarang dipakai, ban baru diganti.', 0, DATEADD(MINUTE, -90, SYSUTCDATETIME())),
(4, N'Kamera Canon EOS 600D', 3200000, N'Kamera Canon EOS 600D dengan lensa kit 18-55mm, shutter count rendah.', 0, DATEADD(MINUTE, -100, SYSUTCDATETIME())),
(3, N'Jaket Denim Levi''s', 450000, N'Jaket denim Levi''s ukuran L, original, kondisi 9/10.', 0, DATEADD(MINUTE, -110, SYSUTCDATETIME())),
(2, N'Headphone Sony WH-1000XM4', 2900000, N'Headphone noise cancelling Sony WH-1000XM4, lengkap box dan kabel.', 0, DATEADD(MINUTE, -120, SYSUTCDATETIME())),
(3, N'Laptop ASUS ROG Strix', 14500000, N'Laptop ASUS ROG Strix RTX 3060, RAM 16GB, SSD 1TB, masih garansi.', 0, DATEADD(MINUTE, -130, SYSUTCDATETIME())),
(4, N'Buku Pemrograman C# dan .NET', 120000, N'Buku pemrograman C# dan .NET edisi terbaru, kondisi baik, tanpa coretan.', 0, DATEADD(MINUTE, -140, SYSUTCDATETIME())),
(1, N'Grip Padel Bundle', 150000, N'Satu set grip padel baru, isi 5 pcs.', 1, DATEADD(MINUTE, -150, SYSUTCDATETIME()));

INSERT INTO ProductImages (ProductId, FilePath, SortOrder) VALUES
(1, '/uploads/seed/seed2.png', 0),
(1, '/uploads/seed/seed4.png', 1),
(2, '/uploads/seed/seed3.png', 0),
(3, '/uploads/seed/seed4.png', 0),
(3, '/uploads/seed/seed6.png', 1),
(4, '/uploads/seed/seed5.png', 0),
(5, '/uploads/seed/seed6.png', 0),
(6, '/uploads/seed/seed1.png', 0),
(7, '/uploads/seed/seed2.png', 0),
(8, '/uploads/seed/seed3.png', 0),
(9, '/uploads/seed/seed4.png', 0),
(10, '/uploads/seed/seed5.png', 0),
(11, '/uploads/seed/seed6.png', 0),
(12, '/uploads/seed/seed1.png', 0),
(13, '/uploads/seed/seed2.png', 0),
(14, '/uploads/seed/seed3.png', 0),
(15, '/uploads/seed/seed4.png', 0);

INSERT INTO Comments (ProductId, UserId, Text, CreatedAt) VALUES
(1, 3, N'Apakah harganya bisa di nego menjadi 2.200.000 ?', DATEADD(MINUTE, -2, SYSUTCDATETIME())),
(1, 4, N'Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!', DATEADD(MINUTE, -60, SYSUTCDATETIME())),
(3, 1, N'Is this still available?', DATEADD(MINUTE, -1440, SYSUTCDATETIME())),
(3, 2, N'Yes, it is! Let me know if you want to COD at campus.', DATEADD(MINUTE, -1400, SYSUTCDATETIME()));

-- Notifikasi untuk penjual (komentar pembeli pada produk milik penjual)
INSERT INTO Notifications (RecipientId, SenderId, ProductId, MessagePreview, IsRead, CreatedAt) VALUES
(1, 3, 1, N'Apakah harganya bisa di nego menjadi 2.200.000 ?', 0, DATEADD(MINUTE, -2, SYSUTCDATETIME())),
(1, 4, 1, N'Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!', 0, DATEADD(MINUTE, -60, SYSUTCDATETIME())),
(2, 1, 3, N'Is this still available?', 0, DATEADD(MINUTE, -1440, SYSUTCDATETIME()));
GO
