using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using tugas4pvl.Data;
using tugas4pvl.Models;

namespace tugas4pvl.PageModels;

[QueryProperty(nameof(MahasiswaId), "MahasiswaId")]
public partial class MahasiswaDetailPageModel : ObservableObject
{
    private readonly MahasiswaRepository _repository;

    [ObservableProperty]
    private int mahasiswaId;

    [ObservableProperty]
    private string nim = string.Empty;

    [ObservableProperty]
    private string namaDepan = string.Empty;

    [ObservableProperty]
    private string namaBelakang = string.Empty;

    [ObservableProperty]
    private int angkatan = DateTime.Now.Year;

    [ObservableProperty]
    private int semester = 1;

    [ObservableProperty]
    private string pageTitle = "Tambah Mahasiswa";

    [ObservableProperty]
    private bool isEditMode;

    public List<int> AngkatanOptions { get; }
    public List<int> SemesterOptions { get; } = new() { 1, 2, 3, 4, 5, 6, 7, 8 };

    public MahasiswaDetailPageModel(MahasiswaRepository repository)
    {
        _repository = repository;
        
        // Generate 10 tahun terakhir untuk pilihan angkatan
        var currentYear = DateTime.Now.Year;
        AngkatanOptions = Enumerable.Range(currentYear - 9, 10).OrderByDescending(y => y).ToList();
    }

    partial void OnMahasiswaIdChanged(int value)
    {
        if (value > 0)
        {
            IsEditMode = true;
            PageTitle = "Edit Mahasiswa";
            _ = LoadMahasiswaAsync(value);
        }
        else
        {
            IsEditMode = false;
            PageTitle = "Tambah Mahasiswa";
        }
    }

    private async Task LoadMahasiswaAsync(int id)
    {
        try
        {
            var mahasiswa = await _repository.GetByIdAsync(id);
            if (mahasiswa != null)
            {
                Nim = mahasiswa.NIM;
                NamaDepan = mahasiswa.NamaDepan;
                NamaBelakang = mahasiswa.NamaBelakang;
                Angkatan = mahasiswa.Angkatan;
                Semester = mahasiswa.Semester;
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
        if (string.IsNullOrWhiteSpace(Nim))
        {
            await Shell.Current.DisplayAlert("Validasi", "NIM harus diisi", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(NamaDepan))
        {
            await Shell.Current.DisplayAlert("Validasi", "Nama Depan harus diisi", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(NamaBelakang))
        {
            await Shell.Current.DisplayAlert("Validasi", "Nama Belakang harus diisi", "OK");
            return;
        }

        if (Angkatan < 2000 || Angkatan > DateTime.Now.Year + 1)
        {
            await Shell.Current.DisplayAlert("Validasi", "Angkatan tidak valid", "OK");
            return;
        }

        if (Semester < 1 || Semester > 14)
        {
            await Shell.Current.DisplayAlert("Validasi", "Semester harus antara 1-14", "OK");
            return;
        }

        try
        {
            var mahasiswa = new Mahasiswa
            {
                Id = MahasiswaId,
                NIM = Nim,
                NamaDepan = NamaDepan,
                NamaBelakang = NamaBelakang,
                Angkatan = Angkatan,
                Semester = Semester
            };

            bool success;
            if (IsEditMode)
            {
                success = await _repository.UpdateAsync(mahasiswa);
            }
            else
            {
                success = await _repository.CreateAsync(mahasiswa);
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
                $"Terjadi kesalahan:\n\n{ex.Message}\n\nPastikan:\n1. MySQL XAMPP sudah running\n2. Database 'db_akademik' sudah dibuat\n3. NIM tidak duplikat", 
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
            $"Apakah Anda yakin ingin menghapus mahasiswa {NamaDepan} {NamaBelakang}?",
            "Ya",
            "Tidak");

        if (!confirm) return;

        try
        {
            var success = await _repository.DeleteAsync(MahasiswaId);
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
