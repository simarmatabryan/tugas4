using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using tugas4pvl.Data;
using tugas4pvl.Models;
using System.Collections.ObjectModel;

namespace tugas4pvl.PageModels;

public partial class KelasListPageModel : ObservableObject
{
    private readonly KelasRepository _repository;

    [ObservableProperty]
    private ObservableCollection<Kelas> kelasList = new();

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private bool isRefreshing;

    [ObservableProperty]
    private bool isLoading;

    public KelasListPageModel(KelasRepository repository)
    {
        _repository = repository;
    }

    public async Task InitializeAsync()
    {
        await LoadDataAsync();
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        try
        {
            IsLoading = true;
            var data = await _repository.GetAllAsync();
            KelasList = new ObservableCollection<Kelas>(data);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Gagal memuat data: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        IsRefreshing = true;
        await LoadDataAsync();
        IsRefreshing = false;
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            await LoadDataAsync();
            return;
        }

        try
        {
            IsLoading = true;
            var data = await _repository.SearchAsync(SearchText);
            KelasList = new ObservableCollection<Kelas>(data);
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
    private async Task AddKelasAsync()
    {
        await Shell.Current.GoToAsync("KelasDetailPage");
    }

    [RelayCommand]
    private async Task EditKelasAsync(Kelas kelas)
    {
        if (kelas == null) return;

        var navigationParameter = new Dictionary<string, object>
        {
            { "KelasId", kelas.Id }
        };

        await Shell.Current.GoToAsync("KelasDetailPage", navigationParameter);
    }

    [RelayCommand]
    private async Task DeleteKelasAsync(Kelas kelas)
    {
        if (kelas == null) return;

        var confirm = await Shell.Current.DisplayAlert(
            "Konfirmasi",
            $"Apakah Anda yakin ingin menghapus kelas {kelas.KodeMataKuliah} - {kelas.Hari} {kelas.Jam}?",
            "Ya",
            "Tidak");

        if (!confirm) return;

        try
        {
            var success = await _repository.DeleteAsync(kelas.Id);
            if (success)
            {
                await Shell.Current.DisplayAlert("Sukses", "Data berhasil dihapus", "OK");
                await LoadDataAsync();
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Gagal menghapus data", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Terjadi kesalahan: {ex.Message}", "OK");
        }
    }
}
