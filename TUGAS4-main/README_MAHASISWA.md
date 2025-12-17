# Panduan Setup Aplikasi CRUD Mahasiswa dengan MySQL

## Persiapan Database MySQL XAMPP

### 1. Jalankan XAMPP
- Buka XAMPP Control Panel
- Start **Apache** dan **MySQL**

### 2. Konfigurasi Database
Database akan dibuat otomatis oleh aplikasi saat pertama kali dijalankan. Namun, Anda juga bisa membuatnya secara manual:

#### Cara Manual (Optional):
1. Buka browser dan akses **phpMyAdmin**: `http://localhost/phpmyadmin`
2. Klik tab **SQL** atau buat database baru dengan nama `db_mahasiswa`
3. Jalankan query berikut:

```sql
CREATE DATABASE IF NOT EXISTS db_mahasiswa;

USE db_mahasiswa;

CREATE TABLE IF NOT EXISTS mahasiswa (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    NIM VARCHAR(20) NOT NULL UNIQUE,
    Nama VARCHAR(100) NOT NULL,
    Jurusan VARCHAR(50) NOT NULL,
    Email VARCHAR(100),
    NoTelepon VARCHAR(20),
    Alamat TEXT,
    TanggalLahir DATE,
    JenisKelamin VARCHAR(10)
);
```

### 3. Konfigurasi Koneksi Database
File: `Services/DatabaseService.cs`

Secara default, konfigurasi koneksi adalah:
- **Server**: localhost
- **Port**: 3306
- **Database**: db_mahasiswa
- **User**: root
- **Password**: (kosong)

Jika konfigurasi MySQL XAMPP Anda berbeda, ubah di file `DatabaseService.cs`:

```csharp
_connectionString = "Server=localhost;Port=3306;Database=db_mahasiswa;User=root;Password=;";
```

## Struktur Aplikasi

### 1. Model
- **Mahasiswa.cs**: Model data mahasiswa dengan properti:
  - Id, NIM, Nama, Jurusan, Email, NoTelepon, Alamat, TanggalLahir, JenisKelamin

### 2. Services
- **DatabaseService.cs**: Mengelola koneksi ke MySQL dan inisialisasi database

### 3. Repository
- **MahasiswaRepository.cs**: Implementasi CRUD operations:
  - `CreateAsync()`: Tambah mahasiswa baru
  - `GetAllAsync()`: Ambil semua data mahasiswa
  - `GetByIdAsync()`: Ambil data mahasiswa berdasarkan ID
  - `UpdateAsync()`: Update data mahasiswa
  - `DeleteAsync()`: Hapus data mahasiswa
  - `SearchAsync()`: Cari mahasiswa berdasarkan nama atau NIM

### 4. PageModels (ViewModel)
- **MahasiswaListPageModel.cs**: Logika untuk halaman list mahasiswa
- **MahasiswaDetailPageModel.cs**: Logika untuk halaman detail/form mahasiswa

### 5. Pages (Views)
- **MahasiswaListPage.xaml**: Tampilan daftar mahasiswa dengan fitur:
  - Search bar untuk pencarian
  - Tombol tambah mahasiswa
  - List mahasiswa dengan tombol edit dan hapus
  - Pull to refresh
  
- **MahasiswaDetailPage.xaml**: Tampilan form untuk:
  - Tambah mahasiswa baru
  - Edit data mahasiswa
  - Hapus data mahasiswa

## Cara Menjalankan Aplikasi

### 1. Pastikan XAMPP Berjalan
- MySQL harus dalam status **Running**

### 2. Build dan Run Aplikasi
```bash
dotnet build
dotnet run
```

### 3. Navigasi ke Menu Mahasiswa
- Pada menu aplikasi, klik **Mahasiswa**
- Database dan tabel akan dibuat otomatis saat pertama kali diakses

## Fitur-Fitur Aplikasi

### ✅ CREATE (Tambah)
1. Klik tombol **"+ Tambah"**
2. Isi form dengan data mahasiswa
3. Klik **"Simpan"**

### ✅ READ (Baca)
- Data mahasiswa ditampilkan dalam bentuk list
- Gunakan **Search Bar** untuk mencari berdasarkan Nama atau NIM
- **Pull down** untuk refresh data

### ✅ UPDATE (Edit)
1. Tap pada card mahasiswa yang ingin diedit
2. Edit data yang diperlukan
3. Klik **"Simpan"**

### ✅ DELETE (Hapus)
**Cara 1**: Dari halaman list
- Klik tombol **"Hapus"** pada card mahasiswa
- Konfirmasi penghapusan

**Cara 2**: Dari halaman detail
1. Tap pada card mahasiswa
2. Klik tombol **"Hapus Data"** di bawah
3. Konfirmasi penghapusan

## Testing Database

### Insert Data Sample
Buka phpMyAdmin dan jalankan query:

```sql
INSERT INTO mahasiswa (NIM, Nama, Jurusan, Email, NoTelepon, Alamat, TanggalLahir, JenisKelamin) 
VALUES 
('2101001', 'Ahmad Rizki', 'Teknik Informatika', 'ahmad@email.com', '081234567890', 'Jakarta', '2003-01-15', 'Laki-laki'),
('2101002', 'Siti Nurhaliza', 'Sistem Informasi', 'siti@email.com', '082345678901', 'Bandung', '2003-05-20', 'Perempuan'),
('2101003', 'Budi Santoso', 'Teknik Komputer', 'budi@email.com', '083456789012', 'Surabaya', '2002-11-10', 'Laki-laki');
```

## Troubleshooting

### Error: "Unable to connect to any of the specified MySQL hosts"
**Solusi**:
- Pastikan MySQL di XAMPP sudah running
- Cek port MySQL (default: 3306)
- Pastikan tidak ada firewall yang memblokir

### Error: "Table 'db_mahasiswa.mahasiswa' doesn't exist"
**Solusi**:
- Jalankan query CREATE TABLE secara manual di phpMyAdmin
- Atau restart aplikasi untuk trigger auto-create database

### Data tidak muncul
**Solusi**:
- Pull to refresh pada halaman list mahasiswa
- Cek koneksi database
- Pastikan ada data di tabel mahasiswa

## Catatan Penting

1. **Koneksi String**: Sesuaikan dengan konfigurasi MySQL XAMPP Anda
2. **Port Default**: MySQL XAMPP biasanya menggunakan port 3306
3. **Password**: Secara default XAMPP MySQL tidak menggunakan password
4. **Auto Create**: Database dan tabel akan dibuat otomatis saat aplikasi pertama kali dijalankan
5. **NIM Unique**: NIM harus unik, tidak boleh duplikat

## Dependencies yang Digunakan

- **MySqlConnector**: Package untuk koneksi ke MySQL
- **CommunityToolkit.Mvvm**: Untuk MVVM pattern
- **.NET MAUI**: Framework untuk cross-platform app

Selamat menggunakan aplikasi CRUD Mahasiswa! 🎓
