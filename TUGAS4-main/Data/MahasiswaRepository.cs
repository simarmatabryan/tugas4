using MySqlConnector;
using tugas4pvl.Models;
using tugas4pvl.Services;

namespace tugas4pvl.Data;

public class MahasiswaRepository
{
    private readonly DatabaseService _databaseService;

    public MahasiswaRepository(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    // CREATE - Tambah mahasiswa baru
    public async Task<bool> CreateAsync(Mahasiswa mahasiswa)
    {
        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO mahasiswa (NIM, NamaDepan, NamaBelakang, Angkatan, Semester)
                VALUES (@nim, @namaDepan, @namaBelakang, @angkatan, @semester)";

            command.Parameters.AddWithValue("@nim", mahasiswa.NIM);
            command.Parameters.AddWithValue("@namaDepan", mahasiswa.NamaDepan);
            command.Parameters.AddWithValue("@namaBelakang", mahasiswa.NamaBelakang);
            command.Parameters.AddWithValue("@angkatan", mahasiswa.Angkatan);
            command.Parameters.AddWithValue("@semester", mahasiswa.Semester);

            await command.ExecuteNonQueryAsync();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error creating mahasiswa: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            throw new Exception($"Gagal menyimpan data mahasiswa: {ex.Message}", ex);
        }
    }

    // READ - Ambil semua mahasiswa
    public async Task<List<Mahasiswa>> GetAllAsync()
    {
        var mahasiswaList = new List<Mahasiswa>();

        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM mahasiswa ORDER BY NamaDepan, NamaBelakang";

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                mahasiswaList.Add(new Mahasiswa
                {
                    Id = reader.GetInt32("Id"),
                    NIM = reader.GetString("NIM"),
                    NamaDepan = reader.GetString("NamaDepan"),
                    NamaBelakang = reader.GetString("NamaBelakang"),
                    Angkatan = reader.GetInt32("Angkatan"),
                    Semester = reader.GetInt32("Semester")
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting mahasiswa: {ex.Message}");
        }

        return mahasiswaList;
    }

    // READ - Ambil mahasiswa berdasarkan ID
    public async Task<Mahasiswa?> GetByIdAsync(int id)
    {
        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM mahasiswa WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Mahasiswa
                {
                    Id = reader.GetInt32("Id"),
                    NIM = reader.GetString("NIM"),
                    NamaDepan = reader.GetString("NamaDepan"),
                    NamaBelakang = reader.GetString("NamaBelakang"),
                    Angkatan = reader.GetInt32("Angkatan"),
                    Semester = reader.GetInt32("Semester")
                };
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting mahasiswa by id: {ex.Message}");
        }

        return null;
    }

    // UPDATE - Perbarui data mahasiswa
    public async Task<bool> UpdateAsync(Mahasiswa mahasiswa)
    {
        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE mahasiswa 
                SET NIM = @nim, 
                    NamaDepan = @namaDepan, 
                    NamaBelakang = @namaBelakang, 
                    Angkatan = @angkatan, 
                    Semester = @semester
                WHERE Id = @id";

            command.Parameters.AddWithValue("@id", mahasiswa.Id);
            command.Parameters.AddWithValue("@nim", mahasiswa.NIM);
            command.Parameters.AddWithValue("@namaDepan", mahasiswa.NamaDepan);
            command.Parameters.AddWithValue("@namaBelakang", mahasiswa.NamaBelakang);
            command.Parameters.AddWithValue("@angkatan", mahasiswa.Angkatan);
            command.Parameters.AddWithValue("@semester", mahasiswa.Semester);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating mahasiswa: {ex.Message}");
            throw new Exception($"Gagal update data mahasiswa: {ex.Message}", ex);
        }
    }

    // DELETE - Hapus mahasiswa
    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM mahasiswa WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            System.Diagnostics.Debug.WriteLine($"Deleted mahasiswa with ID {id}, rows affected: {rowsAffected}");
            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error deleting mahasiswa: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            throw new Exception($"Gagal menghapus data mahasiswa: {ex.Message}", ex);
        }
    }

    // SEARCH - Cari mahasiswa berdasarkan nama atau NIM
    public async Task<List<Mahasiswa>> SearchAsync(string keyword)
    {
        var mahasiswaList = new List<Mahasiswa>();

        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT * FROM mahasiswa 
                WHERE NamaDepan LIKE @keyword OR NamaBelakang LIKE @keyword OR NIM LIKE @keyword
                ORDER BY NamaDepan, NamaBelakang";
            command.Parameters.AddWithValue("@keyword", $"%{keyword}%");

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                mahasiswaList.Add(new Mahasiswa
                {
                    Id = reader.GetInt32("Id"),
                    NIM = reader.GetString("NIM"),
                    NamaDepan = reader.GetString("NamaDepan"),
                    NamaBelakang = reader.GetString("NamaBelakang"),
                    Angkatan = reader.GetInt32("Angkatan"),
                    Semester = reader.GetInt32("Semester")
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error searching mahasiswa: {ex.Message}");
        }

        return mahasiswaList;
    }
}

