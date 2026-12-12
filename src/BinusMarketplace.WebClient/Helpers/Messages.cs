namespace BinusMarketplace.WebClient.Helpers;

/// <summary>Semua teks pesan untuk pengguna (menghindari string tersebar).</summary>
public static class Messages
{
    public const string InvalidCredentials = "Username atau password salah";
    public const string TooManyAttempts = "Terlalu banyak percobaan, coba lagi nanti";
    public const string PasswordMismatch = "Kata sandi tidak cocok";
    public const string NewPasswordMismatch = "Sandi baru tidak cocok";
    public const string RegisterSuccess = "Registrasi berhasil!";
    public const string EmptyComment = "Komentar tidak boleh kosong";
    public const string ImageFormat = "Format gambar harus JPG atau PNG";
    public const string UploadConnectionLost = "Koneksi terputus saat mengunggah, silakan coba lagi";
    public const string ConnectionLost = "Koneksi ke server terputus, silakan coba lagi";
    public const string SessionExpired = "Sesi berakhir, silakan login kembali";
    public const string Forbidden = "Anda tidak memiliki akses ke data ini";
    public const string NotFound = "Data tidak ditemukan";
    public const string ServerError = "Terjadi kesalahan pada server";
}
