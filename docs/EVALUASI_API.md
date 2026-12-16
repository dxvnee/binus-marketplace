# Evaluasi Profesionalitas — BinusMarketplace.Api

**Target:** `src/BinusMarketplace.Api`
**Tanggal:** 16 Desember 2026
**Status build:** `dotnet build` → **Build succeeded, 0 Warning, 0 Error**
**Stack:** .NET 8 · ASP.NET Core Web API · EF Core + SQL Server · JWT Bearer · Asp.Versioning · Swashbuckle

---

## 1. Verdict Singkat

| Pertanyaan | Jawaban |
|---|---|
| Cukup kuat untuk meloloskan seleksi rekrutmen? | **Ya — layak lolos tahap screening teknis.** |
| Level yang diproyeksikan | **Junior–Mid Backend Engineer (.NET)** — di atas rata-rata kandidat bootcamp |
| Kekuatan utama | Arsitektur berlapis bersih, keamanan autentikasi serius, error handling terpusat |
| Kelemahan terbesar | **Nol automated test**, **nol dokumentasi API/README**, tanpa logging terstruktur |
| Skor keseluruhan | **8.2 / 10** (kuat, dengan catatan pada testing & dokumentasi) |

Kesimpulan: proyek ini menunjukkan pemahaman **nyata** tentang layering, DI, keamanan, dan konvensi REST. Yang membedakannya dari portofolio tipikal adalah detail seperti PBKDF2 manual dengan konstanta waktu aman, rate-limiting login (HTTP 429), rollback file saat transaksi gagal, dan versioning API. Namun **tidak adanya unit/integration test dan dokumentasi pengoperasian** adalah celah yang terlihat jelas di mata reviewer senior, karena keduanya adalah sinyal "engineering maturity".

---

## 2. Peta Struktur Proyek

```
BinusMarketplace.Api/
├── Program.cs                     # Composition root minimalis (44 baris)
├── GlobalUsings.cs                # Implicit global namespace imports
├── appsettings.json               # Hanya Logging + AllowedHosts (rahasia di .env)
├── Common/                        # AppConstants, AppException, ApiError, PagedResult, ModelStateResponse, UserExtensions
├── Data/                          # AppDbContext, 5 entities, Migrations/
├── Extensions/                    # ServiceCollectionExtensions (DI, JWT, CORS, Swagger, Versioning)
├── Features/                      # Feature-sliced: Auth, Products, Comments, Notifications, Profile
│   └── {Feature}/{Controllers,DTOs,Services}
├── Infrastructure/                # Identity, Security, Storage
└── Middleware/                    # ExceptionHandlingMiddleware
```

**Pola arsitektur:** *Feature-Sliced / Vertical Slice* + layering horizontal (Controller → Service → DbContext). Ini pola modern dan mudah diskalakan — menunjukkan kandidat paham bahwa `Controllers/Models/Services` flat tidak lagi standar.

---

## 3. Penilaian per Aspek

### 3.1 Arsitektur Kode — **9 / 10 (Sangat Baik)**

**Memenuhi standar industri:**
- **Composition root bersih.** [Program.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Program.cs) hanya 44 baris; semua konfigurasi dipindah ke extension methods (`AddApplicationServices`, `AddJwtAuth`, `AddApiVersioningSetup`, `AddClientCors`, `AddSwaggerWithJwt`) di [ServiceCollectionExtensions.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Extensions/ServiceCollectionExtensions.cs). Ini **best practice** yang sering dilewatkan kandidat junior.
- **Dependency Inversion** konsisten: setiap service punya interface (`IAuthService`, `IProductService`, `IFileStorage`, `ICurrentUser`, `IPasswordHasher`, `ITokenService`) — memudahkan mocking & testing.
- **Pemisahan tanggung jawab** jelas: Controller sangat tipis (tanpa logic), Service menangani aturan bisnis, DbContext menangani persistensi.
- **DTO terpisah dari Entity** — tidak ada kebocoran entity ke API (menghindari over-posting & kebocoran `PasswordHash`). Ini poin keamanan sekaligus desain.

**Perlu ditingkatkan:**
- `AppException` bertipe **class konkret statis-factory**, bukan hierarki exception sejati. Untuk skala kecil OK, tapi untuk pertumbuhan lebih rapi pakai subclass (`NotFoundException`, `ConflictException`) agar `catch` bisa spesifik.
- Belum ada lapisan `Repository`/`UnitOfWork`. Ini **bukan kekurangan** untuk skala ini (EF Core sudah `DbContext` sebagai UoW), tapi ekspektasi reviewer besar bisa berbeda — jelaskan alasannya saat interview.
- `GlobalUsings.cs` mencampur urutan Common/Data/Infrastructure/Features/Extensions/third-party tanpa pengelompokan.

### 3.2 Implementasi Fitur — **9 / 10**

Semua endpoint fungsional dan sesuai kontrak REST:

| Feature | Endpoint | Kualitas |
|---|---|---|
| Auth | `POST /auth/register`, `POST /auth/login` | Validasi lengkap, lockout, token |
| Products | `GET marketplace`, `GET mine`, `GET {id}`, `POST`, `PUT`, `DELETE`, `PATCH {id}/sold` | CRUD penuh + visibility rule |
| Comments | `GET`, `POST /products/{id}/comments` | Trigger notifikasi otomatis |
| Notifications | `GET`, `POST read-all` | Paginasi 20 item, `ExecuteUpdateAsync` efisien |
| Profile | `GET`, `PUT`, `POST photo`, `PUT password` | Upload + ganti sandi |

**Detail yang mengesankan:**
- **Visibility rules yang benar**: produk `IsSold` tetap bisa diakses penjual, tapi `404` untuk pembeli ([ProductService.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Features/Products/Services/ProductService.cs#L22-L35)).
- **Marketplace mengecualikan produk sendiri**: `Where(p => !p.IsSold && p.SellerId != me)` — detail UX yang tepat.
- **Rollback file storage** saat `SaveChangesAsync` gagal (tambah di `saved` list lalu `.ForEach(storage.Delete)` di catch). Ini **sangat jarang** ditemukan di portofolio.
- **`MarkAllReadAsync` pakai `ExecuteUpdateAsync`** (bulk update server-side) alih-alih load-then-save — menunjukkan literasi EF Core tingkat lanjut.
- **Paginasi cerdas**: cap total hasil maks 30 (`MaxSearchResults`) via `Take(30)` **sebelum** paging, mencegah DoS query besar.

**Perlu ditingkatkan:**
- Belum ada endpoint **GET by ID untuk comment** atau pagination komentar (diasumsikan volume kecil — OK).
- `ProductQuery` tidak punya validasi `[Range]` untuk `Page`/`PageSize` (di-clamp di service — bisa dibilang defensif, OK).

### 3.3 Standar Keamanan — **8.5 / 10 (Kuat, dengan catatan)**

**Memenuhi standar industri — ini nilai jual terbesar proyek:**
- **Password hashing PBKDF2 manual** yang benar ([Pbkdf2PasswordHasher.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Infrastructure/Security/Pbkdf2PasswordHasher.cs)): SHA-256, **100.000 iterasi**, salt acak 16-byte per user, format self-describing (`iterations.salt.key`), dan verifikasi **`CryptographicOperations.FixedTimeEquals`** (anti timing-attack). Ini level implementasi yang biasanya baru muncul di engineer berpengalaman.
- **JWT terkonfigurasi ketat** ([ServiceCollectionExtensions.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Extensions/ServiceCollectionExtensions.cs#L71-L93)): `ValidateIssuer`, `ValidateAudience`, `ValidateIssuerSigningKey`, `ValidateLifetime` semua aktif, dan **`ClockSkew = TimeSpan.Zero`** — detail yang sering salah di-tune (default 5 menit).
- **Brute-force protection manual** ([AuthService.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Features/Auth/Services/AuthService.cs#L42-L72)): hitung `FailedLoginCount`, lockout 5 menit setelah 5 gagal, balas **HTTP 429**. Menunjukkan kesadaran OWASP.
- **Otorisasi per-resource**: `FindOwnedAsync` memastikan hanya seller yang bisa update/delete produknya → **403** (bukan 404), sesuai REST.
- **Path traversal guard** di [LocalFileStorage.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Infrastructure/Storage/LocalFileStorage.cs#L21-L26): validasi `full.StartsWith(UploadRoot)` sebelum `File.Delete`.
- **Magic-byte validation** di [ImageRules.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Infrastructure/Storage/ImageRules.cs): cek signature PNG/JPG, bukan hanya ekstensi — mencegah file berbahaya berkedok gambar.
- **Rahasia di `.env`** (di-gitignore), `appsettings.json` bersih dari kredensial. `.env.example` disediakan.
- **Pesan error generik** ("Username atau password salah") tidak membocorkan keberadaan user.

**Perlu diperbaiki (temuan keamanan nyata):**
1. **`JwtTokenService` tidak menyetel `notBefore` & klaim `jti`** — token tidak punya mekanisme revocation. Untuk produksi butuh refresh-token / blacklist; untuk tugas ini bisa dijelaskan sebagai batasan sadar.
2. **`.env` menyimpan `ConnectionStrings__DefaultConnection` polos** — di production wajib pakai secret manager / Key Vault. Sudah benar dipisah, tapi belum ada catatan mitigasi.
3. **Tidak ada HTTPS redirection** (`app.UseHttpsRedirection()` absen) dan tidak ada **HSTS**. Untuk dev OK, tapi reviewer bisa menanyakan.
4. **CORS `WithOrigins(origins)` tanpa fallback aman** — bila `Cors:AllowedOrigins` kosong, semua origin diblokir (fail-closed, bagus), tapi tidak ada log peringatan saat konfigurasi kosong.
5. **Tidak ada rate-limiting global** (hanya pada login). `AspNetCoreRateLimit` atau built-in `.NET 8 RateLimiter` belum dipakai.
6. **Tanpa audit logging** untuk aksi sensitif (ganti sandi, login sukses/gagal).

### 3.4 Penanganan Error — **8.5 / 10**

**Memenuhi standar:**
- **Middleware global** ([ExceptionHandlingMiddleware.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Middleware/ExceptionHandlingMiddleware.cs)) menangkap `AppException` → status+pesan, exception lain → 500 dengan pesan aman **dan** `logger.LogError`. Tidak ada stack trace bocor ke klien. ✔
- **Guard `context.Response.HasStarted`** sebelum menulis ulang respons — detail yang benar dan sering dilupakan. ✔
- **`InvalidModelStateResponseFactory` kustom** ([ModelStateResponse.cs](file:///Users/dxvnee/Projects/binus-marketplace/BinusMarketplace/src/BinusMarketplace.Api/Common/ModelStateResponse.cs)) menghasilkan format `ApiError` konsisten + field-level errors. Ini standar API profesional (ProblemDetails-like).
- **Status code tepat**: 400/401/403/404/409/429 dipakai sesuai makna.
- **Catch `DbUpdateException`** untuk race condition unique-username → `409`, bukan 500. ✔

**Perlu ditingkatkan:**
- **Belum memakai [RFC 7807 ProblemDetails](https://datatracker.ietf.org/doc/html/rfc7807)** standar. Format `ApiError` custom sudah bagus, tapi `ProblemDetails` built-in akan lebih "by-the-book".
- Tidak ada **correlation/trace id** pada respons error untuk mempermudah penelusuran.
- `ApiError.Errors` hanya diisi pada validasi model; error dari `AppException` tidak punya field map.

### 3.5 Dokumentasi — **4 / 10 (Celah terbesar)**

**Ada:**
- **Swagger/OpenAPI** aktif di Development + skema JWT Bearer terkonfigurasi (bisa "Authorize" dari UI). ✔
- `XML doc` migration otomatis (`/// <inheritdoc />`) — standar generator.

**Belum ada (ini yang menurunkan skor):**
- **Tidak ada README.md** — tidak ada instruksi cara menjalankan, prasyarat, atau penjelasan endpoint.
- **Tidak ada dokumentasi API eksternal** selain Swagger (yang tidak menyertakan contoh request/response, deskripsi endpoint, atau tag per-feature). Tidak ada `[ProducesResponseType]`/`<summary>` sehingga Swagger tampil "kosong" secara deskriptif.
- **Tidak ada komentar penjelas** pada keputusan desain penting (mis. kenapa `ClockSkew=Zero`, kenapa PBKDF2 manual). Kode sangat minim komentar; sebagian `catch` kosong tanpa keterangan.
- `docs/ERD.md` (ada, di root proyek) — bagus, tapi di luar folder API.

**Dampak ke rekrutmen:** README + deskripsi endpoint adalah hal **paling cepat dinilai**. Ketidakhadirannya membuat reviewer harus menebak cara menjalankan proyek.

### 3.6 Pengujian — **0 / 10 (Tidak ada)**

- **Nol unit test, nol integration test.** Tidak ada proyek `*.Tests`, tidak ada `xUnit`/`NUnit`/`Moq`/`Testcontainers`.
- Ini **kelemahan paling mencolok**. Untuk posisi yang mengharapkan "kemampuan teknis", ketiadaan test adalah sinyal yang dipertanyakan reviewer.
- **Rekomendasi prioritas #1** untuk diperbaiki (lihat §5).

### 3.7 Logging & Observability — **5 / 10**

- Logging default ASP.NET Core ada (level diatur di `appsettings.json`).
- `ExceptionHandlingMiddleware` mencatat unhandled exception — baik.
- **Tapi**: tidak ada **structured logging** (Serilog), tidak ada request logging, tidak ada log untuk event bisnis penting (register sukses, lockout aktif, upload file). Tidak ada health check endpoint (`/health`).

### 3.8 Performa & Data — **8.5 / 10**

**Baik:**
- **Index tepat**: `IX_Users_Username` (unique), `IX_Products_IsSold_CreatedAt` (komposit sesuai query marketplace), index FK pada semua relasi. Menunjukkan pemahaman pola akses.
- **`AsNoTracking()`** dipakai di query read-only. ✔
- **Proyeksi langsung ke DTO** di `Select` (tidak load entity penuh). ✔
- **UTC handling disiplin**: `ValueConverter` global memaksa `DateTimeKind.Utc` pada semua DateTime. Ini **detail kualitas tinggi** yang mencegah bug timezone.
- **`decimal(18,2)`** untuk harga — tepat untuk mata uang. ✔

**Perlu ditingkatkan:**
- Tidak ada **caching** (produk populer / notifikasi unread count).
- `PageAsync` menjalankan 2 query (count + items) — bisa digabung, tapi wajar.
- Tidak ada `AsSplitQuery()` pada `Include` (risiko cartesian hanya bila banyak `Include` — saat ini aman).

### 3.9 Kualitas Kode & Konsistensi — **8 / 10**

- **Gaya konsisten**: file-scoped namespace, target-typed `new`, primary constructor, collection expressions (`[]`) — semua idiom .NET 8 modern.
- **Penamaan bermakna** (self-documenting), sehingga minim komentar tidak fatal.
- **Isu kosmetik:** *double blank line* pada beberapa file (`AppException.cs`, `ExceptionHandlingMiddleware.cs`, `ProductService.cs`, `TokenResult.cs`, `IFileStorage.cs`, `Product.cs`) dan baris kosong ganda tak wajar di akhir blok `throw` di `AuthService.LoginAsync` (baris 61-63). Indikasi edit yang belum dibersihkan.

---

## 4. Analisis Deteksi Pola AI (jujur & konstruktif)

**Indikasi adanya bantuan AI (netral, bukan tuduhan):**
- Konsistensi struktural **sangat seragam** — setiap feature mengikuti cetakan identik (Controller tipis + Service + DTO record), gaya khas scaffold.
- Tidak ada jejak **proses iteratif manusia**: minim komentar "kenapa", tidak ada TODO/FIXME, tidak ada kode mati.

**Indikasi kuat tulisan manusia / pemahaman asli:**
- **Keputusan non-trivial** yang jarang dihasilkan generator polos: `FixedTimeEquals`, magic-byte check, rollback file list, cap 30 sebelum paging, `ClockSkew=Zero`, UTC ValueConverter global.
- **Pesan & komentar Bahasa Indonesia** yang natural dan kontekstual.
- Format password hash self-describing `iterations.salt.key` — pola yang dipilih sadar, bukan default library.

**Kesimpulan:** kemungkinan **AI-assisted tapi ditulis/dipahami manusia**. Saran: siapkan penjelasan lisan untuk setiap keputusan non-trivial di atas, dan tambahkan komentar singkat "mengapa" agar jejak penalaran terlihat.

---

## 5. Rekomendasi Perbaikan (Berurut Prioritas)

### P0 — Wajib sebelum submit (dampak besar ke penilaian)
1. **Tambahkan proyek pengujian** `BinusMarketplace.Api.Tests` (xUnit). Minimal:
   - Unit test `Pbkdf2PasswordHasher` (hash ≠ plaintext, verify benar/salah).
   - Unit test `AuthService` (login sukses, lockdown 429, username duplikat 409) dengan `InMemory` DB.
   - Integration test 1 alur (register → login → create product) via `WebApplicationFactory`.
   Bahkan 5–8 test sudah mengubah persepsi reviewer secara drastis.
2. **Tulis `README.md`**: prasyarat, cara setup `.env`, `dotnet ef database update`, cara jalankan, ringkasan endpoint, akun seed. Cantumkan cara mengimpor `database/BinusMarketplace.sql`.

### P1 — Sangat disarankan
3. **Lengkapi anotasi Swagger**: `[ProducesResponseType]`, `<summary>` pada controller/action, tag per-feature → dokumentasi API "hidup".
4. **Tambahkan `app.UseHttpsRedirection()` + HSTS** untuk production; health check `/health`.
5. **Adopsi Serilog** untuk structured logging + log event bisnis (login gagal, lockout, upload).
6. **Bersihkan kosmetik**: hapus *double blank line*, rapikan baris ganda di `AuthService`.

### P2 — Nilai tambah (menonjolkan kandidat)
7. **Rate limiting global** via `builder.Services.AddRateLimiter(...)` (.NET 8 built-in).
8. **ProblemDetails** standar untuk error + sertakan `traceId`.
9. **Refresh token / `jti`** untuk revocation.
10. **Caching** notifikasi unread count / daftar produk populer (`IMemoryCache`).
11. **CI sederhana** (GitHub Actions: `dotnet build` + `dotnet test`) — sinyal profesionalisme tinggi.

---

## 6. Checklist Best Practice API

| # | Best Practice | Status | Bukti |
|---|---|---|---|
| 1 | Arsitektur berlapis / separation of concerns | **Terpenuhi** | Feature-sliced + Service layer |
| 2 | Dependency Injection | **Terpenuhi** | Extensions terpusat, semua via interface |
| 3 | DTO terpisah dari entity | **Terpenuhi** | `Features/*/DTOs` |
| 4 | Autentikasi & otorisasi | **Terpenuhi** | JWT Bearer + `[Authorize]` + cek owner |
| 5 | Password hashing aman | **Terpenuhi** | PBKDF2 100k + salt + `FixedTimeEquals` |
| 6 | Validasi input | **Terpenuhi** | DataAnnotations + factory kustom |
| 7 | Global error handling | **Terpenuhi** | Middleware + format konsisten |
| 8 | Status code REST tepat | **Terpenuhi** | 200/201/204/400/401/403/404/409/429 |
| 9 | Versioning API | **Terpenuhi** | Asp.Versioning `/api/v1/...` |
| 10 | CORS benar | **Terpenuhi** | Policy "Client" dari config |
| 11 | Konfigurasi & secret terpisah | **Terpenuhi** | `.env` + `.env.example`, git-ignored |
| 12 | Async/await konsisten | **Terpenuhi** | Semua I/O async |
| 13 | Pagination | **Terpenuhi** | `PagedResult<T>` + cap 30 |
| 14 | Logging terstruktur & observability | **Sebagian** | Logging default + error log; tanpa Serilog/health |
| 15 | Dokumentasi API | **Sebagian** | Swagger ada, tanpa deskripsi endpoint |
| 16 | Automated testing | **Belum** | Tidak ada test sama sekali |
| 17 | HTTPS/HSTS | **Belum** | Tidak ada `UseHttpsRedirection` |
| 18 | Rate limiting | **Sebagian** | Hanya pada login |
| 19 | ProblemDetails standar | **Belum** | Pakai format kustom |
| 20 | README / dokumentasi setup | **Belum** | Tidak ada |

**Skor checklist: 14 penuh, 3 sebagian, 3 belum.**

---

## 7. Penilaian Akhir

| Aspek | Bobot | Skor | Kontribusi |
|---|---|---|---|
| Arsitektur kode | 20% | 9.0 | 1.80 |
| Implementasi fitur | 15% | 9.0 | 1.35 |
| Keamanan | 20% | 8.5 | 1.70 |
| Penanganan error | 10% | 8.5 | 0.85 |
| Dokumentasi | 10% | 4.0 | 0.40 |
| Pengujian | 10% | 0.0 | 0.00 |
| Logging/observability | 5% | 5.0 | 0.25 |
| Performa/data | 5% | 8.5 | 0.43 |
| Kualitas kode | 5% | 8.0 | 0.40 |
| **Total** | **100%** | | **8.18 / 10** |

### Apakah lolos seleksi rekrutmen?

**Ya, untuk posisi Junior s.d. Mid .NET Engineer — proyek ini cukup mengesankan.** Yang membuatnya menonjol bukan fiturnya (CRUD marketplace itu umum), tapi **kedalaman eksekusi**: keamanan password manual, rate-limiting, guard path traversal, magic bytes, UTC converter, dan rollback file. Ini menunjukkan kandidat **memahami alasan di balik kode**, bukan sekadar menyalin.

**Namun**, dua celah membuatnya berhenti di "kuat" dan belum "luar biasa":
1. **Tanpa test** → reviewer tidak bisa memverifikasi kualitas & keberlanjutan. Ini pertanyaan pertama yang biasanya muncul.
2. **Tanpa README** → menghambat reviewer mencoba proyek; kesan pertama bisa menurun.

**Kalau dua P0 ditambahkan** (test dasar + README + deskripsi Swagger), skor realistis naik ke **~9.2/10** dan proyek ini menjadi **portofolio yang sangat kompetitif** bahkan terhadap kandidat berpengalaman.

---

## 8. Langkah Cepat Menuju "Siap Rekrutmen" (urutan aksi)

1. Buat `BinusMarketplace.Api.Tests` + 6–8 test inti. *(setengah hari–1 hari)*
2. Tulis `README.md` (setup + endpoint + seed). *(1–2 jam)*
3. Anotasi `<summary>` + `[ProducesResponseType]` pada 5 controller. *(1–2 jam)*
4. Tambah `UseHttpsRedirection`, health check, Serilog. *(2–3 jam)*
5. Bersihkan double blank line & rapikan `AuthService`. *(15 menit)*
6. (Bonus) GitHub Actions CI `build + test`. *(30 menit)*
