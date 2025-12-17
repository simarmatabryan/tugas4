using MySqlConnector;
using tugas4pvl.Models;
using tugas4pvl.Services;

namespace tugas4pvl.Data;

public class KelasRepository
{
    private readonly DatabaseService _databaseService;

    public KelasRepository(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    // CREATE - Tambah kelas baru
    public async Task<bool> CreateAsync(Kelas kelas)
    {
        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO kelas (KodeMataKuliah, KodeDosen, Hari, Jam, RuangKelas)
                VALUES (@kodeMataKuliah, @kodeDosen, @hari, @jam, @ruangKelas)";

            command.Parameters.AddWithValue("@kodeMataKuliah", kelas.KodeMataKuliah);
            command.Parameters.AddWithValue("@kodeDosen", kelas.KodeDosen);
            command.Parameters.AddWithValue("@hari", kelas.Hari);
            command.Parameters.AddWithValue("@jam", kelas.Jam);
            command.Parameters.AddWithValue("@ruangKelas", kelas.RuangKelas);

            await command.ExecuteNonQueryAsync();
            return true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error creating kelas: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            throw new Exception($"Gagal menyimpan data kelas: {ex.Message}", ex);
        }
    }

    // READ - Ambil semua kelas
    public async Task<List<Kelas>> GetAllAsync()
    {
        var kelasList = new List<Kelas>();

        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM kelas ORDER BY Hari, Jam";

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                kelasList.Add(new Kelas
                {
                    Id = reader.GetInt32("Id"),
                    KodeMataKuliah = reader.GetString("KodeMataKuliah"),
                    KodeDosen = reader.GetString("KodeDosen"),
                    Hari = reader.GetString("Hari"),
                    Jam = reader.GetString("Jam"),
                    RuangKelas = reader.GetString("RuangKelas")
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting kelas: {ex.Message}");
        }

        return kelasList;
    }

    // READ - Ambil kelas berdasarkan ID
    public async Task<Kelas?> GetByIdAsync(int id)
    {
        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM kelas WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Kelas
                {
                    Id = reader.GetInt32("Id"),
                    KodeMataKuliah = reader.GetString("KodeMataKuliah"),
                    KodeDosen = reader.GetString("KodeDosen"),
                    Hari = reader.GetString("Hari"),
                    Jam = reader.GetString("Jam"),
                    RuangKelas = reader.GetString("RuangKelas")
                };
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error getting kelas by id: {ex.Message}");
        }

        return null;
    }

    // UPDATE - Perbarui data kelas
    public async Task<bool> UpdateAsync(Kelas kelas)
    {
        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE kelas 
                SET KodeMataKuliah = @kodeMataKuliah, 
                    KodeDosen = @kodeDosen, 
                    Hari = @hari, 
                    Jam = @jam, 
                    RuangKelas = @ruangKelas
                WHERE Id = @id";

            command.Parameters.AddWithValue("@id", kelas.Id);
            command.Parameters.AddWithValue("@kodeMataKuliah", kelas.KodeMataKuliah);
            command.Parameters.AddWithValue("@kodeDosen", kelas.KodeDosen);
            command.Parameters.AddWithValue("@hari", kelas.Hari);
            command.Parameters.AddWithValue("@jam", kelas.Jam);
            command.Parameters.AddWithValue("@ruangKelas", kelas.RuangKelas);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error updating kelas: {ex.Message}");
            throw new Exception($"Gagal update data kelas: {ex.Message}", ex);
        }
    }

    // DELETE - Hapus kelas
    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM kelas WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            var rowsAffected = await command.ExecuteNonQueryAsync();
            System.Diagnostics.Debug.WriteLine($"Deleted kelas with ID {id}, rows affected: {rowsAffected}");
            return rowsAffected > 0;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error deleting kelas: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            throw new Exception($"Gagal menghapus data kelas: {ex.Message}", ex);
        }
    }

    // SEARCH - Cari kelas berdasarkan kode mata kuliah atau kode dosen
    public async Task<List<Kelas>> SearchAsync(string keyword)
    {
        var kelasList = new List<Kelas>();

        try
        {
            using var connection = _databaseService.GetConnection();
            await connection.OpenAsync();

            var command = connection.CreateCommand();
            command.CommandText = @"
                SELECT * FROM kelas 
                WHERE KodeMataKuliah LIKE @keyword OR KodeDosen LIKE @keyword OR RuangKelas LIKE @keyword
                ORDER BY Hari, Jam";
            command.Parameters.AddWithValue("@keyword", $"%{keyword}%");

            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                kelasList.Add(new Kelas
                {
                    Id = reader.GetInt32("Id"),
                    KodeMataKuliah = reader.GetString("KodeMataKuliah"),
                    KodeDosen = reader.GetString("KodeDosen"),
                    Hari = reader.GetString("Hari"),
                    Jam = reader.GetString("Jam"),
                    RuangKelas = reader.GetString("RuangKelas")
                });
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error searching kelas: {ex.Message}");
        }

        return kelasList;
    }
}
