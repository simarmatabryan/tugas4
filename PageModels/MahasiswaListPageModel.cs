using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using tugas4pvl.Data;
using tugas4pvl.Models;
using tugas4pvl.Pages;
using tugas4pvl.Services;

namespace tugas4pvl.PageModels;

public partial class MahasiswaListPageModel : ObservableObject
{
    private readonly MahasiswaRepository _repository;
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private ObservableCollection<Mahasiswa> mahasiswaList = new();

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private bool isRefreshing;

    [ObservableProperty]
    private bool isLoading;

    public MahasiswaListPageModel(MahasiswaRepository repository, DatabaseService databaseService)
    {
        _repository = repository;
        _databaseService = databaseService;
    }

    public async Task InitializeAsync()
    {
        // Test koneksi dulu
        await TestDatabaseConnectionAsync();
        await LoadDataAsync();
    }

    private async Task TestDatabaseConnectionAsync()
    {
        try
        {
            var connected = await _databaseService.TestConnectionAsync();
            if (!connected)
            {
                await Shell.Current.DisplayAlert("Peringatan", 
                    "Tidak dapat terhubung ke database MySQL.\n\nPastikan:\n1. XAMPP sudah running\n2. MySQL sudah di-start\n3. Port 3306 tidak diblokir", 
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error Koneksi", 
                $"Gagal koneksi ke database:\n{ex.Message}", 
                "OK");
        }
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        IsLoading = true;
        try
        {
            var data = await _repository.GetAllAsync();
            MahasiswaList.Clear();
            foreach (var mahasiswa in data)
            {
                MahasiswaList.Add(mahasiswa);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Gagal memuat data: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadDataAsync();
            return;
        }

        IsLoading = true;
        try
        {
            var data = await _repository.SearchAsync(SearchText);
            MahasiswaList.Clear();
            foreach (var mahasiswa in data)
            {
                MahasiswaList.Add(mahasiswa);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Gagal mencari data: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task AddMahasiswaAsync()
    {
        await Shell.Current.GoToAsync(nameof(MahasiswaDetailPage));
    }

    [RelayCommand]
    private async Task EditMahasiswaAsync(Mahasiswa mahasiswa)
    {
        if (mahasiswa == null) return;

        var parameters = new Dictionary<string, object>
        {
            { "MahasiswaId", mahasiswa.Id }
        };

        await Shell.Current.GoToAsync(nameof(MahasiswaDetailPage), parameters);
    }

    [RelayCommand]
    private async Task DeleteMahasiswaAsync(Mahasiswa mahasiswa)
    {
        if (mahasiswa == null) return;

        var confirm = await Shell.Current.DisplayAlert(
            "Konfirmasi",
            $"Apakah Anda yakin ingin menghapus mahasiswa {mahasiswa.NamaLengkap}?",
            "Ya",
            "Tidak");

        if (!confirm) return;

        try
        {
            var success = await _repository.DeleteAsync(mahasiswa.Id);
            if (success)
            {
                MahasiswaList.Remove(mahasiswa);
                await Shell.Current.DisplayAlert("Sukses", "Data mahasiswa berhasil dihapus", "OK");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Gagal menghapus data mahasiswa", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Terjadi kesalahan: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadDataAsync();
    }

    [RelayCommand]
    private async Task InitializeDatabaseAsync()
    {
        try
        {
            await _databaseService.InitializeDatabaseAsync();
            await Shell.Current.DisplayAlert("Sukses", 
                "Database dan tabel berhasil dibuat!\n\n" +
                "Database: db_mahasiswa\n" +
                "Tabel: mahasiswa\n\n" +
                "Silakan coba tambah data mahasiswa.", 
                "OK");
            await LoadDataAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", 
                $"Gagal membuat database:\n\n{ex.Message}\n\n" +
                "Pastikan MySQL XAMPP sudah running!", 
                "OK");
        }
    }
}
