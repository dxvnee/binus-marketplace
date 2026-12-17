# Binus Marketplace

Aplikasi marketplace jual-beli barang bekas khas lingkungan kampus: pengguna mendaftar, memasang
listing produk (dengan hingga 10 foto), mengomentari produk orang lain, dan menerima notifikasi saat
produknya dikomentari. Dibangun dengan **.NET 8** — backend **ASP.NET Core Web API** dan frontend
**Blazor WebAssembly**.

## Fitur Utama

- **Autentikasi** — registrasi & login; access token JWT (masa berlaku pendek) dipasangkan dengan
  refresh token yang disimpan pada cookie `HttpOnly`. Sesi dipulihkan otomatis (silent refresh) saat
  halaman dimuat ulang.
- **Listing produk** — buat, edit, dan hapus listing; unggah hingga **10 foto** (PNG/JPG, ≤ 5 MB per
  foto); tandai produk sebagai **terjual**.
- **Marketplace** — jelajah produk pengguna lain dengan pencarian nama dan paginasi; halaman
  *My Listings* menampilkan produk milik sendiri beserta status `SOLD`.
- **Komentar (tanya-jawab)** — pengguna dapat bertanya pada produk; penjual dapat membalas pada
  komentarnya.
- **Notifikasi** — lonceng notifikasi berisi jumlah belum dibaca; dibuat otomatis saat produk
  dikomentari, dengan aksi "tandai semua terbaca".
- **Profil** — ubah data profil, unggah foto profil (≤ 2 MB), dan ganti kata sandi.
- **Pengalaman API yang konsisten** — API versioning (`v1`), error berformat *ProblemDetails*
  (RFC 7807) dengan `traceId`, rate limiting, health check, dan dokumentasi Swagger.
- **Keamanan berlapis** — PBKDF2 untuk kata sandi, kebijakan kekuatan kata sandi, kunci akun
  sementara setelah beberapa kali gagal login, CORS dibatasi, dan *Content Security Policy* pada
  frontend.

## Teknologi

| Lapisan | Teknologi |
|---|---|
| Backend | ASP.NET Core 8 Web API, EF Core 8 (SQL Server), JWT Bearer, API Versioning (`Asp.Versioning`), rate limiting bawaan .NET 8, Swagger/OpenAPI (`Swashbuckle`), Serilog, `DotNetEnv` |
| Frontend | Blazor WebAssembly (.NET 8), `Microsoft.AspNetCore.Components.Authorization` |
| Kontrak bersama | Proyek `BinusMarketplace.Shared` (DTO + konstanta) yang direferensikan API & WebClient |
| Database | SQL Server (skrip DDL + seeding tersedia di `database/`) |
| Testing | xUnit, `Microsoft.AspNetCore.Mvc.Testing` (`WebApplicationFactory`), EF Core InMemory |

## Struktur Solusi

```
BinusMarketplace/
├── src/
│   ├── BinusMarketplace.Api/        # Backend Web API (feature-sliced)
│   ├── BinusMarketplace.Shared/     # Kontrak/DTO & konstanta bersama (sumber kebenaran tunggal)
│   └── BinusMarketplace.WebClient/  # Frontend Blazor WASM
├── tests/
│   └── BinusMarketplace.Api.Tests/  # Unit + integration test
├── database/
│   └── BinusMarketplace.sql         # Skrip DDL + seeding
├── docs/
│   └── ERD.md                       # Entity Relationship Diagram
├── .env.example                     # Template konfigurasi rahasia
├── .gitignore
└── BinusMarketPlace.slnx            # Solution file
```

Backend memakai arsitektur *feature-sliced*: setiap domain (`Auth`, `Products`, `Profile`,
`Comments`, `Notifications`) berisi `Controllers/`, `DTOs/`, dan `Services/` sendiri; logika lintas
domain ditempatkan di `Common/`, `Data/`, `Infrastructure/`, `Middleware/`, dan `Extensions/`.

Proyek **`BinusMarketplace.Shared`** menjadi satu-satunya sumber kebenaran untuk kontrak yang dipakai
bersama API dan WebClient: DTO/record (`AuthResponse`, `ProductDetailDto`, `PagedResult<T>`, dan
lainnya), request ber-`DataAnnotations`, serta seluruh konstanta aturan bisnis (`AppConstants`). API
dan WebClient sama-sama mereferensikan proyek ini, sehingga penyalinan manual DTO — penyebab drift
antara kedua layanan — tidak lagi diperlukan.

## Prasyarat

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) (+ .NET 8 ASP.NET Core runtime)
- SQL Server (LocalDB / Express / Docker) — opsional bila hanya menjalankan test dengan database
  in-memory
- (Opsional) `dotnet-ef` untuk mengelola migrasi: `dotnet tool install --global dotnet-ef`

## Setup

### 1. Konfigurasi environment

Nilai rahasia (connection string, JWT, CORS) dibaca dari file `.env` di root repo yang **tidak**
ikut ter-commit. Salin template lalu sesuaikan nilainya:

```bash
cp .env.example .env
```

Variabel yang dikenali:

| Variabel | Keterangan |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Development` untuk pengembangan lokal (mengaktifkan Swagger) |
| `ConnectionStrings__DefaultConnection` | Connection string SQL Server |
| `Cors__AllowedOrigins__0` | Origin frontend yang diizinkan (default `http://localhost:5200`) |
| `Jwt__Key` | Kunci penandatanganan JWT (**minimal 32 karakter**) |
| `Jwt__Issuer` / `Jwt__Audience` | Issuer & audience token JWT |
| `Jwt__ExpireMinutes` | Masa berlaku access token dalam menit (default `30`) |
| `Jwt__RefreshTokenDays` | Masa berlaku refresh token dalam hari (default `7`) |

> `__` (double underscore) dipetakan .NET menjadi pemisah `:` pada konfigurasi.
> API mencari `.env` dengan menelusuri direktori kerja ke atas hingga beberapa tingkat, sehingga file
> di root repo tetap terbaca saat menjalankan `dotnet run`.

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
`http://localhost:5263`). Dapat dijalankan lewat profil `https` yang juga mengekspos
`https://localhost:7264`.

## Akun Seed

Skrip `database/BinusMarketplace.sql` menyediakan 4 akun demo (semua ber-kata sandi
**`Password123`**):

| Username | Nama |
|---|---|
| `steven_alokie25` | Steven |
| `john_doe` | John Doe |
| `alex_b` | Alex B |
| `jane_s` | Jane S |

## Panduan Penggunaan

Halaman utama aplikasi web (Blazor) dan rutenya:

| Rute | Halaman | Akses |
|---|---|---|
| `/` | Beranda — jelajah marketplace (pencarian + paginasi) | Perlu login |
| `/login` | Masuk | Anonim |
| `/register` | Daftar akun baru | Anonim |
| `/products/{id}` | Detail produk + komentar | Perlu login |
| `/products/{id}/edit` | Edit produk | Perlu login (pemilik) |
| `/listings/new` | Buat listing baru | Perlu login |
| `/profile` | Profil & pengaturan akun | Perlu login |

Alur umum: **daftar** → **masuk** → jelajah **Beranda** → buka **Detail produk** untuk bertanya lewat
komentar → **Buat listing** dari menu → pantau produk Anda di *My Listings* (tandai **SOLD** bila
terjual). Penjual menerima **notifikasi** di lonceng setiap kali produknya dikomentari.

## Ringkasan Endpoint

Semua rute diberi versi dengan segmen `v1`. Endpoint bertanda **Auth** memerlukan header
`Authorization: Bearer <token>`.

**Auth**
| Metode | Rute | Akses |
|---|---|---|
| POST | `/api/v1/auth/register` | Anonim |
| POST | `/api/v1/auth/login` | Anonim (menulis cookie `bm_refresh`) |
| POST | `/api/v1/auth/refresh` | Anonim (membaca cookie `bm_refresh`) |
| POST | `/api/v1/auth/logout` | Anonim (mencabut cookie `bm_refresh`) |

> Refresh token **tidak** dikirim di body respons maupun diminta di body request. Ia disimpan pada
> cookie `HttpOnly` + `Secure` bernama `bm_refresh` (path `/api/v1/auth`), sehingga tidak dapat
> diakses lewat JavaScript di browser.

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
| GET | `/api/v1/products/marketplace` | Auth (query: `search`, `page`, `pageSize`) |
| GET | `/api/v1/products/mine` | Auth (query: `search`, `page`, `pageSize`) |
| GET | `/api/v1/products/{id}` | Auth |
| POST | `/api/v1/products` | Auth (multipart, field `Images`) |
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

## Contoh Penggunaan API

```bash
BASE=http://localhost:5263

# 1) Daftar akun
curl -s -X POST $BASE/api/v1/auth/register -H "Content-Type: application/json" -d '{
  "username":"budi","firstName":"Budi","lastName":"Santoso",
  "password":"Rahasia123","confirmPassword":"Rahasia123",
  "birthDate":"2000-01-01","gender":"Male",
  "phoneNumber":"081200000000","address":"Jl. Contoh No. 1"
}'

# 2) Login (simpan cookie refresh ke cookies.txt)
curl -s -c cookies.txt -X POST $BASE/api/v1/auth/login \
  -H "Content-Type: application/json" -d '{"username":"budi","password":"Rahasia123"}'
# → body berisi access token: {"token":"...","expiresAt":"...","userId":...,"username":"budi",...}

# 3) Akses endpoint terproteksi dengan Bearer token
curl -s $BASE/api/v1/products/marketplace -H "Authorization: Bearer <token>"

# 4) Refresh access token memakai cookie (tanpa body)
curl -s -b cookies.txt -c cookies.txt -X POST $BASE/api/v1/auth/refresh

# 5) Logout (mencabut cookie refresh)
curl -s -b cookies.txt -X POST $BASE/api/v1/auth/logout
```

## Testing

Proyek test mencakup unit test (hashing password, `AuthService`, `ProductService`) dan integration
test memakai database in-memory:

- **Alur utama** (`AuthAndProductFlowTests`): register → login → buat produk, otorisasi 401,
  validasi 400, konflik 409.
- **Alur keamanan cookie refresh** (`RefreshCookieFlowTests`): login menulis cookie `bm_refresh`
  ber-atribut `HttpOnly` tanpa menyertakan refresh token di body, `POST /auth/refresh` dengan cookie
  mengembalikan token baru sekaligus merotasi cookie, `POST /auth/refresh` tanpa cookie ditolak 401,
  logout menghapus cookie, dan cookie lama tidak dapat dipakai lagi setelah logout.

```bash
dotnet test
```

## Keamanan & Catatan Implementasi

- Kata sandi di-hash dengan **PBKDF2-SHA256** (100.000 iterasi, salt acak 16-byte per pengguna,
  verifikasi `FixedTimeEquals` anti timing-attack) — lihat `Infrastructure/Security/Pbkdf2PasswordHasher.cs`.
- **Kebijakan kata sandi**: 8–128 karakter serta harus memuat huruf dan angka (`Common/PasswordPolicy.cs`).
- **Penguncian akun**: 5 kali login gagal berturut-turut mengunci akun sementara (5 menit) dan
  mengembalikan HTTP 429.
- **Refresh token berbasis cookie `HttpOnly` + `Secure`** (`bm_refresh`, `SameSite`, path terbatas
  ke `/api/v1/auth`). Token tidak lagi dikembalikan di body respons sehingga tidak dapat dibaca
  skrip klien (mitigasi XSS). Token dirotasi setiap kali refresh dan dicabut saat logout (hash
  disimpan pada tabel `RefreshTokens`).
- **WebClient tidak menyimpan token di `localStorage`.** Access token hanya berada di memori
  (`AuthSession`); saat halaman dimuat ulang sesi dipulihkan secara senyap lewat cookie refresh
  (`CookieSessionRefresher` → `POST /auth/refresh`).
- **Content Security Policy** ketat diterapkan sebagai meta tag di
  `src/BinusMarketplace.WebClient/wwwroot/index.html` untuk membatasi sumber skrip, koneksi, dan
  gambar (`object-src 'none'`, `base-uri 'self'`, dll.).
- **Rate limiting** global 100 request/menit per pengguna (atau per IP untuk anonim) via
  `AddRateLimiter` bawaan .NET 8; respons 429 memakai format error yang sama.
- **Error terpusat** berformat *ProblemDetails* (RFC 7807) yang menyertakan `traceId`, ditangani oleh
  `Middleware/ExceptionHandlingMiddleware.cs`.
- Validasi upload gambar melalui *magic bytes* (PNG/JPG) dan proteksi *path traversal*.
- UTC diterapkan global via EF Core `ValueConverter`.
- Caching daftar & jumlah notifikasi belum dibaca (`IMemoryCache`, TTL 30 detik) yang di-invalidasi
  saat ada komentar baru atau saat ditandai dibaca.
- Error pada WebClient selalu dicatat via `ILogger` (tidak ada blok `catch` kosong) dan disampaikan
  ke pengguna melalui pesan/toast sesuai konteks.

## Integrasi Berkelanjutan (CI)

Workflow [.github/workflows/ci.yml](.github/workflows/ci.yml) menjalankan restore, build (API + test
dan WebClient), serta seluruh test pada setiap push/PR ke `master`/`main`.

## Kontribusi

1. Buat branch fitur dari `master`/`main`.
2. Pastikan build bersih dan seluruh test lulus sebelum mengajukan perubahan:
   ```bash
   dotnet build BinusMarketPlace.slnx
   dotnet test BinusMarketPlace.slnx
   ```
3. Buka Pull Request dengan deskripsi perubahan yang jelas.

## Dokumentasi Tambahan

- [ERD.md](docs/ERD.md) — Entity Relationship Diagram & penjelasan relasi antar tabel.
