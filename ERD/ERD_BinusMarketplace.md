# Entity Relationship Diagram (ERD) - Binus Marketplace

```mermaid
erDiagram
    MsUser ||--o{ MsProduct : "sells (IdSeller)"
    MsUser ||--o{ TrComment : "writes (IdUser)"
    MsUser ||--o{ TrNotification : "receives (IdRecipient)"
    MsUser ||--o{ TrNotification : "triggers (IdSender)"
    MsProduct ||--|{ TrProductImage : "has (IdProduct)"
    MsProduct ||--o{ TrComment : "receives (IdProduct)"
    MsProduct ||--o{ TrNotification : "relates to (IdProduct)"
    TrComment ||--o{ TrNotification : "creates (IdComment)"

    MsUser {
        nvarchar(36) IdUser PK
        nvarchar(50) Username UK
        nvarchar(100) FirstName
        nvarchar(100) LastName
        nvarchar(255) PasswordHash
        date BirthDate
        nvarchar(10) Gender
        nvarchar(20) PhoneNumber
        nvarchar(500) Address
        nvarchar(300) AvatarUrl
        datetime2 LastLoginAt
        int FailedLoginAttempts
        datetime2 LockoutEndAt
        bit Stsrc
        datetime2 Datein
        nvarchar(36) Userin
        datetime2 Dateup
        nvarchar(36) Userup
    }

    MsProduct {
        nvarchar(36) IdProduct PK
        nvarchar(36) IdSeller FK
        nvarchar(150) Name
        decimal(18_2) Price
        nvarchar(2000) Description
        bit IsSold
        datetime2 SoldAt
        bit Stsrc
        datetime2 Datein
        nvarchar(36) Userin
        datetime2 Dateup
        nvarchar(36) Userup
    }

    TrProductImage {
        nvarchar(36) IdProductImage PK
        nvarchar(36) IdProduct FK
        nvarchar(300) ImageUrl
        int SortOrder
        bit Stsrc
        datetime2 Datein
        nvarchar(36) Userin
    }

    TrComment {
        nvarchar(36) IdComment PK
        nvarchar(36) IdProduct FK
        nvarchar(36) IdUser FK
        nvarchar(500) Message
        bit Stsrc
        datetime2 Datein
        nvarchar(36) Userin
    }

    TrNotification {
        nvarchar(36) IdNotification PK
        nvarchar(36) IdRecipient FK
        nvarchar(36) IdSender FK
        nvarchar(36) IdProduct FK
        nvarchar(36) IdComment FK
        nvarchar(200) MessagePreview
        bit IsRead
        bit Stsrc
        datetime2 Datein
        nvarchar(36) Userin
    }
```

## Ringkasan Tabel & Relasi

1. **MsUser**: Menyimpan akun pengguna (pembeli maupun penjual), termasuk kredensial hash, tanggal lahir, gender, kontak, foto profil, waktu aktif login terakhir (`LastLoginAt`), serta counter lockout (`FailedLoginAttempts`, `LockoutEndAt`) untuk proteksi brute-force.
2. **MsProduct**: Menyimpan produk yang dijual oleh pengguna (`IdSeller` -> `MsUser.IdUser`), harga, deskripsi, dan status terjual (`IsSold`, `SoldAt`).
3. **TrProductImage**: Menyimpan 1 sampai 10 URL gambar untuk setiap produk (`IdProduct` -> `MsProduct.IdProduct`) dengan urutan `SortOrder`.
4. **TrComment**: Menyimpan komentar/diskusi tanya-jawab pada produk antara calon pembeli dan penjual (`IdProduct` -> `MsProduct.IdProduct`, `IdUser` -> `MsUser.IdUser`).
5. **TrNotification**: Menyimpan notifikasi pesan masuk untuk penjual ketika calon pembeli mengirim komentar (`IdRecipient` dan `IdSender` -> `MsUser.IdUser`, `IdProduct` -> `MsProduct.IdProduct`, `IdComment` -> `TrComment.IdComment`).
