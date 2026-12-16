# ERD - Binus Marketplace

```mermaid
erDiagram
    USERS ||--o{ PRODUCTS : "menjual (SellerId)"
    PRODUCTS ||--|{ PRODUCT_IMAGES : "memiliki 1..10 foto"
    PRODUCTS ||--o{ COMMENTS : "dikomentari"
    USERS ||--o{ COMMENTS : "menulis (UserId)"
    USERS ||--o{ NOTIFICATIONS : "menerima (RecipientId)"
    USERS ||--o{ NOTIFICATIONS : "memicu (SenderId)"
    PRODUCTS ||--o{ NOTIFICATIONS : "terkait (ProductId)"

    USERS {
        int Id PK
        nvarchar Username UK
        nvarchar PasswordHash
        nvarchar FirstName
        nvarchar LastName
        date BirthDate
        nvarchar Gender
        nvarchar PhoneNumber
        nvarchar Address
        nvarchar PhotoPath
        datetime2 LastActiveAt
        int FailedLoginCount
        datetime2 LockoutEnd
        datetime2 CreatedAt
    }
    PRODUCTS {
        int Id PK
        int SellerId FK
        nvarchar Name
        decimal Price
        nvarchar Description
        bit IsSold
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }
    PRODUCT_IMAGES {
        int Id PK
        int ProductId FK
        nvarchar FilePath
        int SortOrder
    }
    COMMENTS {
        int Id PK
        int ProductId FK
        int UserId FK
        nvarchar Text
        datetime2 CreatedAt
    }
    NOTIFICATIONS {
        int Id PK
        int RecipientId FK
        int SenderId FK
        int ProductId FK
        nvarchar MessagePreview
        bit IsRead
        datetime2 CreatedAt
    }
```

## Penjelasan singkat
| Tabel | Fungsi | Catatan desain |
|---|---|---|
| Users | Akun, profil, autentikasi | `Username` unik. `FailedLoginCount` + `LockoutEnd` untuk bruteforce (HTTP 429). `LastActiveAt` untuk "Active 2 hours ago". |
| Products | Barang jualan | `IsSold = 1` → hilang dari marketplace, tampil "SOLD" di My Listings penjual. |
| ProductImages | Foto produk (1..10) | File fisik di `wwwroot/uploads`, DB hanya menyimpan path. `SortOrder` menentukan thumbnail utama. |
| Comments | Komentar & balasan penjual | Penjual = `Comments.UserId = Products.SellerId` (tidak perlu kolom role). |
| Notifications | Notifikasi lonceng | Dibuat Backend saat pembeli berkomentar. `MessagePreview` = cuplikan komentar. |

## Aturan relasi
- Hapus Product → `ProductImages`, `Comments`, `Notifications` ikut terhapus (CASCADE).
- FK ke `Users` memakai NO ACTION (user tidak dihapus; menghindari multiple cascade path di SQL Server).
