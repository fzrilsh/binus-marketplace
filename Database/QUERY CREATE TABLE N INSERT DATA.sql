-- =======================================================================
-- BINUS MARKETPLACE DATABASE SCRIPT (DDL + DML SEEDING)
-- SQL Server / Azure SQL Edge Compatible
-- =======================================================================

-- =======================================================================
-- 1. TABLE: MsUser
-- Menyimpan data pengguna (pembeli dan penjual).
-- =======================================================================
CREATE TABLE [MsUser] (
    [IdUser] NVARCHAR(36) NOT NULL,
    [Username] NVARCHAR(50) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [PasswordHash] NVARCHAR(255) NOT NULL,
    [BirthDate] DATE NOT NULL,
    [Gender] NVARCHAR(10) NOT NULL,
    [PhoneNumber] NVARCHAR(20) NOT NULL,
    [Address] NVARCHAR(500) NOT NULL,
    [AvatarUrl] NVARCHAR(300) NULL,
    [LastLoginAt] DATETIME2 NULL,
    [FailedLoginAttempts] INT NOT NULL DEFAULT 0,
    [LockoutEndAt] DATETIME2 NULL,
    [Stsrc] BIT NOT NULL,
    [Datein] DATETIME2 NOT NULL,
    [Userin] NVARCHAR(36) NOT NULL,
    [Dateup] DATETIME2 NULL,
    [Userup] NVARCHAR(36) NULL,
    CONSTRAINT [PK_MsUser] PRIMARY KEY ([IdUser])
);

CREATE UNIQUE INDEX [IX_MsUser_Username] ON [MsUser] ([Username]);

-- =======================================================================
-- 2. TABLE: MsProduct
-- Menyimpan data produk yang dijual oleh pengguna.
-- =======================================================================
CREATE TABLE [MsProduct] (
    [IdProduct] NVARCHAR(36) NOT NULL,
    [IdSeller] NVARCHAR(36) NOT NULL,
    [Name] NVARCHAR(150) NOT NULL,
    [Price] DECIMAL(18, 2) NOT NULL,
    [Description] NVARCHAR(2000) NOT NULL,
    [IsSold] BIT NOT NULL DEFAULT 0,
    [SoldAt] DATETIME2 NULL,
    [Stsrc] BIT NOT NULL,
    [Datein] DATETIME2 NOT NULL,
    [Userin] NVARCHAR(36) NOT NULL,
    [Dateup] DATETIME2 NULL,
    [Userup] NVARCHAR(36) NULL,
    CONSTRAINT [PK_MsProduct] PRIMARY KEY ([IdProduct]),
    CONSTRAINT [FK_MsProduct_MsUser_IdSeller] FOREIGN KEY ([IdSeller]) REFERENCES [MsUser] ([IdUser]) ON DELETE NO ACTION
);

CREATE INDEX [IX_MsProduct_IdSeller] ON [MsProduct] ([IdSeller]);
CREATE INDEX [IX_MsProduct_Name] ON [MsProduct] ([Name]);
CREATE INDEX [IX_MsProduct_IsSold_Stsrc] ON [MsProduct] ([IsSold], [Stsrc]);

-- =======================================================================
-- 3. TABLE: TrProductImage
-- Menyimpan 1 sampai 10 gambar untuk setiap produk.
-- =======================================================================
CREATE TABLE [TrProductImage] (
    [IdProductImage] NVARCHAR(36) NOT NULL,
    [IdProduct] NVARCHAR(36) NOT NULL,
    [ImageUrl] NVARCHAR(300) NOT NULL,
    [SortOrder] INT NOT NULL,
    [Stsrc] BIT NOT NULL,
    [Datein] DATETIME2 NOT NULL,
    [Userin] NVARCHAR(36) NOT NULL,
    CONSTRAINT [PK_TrProductImage] PRIMARY KEY ([IdProductImage]),
    CONSTRAINT [FK_TrProductImage_MsProduct_IdProduct] FOREIGN KEY ([IdProduct]) REFERENCES [MsProduct] ([IdProduct]) ON DELETE CASCADE
);

CREATE INDEX [IX_TrProductImage_IdProduct_SortOrder] ON [TrProductImage] ([IdProduct], [SortOrder]);

-- =======================================================================
-- 4. TABLE: TrComment
-- Menyimpan komentar tanya-jawab pada produk.
-- =======================================================================
CREATE TABLE [TrComment] (
    [IdComment] NVARCHAR(36) NOT NULL,
    [IdProduct] NVARCHAR(36) NOT NULL,
    [IdUser] NVARCHAR(36) NOT NULL,
    [Message] NVARCHAR(500) NOT NULL,
    [Stsrc] BIT NOT NULL,
    [Datein] DATETIME2 NOT NULL,
    [Userin] NVARCHAR(36) NOT NULL,
    CONSTRAINT [PK_TrComment] PRIMARY KEY ([IdComment]),
    CONSTRAINT [FK_TrComment_MsProduct_IdProduct] FOREIGN KEY ([IdProduct]) REFERENCES [MsProduct] ([IdProduct]) ON DELETE CASCADE,
    CONSTRAINT [FK_TrComment_MsUser_IdUser] FOREIGN KEY ([IdUser]) REFERENCES [MsUser] ([IdUser]) ON DELETE NO ACTION
);

CREATE INDEX [IX_TrComment_IdProduct_Datein] ON [TrComment] ([IdProduct], [Datein]);
CREATE INDEX [IX_TrComment_IdUser] ON [TrComment] ([IdUser]);

-- =======================================================================
-- 5. TABLE: TrNotification
-- Menyimpan notifikasi pesan masuk untuk penjual.
-- =======================================================================
CREATE TABLE [TrNotification] (
    [IdNotification] NVARCHAR(36) NOT NULL,
    [IdRecipient] NVARCHAR(36) NOT NULL,
    [IdSender] NVARCHAR(36) NOT NULL,
    [IdProduct] NVARCHAR(36) NOT NULL,
    [IdComment] NVARCHAR(36) NOT NULL,
    [MessagePreview] NVARCHAR(200) NOT NULL,
    [IsRead] BIT NOT NULL DEFAULT 0,
    [Stsrc] BIT NOT NULL,
    [Datein] DATETIME2 NOT NULL,
    [Userin] NVARCHAR(36) NOT NULL,
    CONSTRAINT [PK_TrNotification] PRIMARY KEY ([IdNotification]),
    CONSTRAINT [FK_TrNotification_MsUser_IdRecipient] FOREIGN KEY ([IdRecipient]) REFERENCES [MsUser] ([IdUser]) ON DELETE NO ACTION,
    CONSTRAINT [FK_TrNotification_MsUser_IdSender] FOREIGN KEY ([IdSender]) REFERENCES [MsUser] ([IdUser]) ON DELETE NO ACTION,
    CONSTRAINT [FK_TrNotification_MsProduct_IdProduct] FOREIGN KEY ([IdProduct]) REFERENCES [MsProduct] ([IdProduct]) ON DELETE CASCADE,
    CONSTRAINT [FK_TrNotification_TrComment_IdComment] FOREIGN KEY ([IdComment]) REFERENCES [TrComment] ([IdComment]) ON DELETE NO ACTION
);

CREATE INDEX [IX_TrNotification_IdRecipient_IsRead_Datein] ON [TrNotification] ([IdRecipient], [IsRead], [Datein]);
CREATE INDEX [IX_TrNotification_IdSender] ON [TrNotification] ([IdSender]);
CREATE INDEX [IX_TrNotification_IdProduct] ON [TrNotification] ([IdProduct]);
CREATE INDEX [IX_TrNotification_IdComment] ON [TrNotification] ([IdComment]);

-- =======================================================================
-- 6. SEED DATA: MsUser
-- Password default:
--   steven_alokie25 -> steven123
--   john_doe        -> johndoe123
--   alex_b          -> alex123
--   jane_s          -> jane123
-- =======================================================================
INSERT INTO [MsUser] ([IdUser], [Username], [FirstName], [LastName], [PasswordHash], [BirthDate], [Gender], [PhoneNumber], [Address], [AvatarUrl], [LastLoginAt], [FailedLoginAttempts], [LockoutEndAt], [Stsrc], [Datein], [Userin], [Dateup], [Userup])
VALUES
('11111111-1111-1111-1111-111111111111', 'steven_alokie25', 'Steven', 'Alokie', 'AQAAAAIAAYagAAAAEEhXh8oNN6/w0o5IeAh+l/EVGOX2vQaIZ9pNz/WIOXa1zI2p+P4ll6SBH9lgGG6PeA==', '2002-05-14', 'Male', '081234567890', 'Jl. Daan mogot Blok G No. 77', '/uploads/avatars/steven.jpg', DATEADD(MINUTE, -5, GETUTCDATE()), 0, NULL, 1, DATEADD(DAY, -10, GETUTCDATE()), 'SYSTEM', NULL, NULL),
('22222222-2222-2222-2222-222222222222', 'john_doe', 'John', 'Doe', 'AQAAAAIAAYagAAAAEMqibJKi5nzZJvurO4OE5RpNtg43CIf9F0la4bMd5c4oK1wzsyWe3pRWC5jHBv0QtA==', '2000-03-21', 'Male', '081298765432', 'Jl. Kebon Jeruk Raya No. 27, Jakarta Barat', '/uploads/avatars/john.jpg', DATEADD(HOUR, -2, GETUTCDATE()), 0, NULL, 1, DATEADD(DAY, -9, GETUTCDATE()), 'SYSTEM', NULL, NULL),
('33333333-3333-3333-3333-333333333333', 'alex_b', 'Alex', 'B', 'AQAAAAIAAYagAAAAEDi1PyTfX98xm4zjV05Oa2bLEjZNwxut2L+Ytn+QdUX1xBf3oBxkhg790VOH1O7tzg==', '2001-08-09', 'Male', '081355551234', 'Jl. Kemanggisan Ilir No. 12, Jakarta Barat', '/uploads/avatars/alex.jpg', DATEADD(HOUR, -1, GETUTCDATE()), 0, NULL, 1, DATEADD(DAY, -8, GETUTCDATE()), 'SYSTEM', NULL, NULL),
('44444444-4444-4444-4444-444444444444', 'jane_s', 'Jane', 'S', 'AQAAAAIAAYagAAAAEBeTOsIl6Yb3xF5BC66Q3THlwCZqgHVI4lc0JkzfO268c93wE3yHyg6g3pzblYNMlg==', '2002-11-03', 'Female', '081988884321', 'Jl. Palmerah Barat No. 45, Jakarta Selatan', '/uploads/avatars/jane.jpg', DATEADD(MINUTE, -30, GETUTCDATE()), 0, NULL, 1, DATEADD(DAY, -7, GETUTCDATE()), 'SYSTEM', NULL, NULL);

-- =======================================================================
-- 7. SEED DATA: MsProduct (16 Produk)
-- =======================================================================
INSERT INTO [MsProduct] ([IdProduct], [IdSeller], [Name], [Price], [Description], [IsSold], [SoldAt], [Stsrc], [Datein], [Userin], [Dateup], [Userup])
VALUES
('aaaa0001-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', 'Raket Padel Hirostar Alien Pro', 2500000.00, 'Raket padel Hirostar Alien Pro (Tolito Aguirre Signature) dirancang khusus untuk pemain agresif yang ingin mendominasi area net. Kondisi pre-loved terawat.', 0, NULL, 1, DATEADD(MINUTE, -10, GETUTCDATE()), '11111111-1111-1111-1111-111111111111', NULL, NULL),
('aaaa0002-0000-0000-0000-000000000002', '11111111-1111-1111-1111-111111111111', 'Raket Padel Metalbone CTRL 3.4 2025', 3500000.00, 'Raket Padel Adidas Metalbone CTRL 3.4 keluaran 2025 dengan Weight & Balance System. Kondisi mulus 95%, lengkap dengan tas bawaan.', 0, NULL, 1, DATEADD(MINUTE, -20, GETUTCDATE()), '11111111-1111-1111-1111-111111111111', NULL, NULL),
('bbbb0001-0000-0000-0000-000000000001', '22222222-2222-2222-2222-222222222222', 'Crocs Classic Clog', 300000.00, 'Set sail with this stunning One Piece Thousand Sunny edition of the Crocs Classic Clog, a must-have piece for true fans and collectors.', 0, NULL, 1, DATEADD(MINUTE, -5, GETUTCDATE()), '22222222-2222-2222-2222-222222222222', NULL, NULL),
('bbbb0002-0000-0000-0000-000000000002', '22222222-2222-2222-2222-222222222222', 'iPhone 15 1TB', 18000000.00, 'iPhone 15 kapasitas 1TB warna biru pastel, resmi iBox Indonesia. Battery health 97%, fullset box dan kabel original USB-C.', 0, NULL, 1, DATEADD(MINUTE, -6, GETUTCDATE()), '22222222-2222-2222-2222-222222222222', NULL, NULL),
('bbbb0003-0000-0000-0000-000000000003', '33333333-3333-3333-3333-333333333333', 'Yamaha R6 2012', 100000000.00, 'Yamaha YZF-R6 tahun 2012 warna biru putih. Pajak hidup, knalpot racing slip-on, ban Pirelli Diablo Rosso masih tebal.', 0, NULL, 1, DATEADD(MINUTE, -7, GETUTCDATE()), '33333333-3333-3333-3333-333333333333', NULL, NULL),
('bbbb0004-0000-0000-0000-000000000004', '44444444-4444-4444-4444-444444444444', 'Sepatu tennis Lotto', 1500000.00, 'Sepatu tennis Lotto Mirage size 42 EUR warna putih navy merah. Baru dipakai 2 kali di lapangan hardcourt.', 0, NULL, 1, DATEADD(MINUTE, -8, GETUTCDATE()), '44444444-4444-4444-4444-444444444444', NULL, NULL),
('bbbb0005-0000-0000-0000-000000000005', '22222222-2222-2222-2222-222222222222', 'Keychron K2 Mechanical Keyboard', 1150000.00, 'Keyboard mekanikal wireless 75% brown switch, hot-swappable, RGB backlight, lengkap dengan box.', 0, NULL, 1, DATEADD(MINUTE, -30, GETUTCDATE()), '22222222-2222-2222-2222-222222222222', NULL, NULL),
('bbbb0006-0000-0000-0000-000000000006', '33333333-3333-3333-3333-333333333333', 'MacBook Air M2 256GB Midnight', 14500000.00, 'MacBook Air M2 13 inch 8GB/256GB warna Midnight. Cycle count rendah, fisik mulus tanpa dent.', 0, NULL, 1, DATEADD(MINUTE, -40, GETUTCDATE()), '33333333-3333-3333-3333-333333333333', NULL, NULL),
('bbbb0007-0000-0000-0000-000000000007', '44444444-4444-4444-4444-444444444444', 'Sony WH-1000XM5 Noise Cancelling', 4200000.00, 'Headphone wireless ANC terbaik dari Sony, warna hitam, earpad masih empuk, lengkap hardcase.', 0, NULL, 1, DATEADD(MINUTE, -50, GETUTCDATE()), '44444444-4444-4444-4444-444444444444', NULL, NULL),
('bbbb0008-0000-0000-0000-000000000008', '22222222-2222-2222-2222-222222222222', 'Nike Dunk Low Retro Panda US 9', 1650000.00, 'Nike Dunk Low Panda original size US 9 / 42.5 EUR. Pemakaian wajar, insole bersih.', 0, NULL, 1, DATEADD(MINUTE, -60, GETUTCDATE()), '22222222-2222-2222-2222-222222222222', NULL, NULL),
('bbbb0009-0000-0000-0000-000000000009', '33333333-3333-3333-3333-333333333333', 'iPad Air M1 64GB WiFi Space Gray', 7800000.00, 'iPad Air generasi 5 chip M1, layar mulus sudah terpasang tempered glass paperlike.', 0, NULL, 1, DATEADD(MINUTE, -70, GETUTCDATE()), '33333333-3333-3333-3333-333333333333', NULL, NULL),
('bbbb0010-0000-0000-0000-000000000010', '44444444-4444-4444-4444-444444444444', 'Logitech MX Master 3S Wireless', 1350000.00, 'Mouse produktivitas ergonomis dengan scroll wheel MagSpeed dan klik senyap.', 0, NULL, 1, DATEADD(MINUTE, -80, GETUTCDATE()), '44444444-4444-4444-4444-444444444444', NULL, NULL),
('bbbb0011-0000-0000-0000-000000000011', '22222222-2222-2222-2222-222222222222', 'Kindle Paperwhite 11th Gen 16GB', 2100000.00, 'E-reader Kindle Paperwhite layar 6.8 inch dengan warm light dan tahan air IPX8.', 0, NULL, 1, DATEADD(MINUTE, -90, GETUTCDATE()), '22222222-2222-2222-2222-222222222222', NULL, NULL),
('bbbb0012-0000-0000-0000-000000000012', '44444444-4444-4444-4444-444444444444', 'Stanley Quencher Tumbler 40oz', 650000.00, 'Tumbler stainless steel original warna Rose Quartz kapasitas 1.18L, baru belum dipakai.', 0, NULL, 1, DATEADD(MINUTE, -100, GETUTCDATE()), '44444444-4444-4444-4444-444444444444', NULL, NULL),
('bbbb0013-0000-0000-0000-000000000013', '33333333-3333-3333-3333-333333333333', 'Fujifilm X-T30 Body Only Silver', 9500000.00, 'Kamera mirrorless Fujifilm X-T30 sensor 26MP, shutter count rendah, bonus 2 baterai.', 0, NULL, 1, DATEADD(MINUTE, -110, GETUTCDATE()), '33333333-3333-3333-3333-333333333333', NULL, NULL),
('bbbb0014-0000-0000-0000-000000000014', '22222222-2222-2222-2222-222222222222', 'Herschel Little America Backpack', 950000.00, 'Tas ransel laptop 15 inch warna Navy Tan, bahan kuat dan kompartemen padded.', 0, NULL, 1, DATEADD(MINUTE, -120, GETUTCDATE()), '22222222-2222-2222-2222-222222222222', NULL, NULL);

-- =======================================================================
-- 8. SEED DATA: TrProductImage (22 Gambar)
-- =======================================================================
INSERT INTO [TrProductImage] ([IdProductImage], [IdProduct], [ImageUrl], [SortOrder], [Stsrc], [Datein], [Userin])
VALUES
('10000001-0000-0000-0000-000000000001', 'aaaa0001-0000-0000-0000-000000000001', '/uploads/products/padel-hirostar-1.jpg', 0, 1, GETUTCDATE(), '11111111-1111-1111-1111-111111111111'),
('10000001-0000-0000-0000-000000000002', 'aaaa0001-0000-0000-0000-000000000001', '/uploads/products/padel-hirostar-2.jpg', 1, 1, GETUTCDATE(), '11111111-1111-1111-1111-111111111111'),
('10000002-0000-0000-0000-000000000001', 'aaaa0002-0000-0000-0000-000000000002', '/uploads/products/padel-metalbone-1.jpg', 0, 1, GETUTCDATE(), '11111111-1111-1111-1111-111111111111'),
('10000002-0000-0000-0000-000000000002', 'aaaa0002-0000-0000-0000-000000000002', '/uploads/products/padel-metalbone-2.jpg', 1, 1, GETUTCDATE(), '11111111-1111-1111-1111-111111111111'),
('20000001-0000-0000-0000-000000000001', 'bbbb0001-0000-0000-0000-000000000001', '/uploads/products/crocs-sunny-1.jpg', 0, 1, GETUTCDATE(), '22222222-2222-2222-2222-222222222222'),
('20000001-0000-0000-0000-000000000002', 'bbbb0001-0000-0000-0000-000000000001', '/uploads/products/crocs-sunny-2.jpg', 1, 1, GETUTCDATE(), '22222222-2222-2222-2222-222222222222'),
('20000002-0000-0000-0000-000000000001', 'bbbb0002-0000-0000-0000-000000000002', '/uploads/products/iphone-15-1.jpg', 0, 1, GETUTCDATE(), '22222222-2222-2222-2222-222222222222'),
('20000002-0000-0000-0000-000000000002', 'bbbb0002-0000-0000-0000-000000000002', '/uploads/products/iphone-15-2.jpg', 1, 1, GETUTCDATE(), '22222222-2222-2222-2222-222222222222'),
('20000003-0000-0000-0000-000000000001', 'bbbb0003-0000-0000-0000-000000000003', '/uploads/products/yamaha-r6-1.jpg', 0, 1, GETUTCDATE(), '33333333-3333-3333-3333-333333333333'),
('20000003-0000-0000-0000-000000000002', 'bbbb0003-0000-0000-0000-000000000003', '/uploads/products/yamaha-r6-2.jpg', 1, 1, GETUTCDATE(), '33333333-3333-3333-3333-333333333333'),
('20000004-0000-0000-0000-000000000001', 'bbbb0004-0000-0000-0000-000000000004', '/uploads/products/lotto-tennis-1.jpg', 0, 1, GETUTCDATE(), '44444444-4444-4444-4444-444444444444'),
('20000004-0000-0000-0000-000000000002', 'bbbb0004-0000-0000-0000-000000000004', '/uploads/products/lotto-tennis-2.jpg', 1, 1, GETUTCDATE(), '44444444-4444-4444-4444-444444444444'),
('20000005-0000-0000-0000-000000000001', 'bbbb0005-0000-0000-0000-000000000005', '/uploads/products/keyboard-mech-1.jpg', 0, 1, GETUTCDATE(), '22222222-2222-2222-2222-222222222222'),
('20000006-0000-0000-0000-000000000001', 'bbbb0006-0000-0000-0000-000000000006', '/uploads/products/macbook-air-1.jpg', 0, 1, GETUTCDATE(), '33333333-3333-3333-3333-333333333333'),
('20000007-0000-0000-0000-000000000001', 'bbbb0007-0000-0000-0000-000000000007', '/uploads/products/sony-wh1000-1.jpg', 0, 1, GETUTCDATE(), '44444444-4444-4444-4444-444444444444'),
('20000008-0000-0000-0000-000000000001', 'bbbb0008-0000-0000-0000-000000000008', '/uploads/products/nike-dunk-1.jpg', 0, 1, GETUTCDATE(), '22222222-2222-2222-2222-222222222222'),
('20000009-0000-0000-0000-000000000001', 'bbbb0009-0000-0000-0000-000000000009', '/uploads/products/ipad-air-1.jpg', 0, 1, GETUTCDATE(), '33333333-3333-3333-3333-333333333333'),
('20000010-0000-0000-0000-000000000001', 'bbbb0010-0000-0000-0000-000000000010', '/uploads/products/logitech-mx-1.jpg', 0, 1, GETUTCDATE(), '44444444-4444-4444-4444-444444444444'),
('20000011-0000-0000-0000-000000000001', 'bbbb0011-0000-0000-0000-000000000011', '/uploads/products/kindle-pw-1.jpg', 0, 1, GETUTCDATE(), '22222222-2222-2222-2222-222222222222'),
('20000012-0000-0000-0000-000000000001', 'bbbb0012-0000-0000-0000-000000000012', '/uploads/products/stanley-cup-1.jpg', 0, 1, GETUTCDATE(), '44444444-4444-4444-4444-444444444444'),
('20000013-0000-0000-0000-000000000001', 'bbbb0013-0000-0000-0000-000000000013', '/uploads/products/camera-fuji-1.jpg', 0, 1, GETUTCDATE(), '33333333-3333-3333-3333-333333333333'),
('20000014-0000-0000-0000-000000000001', 'bbbb0014-0000-0000-0000-000000000014', '/uploads/products/backpack-herschel-1.jpg', 0, 1, GETUTCDATE(), '22222222-2222-2222-2222-222222222222');

-- =======================================================================
-- 9. SEED DATA: TrComment
-- =======================================================================
INSERT INTO [TrComment] ([IdComment], [IdProduct], [IdUser], [Message], [Stsrc], [Datein], [Userin])
VALUES
('cccc0001-0000-0000-0000-000000000001', 'bbbb0001-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', 'Is this still available?', 1, DATEADD(MINUTE, -45, GETUTCDATE()), '11111111-1111-1111-1111-111111111111'),
('cccc0002-0000-0000-0000-000000000002', 'bbbb0001-0000-0000-0000-000000000001', '22222222-2222-2222-2222-222222222222', 'Yes, it is! Let me know if you want to COD at campus.', 1, DATEADD(MINUTE, -30, GETUTCDATE()), '22222222-2222-2222-2222-222222222222'),
('cccc0003-0000-0000-0000-000000000003', 'aaaa0001-0000-0000-0000-000000000001', '33333333-3333-3333-3333-333333333333', 'Can the price be negotiated to 2000k? I want to buy the racket.', 1, DATEADD(MINUTE, -2, GETUTCDATE()), '33333333-3333-3333-3333-333333333333'),
('cccc0004-0000-0000-0000-000000000004', 'aaaa0001-0000-0000-0000-000000000001', '44444444-4444-4444-4444-444444444444', 'Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!', 1, DATEADD(HOUR, -1, GETUTCDATE()), '44444444-4444-4444-4444-444444444444');

-- =======================================================================
-- 10. SEED DATA: TrNotification
-- =======================================================================
INSERT INTO [TrNotification] ([IdNotification], [IdRecipient], [IdSender], [IdProduct], [IdComment], [MessagePreview], [IsRead], [Stsrc], [Datein], [Userin])
VALUES
('dddd0001-0000-0000-0000-000000000001', '11111111-1111-1111-1111-111111111111', '33333333-3333-3333-3333-333333333333', 'aaaa0001-0000-0000-0000-000000000001', 'cccc0003-0000-0000-0000-000000000003', 'Can the price be negotiated to 2000k? I want to buy the racket.', 0, 1, DATEADD(MINUTE, -2, GETUTCDATE()), '33333333-3333-3333-3333-333333333333'),
('dddd0002-0000-0000-0000-000000000002', '11111111-1111-1111-1111-111111111111', '44444444-4444-4444-4444-444444444444', 'aaaa0001-0000-0000-0000-000000000001', 'cccc0004-0000-0000-0000-000000000004', 'Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!', 0, 1, DATEADD(HOUR, -1, GETUTCDATE()), '44444444-4444-4444-4444-444444444444');
