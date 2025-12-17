using MySqlConnector;

namespace tugas4pvl.Services;

public class DatabaseService
{
    private readonly string _connectionString;

    public DatabaseService()
    {
        // Konfigurasi koneksi ke MySQL XAMPP
        // Sesuaikan dengan konfigurasi XAMPP Anda
        _connectionString = "Server=localhost;Port=3306;Database=db_akademik;User=root;Password=;";
        
        // Auto-initialize database saat service dibuat
        _ = InitializeDatabaseAsync();
    }

    public MySqlConnection GetConnection()
    {
        return new MySqlConnection(_connectionString);
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            using var connection = GetConnection();
            await connection.OpenAsync();
            return true;
        }
        catch
        {
            return false;
        }
    }

    // Method untuk membuat database dan tabel jika belum ada
    public async Task InitializeDatabaseAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("Starting database initialization...");
            
            // Koneksi tanpa database untuk membuat database
            var connectionStringWithoutDb = "Server=localhost;Port=3306;User=root;Password=;AllowUserVariables=True;";
            
            using var connection = new MySqlConnection(connectionStringWithoutDb);
            await connection.OpenAsync();
            System.Diagnostics.Debug.WriteLine("Connected to MySQL server");

            // Buat database jika belum ada
            var createDbCommand = connection.CreateCommand();
            createDbCommand.CommandText = "CREATE DATABASE IF NOT EXISTS db_akademik CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci";
            await createDbCommand.ExecuteNonQueryAsync();
            System.Diagnostics.Debug.WriteLine("Database db_akademik created/verified");

            // Gunakan database
            var useDbCommand = connection.CreateCommand();
            useDbCommand.CommandText = "USE db_akademik";
            await useDbCommand.ExecuteNonQueryAsync();
            System.Diagnostics.Debug.WriteLine("Using database db_akademik");

            // Buat tabel mahasiswa jika belum ada
            var createTableMahasiswaCommand = connection.CreateCommand();
            createTableMahasiswaCommand.CommandText = @"
                CREATE TABLE IF NOT EXISTS mahasiswa (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    NIM VARCHAR(20) NOT NULL UNIQUE,
                    NamaDepan VARCHAR(50) NOT NULL,
                    NamaBelakang VARCHAR(50) NOT NULL,
                    Angkatan INT NOT NULL,
                    Semester INT NOT NULL,
                    INDEX idx_nim (NIM),
                    INDEX idx_angkatan (Angkatan)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci";
            await createTableMahasiswaCommand.ExecuteNonQueryAsync();
            System.Diagnostics.Debug.WriteLine("Table mahasiswa created/verified successfully!");

            // Buat tabel kelas jika belum ada
            var createTableKelasCommand = connection.CreateCommand();
            createTableKelasCommand.CommandText = @"
                CREATE TABLE IF NOT EXISTS kelas (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    KodeMataKuliah VARCHAR(20) NOT NULL,
                    KodeDosen VARCHAR(20) NOT NULL,
                    Hari VARCHAR(20) NOT NULL,
                    Jam VARCHAR(20) NOT NULL,
                    RuangKelas VARCHAR(20) NOT NULL,
                    INDEX idx_matkul (KodeMataKuliah),
                    INDEX idx_dosen (KodeDosen)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci";
            await createTableKelasCommand.ExecuteNonQueryAsync();
            System.Diagnostics.Debug.WriteLine("Table kelas created/verified successfully!");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error initializing database: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            throw new Exception($"Gagal inisialisasi database: {ex.Message}\n\nPastikan MySQL XAMPP sudah running!", ex);
        }
    }
}
