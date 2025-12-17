using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using tugas4pvl.Data;
using tugas4pvl.Models;

namespace tugas4pvl.PageModels;

[QueryProperty(nameof(KelasId), "KelasId")]
public partial class KelasDetailPageModel : ObservableObject
{
    private readonly KelasRepository _repository;

    [ObservableProperty]
    private int kelasId;

    [ObservableProperty]
    private string kodeMataKuliah = string.Empty;

    [ObservableProperty]
    private string kodeDosen = string.Empty;

    [ObservableProperty]
    private string hari = "Senin";

    [ObservableProperty]
    private string jam = string.Empty;

    [ObservableProperty]
    private string ruangKelas = string.Empty;

    [ObservableProperty]
    private string pageTitle = "Tambah Kelas";

    [ObservableProperty]
    private bool isEditMode;

    public List<string> HariOptions { get; } = new() 
    { 
        "Senin", 
        "Selasa", 
        "Rabu", 
        "Kamis", 
        "Jumat", 
        "Sabtu" 
    };

    public KelasDetailPageModel(KelasRepository repository)
    {
        _repository = repository;
    }

    partial void OnKelasIdChanged(int value)
    {
        if (value > 0)
        {
            IsEditMode = true;
            PageTitle = "Edit Kelas";
            _ = LoadKelasAsync(value);
        }
        else
        {
            IsEditMode = false;
            PageTitle = "Tambah Kelas";
        }
    }

    private async Task LoadKelasAsync(int id)
    {
        try
        {
            var kelas = await _repository.GetByIdAsync(id);
            if (kelas != null)
            {
                KodeMataKuliah = kelas.KodeMataKuliah;
                KodeDosen = kelas.KodeDosen;
                Hari = kelas.Hari;
                Jam = kelas.Jam;
                RuangKelas = kelas.RuangKelas;
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Gagal memuat data: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        // Validasi
        if (string.IsNullOrWhiteSpace(KodeMataKuliah))
        {
            await Shell.Current.DisplayAlert("Validasi", "Kode Mata Kuliah harus diisi", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(KodeDosen))
        {
            await Shell.Current.DisplayAlert("Validasi", "Kode Dosen harus diisi", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Hari))
        {
            await Shell.Current.DisplayAlert("Validasi", "Hari harus dipilih", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(Jam))
        {
            await Shell.Current.DisplayAlert("Validasi", "Jam harus diisi", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(RuangKelas))
        {
            await Shell.Current.DisplayAlert("Validasi", "Ruang Kelas harus diisi", "OK");
            return;
        }

        try
        {
            var kelas = new Kelas
            {
                Id = KelasId,
                KodeMataKuliah = KodeMataKuliah,
                KodeDosen = KodeDosen,
                Hari = Hari,
                Jam = Jam,
                RuangKelas = RuangKelas
            };

            bool success;
            if (IsEditMode)
            {
                success = await _repository.UpdateAsync(kelas);
            }
            else
            {
                success = await _repository.CreateAsync(kelas);
            }

            if (success)
            {
                await Shell.Current.DisplayAlert("Sukses", 
                    IsEditMode ? "Data berhasil diperbarui" : "Data berhasil ditambahkan", 
                    "OK");
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlert("Error", "Gagal menyimpan data. Pastikan MySQL XAMPP sudah running dan database tersedia.", "OK");
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error Detail", 
                $"Terjadi kesalahan:\n\n{ex.Message}\n\nPastikan:\n1. MySQL XAMPP sudah running\n2. Database 'db_akademik' sudah dibuat", 
                "OK");
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (!IsEditMode) return;

        var confirm = await Shell.Current.DisplayAlert(
            "Konfirmasi",
            $"Apakah Anda yakin ingin menghapus kelas {KodeMataKuliah} - {Hari} {Jam}?",
            "Ya",
            "Tidak");

        if (!confirm) return;

        try
        {
            var success = await _repository.DeleteAsync(KelasId);
            if (success)
            {
                await Shell.Current.DisplayAlert("Sukses", "Data berhasil dihapus", "OK");
                await Shell.Current.GoToAsync("..");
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
