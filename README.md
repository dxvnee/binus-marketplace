# Binus Marketplace

Aplikasi marketplace jual-beli barang bekas khas lingkungan kampus: pengguna mendaftar, memasang
listing produk (dengan hingga 10 foto), mengomentari produk orang lain, dan menerima notifikasi
saat produknya dikomentari. Dibangun dengan **.NET 8** — backend **ASP.NET Core Web API** dan
frontend **Blazor WebAssembly**.

## Teknologi

| Lapisan | Teknologi |
|---|---|
| Backend | ASP.NET Core 8 Web API, EF Core 8, SQL Server, JWT Bearer, API Versioning (`Asp.Versioning`), Swagger/OpenAPI |
| Frontend | Blazor WebAssembly (.NET 8) |
| Database | SQL Server (DDL + seeding tersedia sebagai skrip SQL) |
| Testing | xUnit, `Microsoft.AspNetCore.Mvc.Testing` (WebApplicationFactory), EF Core InMemory |

## Struktur Solusi

```
BinusMarketplace/
├── src/
│   ├── BinusMarketplace.Api/        # Backend Web API (feature-sliced)
│   └── BinusMarketplace.WebClient/  # Frontend Blazor WASM
├── tests/
│   └── BinusMarketplace.Api.Tests/  # Unit + integration test
├── database/
│   └── BinusMarketplace.sql         # Skrip DDL + seeding
├── docs/
│   ├── ERD.md                       # Entity Relationship Diagram
│   └── EVALUASI_API.md             # Evaluasi profesionalitas API
├── .env.example                     # Template konfigurasi rahasia
└── BinusMarketPlace.slnx            # Solution file
```

Backend memakai arsitektur *feature-sliced*: setiap domain (`Auth`, `Products`, `Profile`,
`Comments`, `Notifications`) berisi `Controllers/`, `DTOs/`, dan `Services/` sendiri; logika lintas
domain ditempatkan di `Common/`, `Data/`, `Infrastructure/`, `Middleware/`, dan `Extensions/`.

## Prasyarat

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) (+ .NET 8 ASP.NET Core runtime)
- SQL Server (LocalDB / Express / Docker) — opsional bila memakai database in-memory untuk test
- (Opsional) `dotnet-ef` untuk mengelola migrasi:
  `dotnet tool install --global dotnet-ef`

## Setup

### 1. Konfigurasi environment

Seluruh nilai rahasia (connection string, JWT, CORS) dibaca dari `.env` yang **tidak** ikut
ter-commit. Salin template lalu sesuaikan nilainya:

```bash
cp .env.example .env
```

Variabel penting:

| Variabel | Keterangan |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Development` untuk pengembangan lokal |
| `ConnectionStrings__DefaultConnection` | Connection string SQL Server |
| `Cors__AllowedOrigins__0` | Origin frontend yang diizinkan (default `http://localhost:5200`) |
| `Jwt__Key` | Kunci penandatanganan JWT (**minimal 32 karakter**) |
| `Jwt__Issuer` / `Jwt__Audience` | Issuer & audience token JWT |
| `Jwt__ExpireMinutes` | Masa berlaku access token dalam menit (default `30`) |
| `Jwt__RefreshTokenDays` | Masa berlaku refresh token dalam hari (default `7`) |

> `__` (double underscore) dipetakan .NET menjadi pemisah `:` pada konfigurasi.

### 2. Menyiapkan database

**Opsi A — Impor skrip SQL (skema + data seed sekaligus):**

```bash
sqlcmd -S localhost,1433 -U sa -P "YOUR_PASSWORD" -i database/BinusMarketplace.sql
```

**Opsi B — Migrasi EF Core (hanya skema, tanpa seed):**

```bash
dotnet ef database update --project src/BinusMarketplace.Api
```

### 3. Menjalankan aplikasi

Jalankan backend dan frontend pada dua terminal terpisah:

```bash
# Terminal 1 — API (http://localhost:5263, Swagger: http://localhost:5263/swagger)
dotnet run --project src/BinusMarketplace.Api

# Terminal 2 — WebClient (http://localhost:5200)
dotnet run --project src/BinusMarketplace.WebClient
```

Buka `http://localhost:5200` pada browser. WebClient membaca alamat API dari
`src/BinusMarketplace.WebClient/wwwroot/appsettings.json` (`Api:BaseUrl`, default
`http://localhost:5263`).

## Akun Seed

Skrip `database/BinusMarketplace.sql` menyediakan 4 akun demo (semua ber-kata sandi
**`Password123`**):

| Username | Nama |
|---|---|
| `steven_alokie25` | Steven |
| `john_doe` | John Doe |
| `alex_b` | Alex B |
| `jane_s` | Jane S |

## Ringkasan Endpoint

Semua rute diberi versi dengan segmen `v1`. Endpoint bertanda **Auth** memerlukan header
`Authorization: Bearer <token>`.

**Auth**
| Metode | Rute | Akses |
|---|---|---|
| POST | `/api/v1/auth/register` | Anonim |
| POST | `/api/v1/auth/login` | Anonim |
| POST | `/api/v1/auth/refresh` | Anonim (body `refreshToken`) |
| POST | `/api/v1/auth/logout` | Anonim (body `refreshToken`) |

**Profile**
| Metode | Rute | Akses |
|---|---|---|
| GET | `/api/v1/profile` | Auth |
| PUT | `/api/v1/profile` | Auth |
| POST | `/api/v1/profile/photo` | Auth (multipart, field `file`) |
| PUT | `/api/v1/profile/password` | Auth |

**Products**
| Metode | Rute | Akses |
|---|---|---|
| GET | `/api/v1/products/marketplace` | Auth |
| GET | `/api/v1/products/mine` | Auth |
| GET | `/api/v1/products/{id}` | Auth |
| POST | `/api/v1/products` | Auth (multipart) |
| PUT | `/api/v1/products/{id}` | Auth (multipart) |
| DELETE | `/api/v1/products/{id}` | Auth |
| PATCH | `/api/v1/products/{id}/sold` | Auth |

**Comments**
| Metode | Rute | Akses |
|---|---|---|
| GET | `/api/v1/products/{productId}/comments` | Anonim |
| POST | `/api/v1/products/{productId}/comments` | Auth |

**Notifications**
| Metode | Rute | Akses |
|---|---|---|
| GET | `/api/v1/notifications` | Auth |
| POST | `/api/v1/notifications/read-all` | Auth |

**Operasional**
| Metode | Rute | Keterangan |
|---|---|---|
| GET | `/health` | Health check (termasuk koneksi database) |

## Testing

Proyek test mencakup unit test (hashing password, `AuthService`, `ProductService`) dan integration
test (alur register → login → buat produk, otorisasi 401, validasi 400, konflik 409) memakai
database in-memory.

```bash
dotnet test
```

## Keamanan & Catatan Implementasi

- Kata sandi di-hash dengan **PBKDF2-SHA256** (100.000 iterasi, salt acak 16-byte per pengguna,
  verifikasi `FixedTimeEquals` anti timing-attack) — lihat `Infrastructure/Security/Pbkdf2PasswordHasher.cs`.
- Rate limiting login manual: 5 kegagalan berturut-turut mengunci akun sementara (HTTP 429).
- Rate limiting global: 100 request/menit per pengguna (atau per IP untuk anonim) via
  `AddRateLimiter` bawaan .NET 8.
- Validasi upload gambar melalui *magic bytes* (PNG/JPG) dan proteksi *path traversal*.
- UTC diterapkan global via EF Core `ValueConverter`.
- Caching daftar & jumlah notifikasi belum dibaca (`IMemoryCache`, TTL 30 detik) yang
  di-invalidasi saat ada komentar baru atau saat ditandai dibaca.

## Integrasi Berkelanjutan (CI)

Workflow [.github/workflows/ci.yml](.github/workflows/ci.yml) menjalankan restore, build, dan
seluruh test pada setiap push/PR ke `master`/`main`.

## Dokumentasi Tambahan

- [ERD.md](docs/ERD.md) — Entity Relationship Diagram & penjelasan relasi.
- [EVALUASI_API.md](docs/EVALUASI_API.md) — evaluasi profesionalitas API dan roadmap perbaikan.
