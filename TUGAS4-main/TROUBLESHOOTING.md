# 🔧 Panduan Troubleshooting Error "Gagal menyimpan data"

## ✅ Langkah-Langkah Mengatasi Error

### 1️⃣ **PASTIKAN MySQL XAMPP RUNNING**

#### Cara Mengecek:
1. Buka **XAMPP Control Panel**
2. Lihat di baris **MySQL**
3. Pastikan statusnya **hijau** dengan tulisan **Running**
4. Jika belum, klik tombol **Start**

```
┌─────────────────────────────────────┐
│ Module    │ Status    │ Action      │
├─────────────────────────────────────┤
│ Apache    │ Running   │ Stop        │
│ MySQL     │ Running   │ Stop   ✅   │ <-- HARUS RUNNING
└─────────────────────────────────────┘
```

### 2️⃣ **CEK PORT MySQL**

MySQL XAMPP menggunakan **port 3306** (default)

#### Jika port konflik:
1. Buka XAMPP Control Panel
2. Klik **Config** di samping MySQL
3. Pilih **my.ini**
4. Cari baris: `port=3306`
5. Jika port berbeda, update di `DatabaseService.cs`

### 3️⃣ **VERIFIKASI DATABASE DIBUAT**

#### Cara Manual (jika auto-create gagal):
1. Buka browser: `http://localhost/phpmyadmin`
2. Klik tab **SQL**
3. Copy-paste query ini:

```sql
CREATE DATABASE IF NOT EXISTS db_mahasiswa;

USE db_mahasiswa;

CREATE TABLE IF NOT EXISTS mahasiswa (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    NIM VARCHAR(20) NOT NULL UNIQUE,
    Nama VARCHAR(100) NOT NULL,
    Jurusan VARCHAR(50) NOT NOT NULL,
    Email VARCHAR(100),
    NoTelepon VARCHAR(20),
    Alamat TEXT,
    TanggalLahir DATE,
    JenisKelamin VARCHAR(10)
);
```

4. Klik **Go** atau **Jalankan**

### 4️⃣ **PESAN ERROR YANG LEBIH DETAIL**

Setelah update kode, aplikasi sekarang akan menampilkan pesan error yang lebih detail:

**Error yang mungkin muncul:**

#### ❌ "Unable to connect to any of the specified MySQL hosts"
**Solusi:**
- MySQL belum running di XAMPP
- Klik Start pada MySQL di XAMPP Control Panel

#### ❌ "Unknown database 'db_mahasiswa'"
**Solusi:**
- Database belum dibuat
- Buat manual via phpMyAdmin (lihat langkah 3)
- Atau restart aplikasi untuk trigger auto-create

#### ❌ "Duplicate entry '2101001' for key 'NIM'"
**Solusi:**
- NIM sudah ada di database
- Gunakan NIM yang berbeda
- NIM harus unik

#### ❌ "Access denied for user 'root'@'localhost'"
**Solusi:**
- Password MySQL tidak sesuai
- Edit `DatabaseService.cs`, sesuaikan password:
```csharp
_connectionString = "Server=localhost;Port=3306;Database=db_mahasiswa;User=root;Password=MASUKKAN_PASSWORD_ANDA;";
```

### 5️⃣ **TEST KONEKSI DATABASE**

Aplikasi sekarang akan otomatis test koneksi saat membuka halaman Mahasiswa:
- Jika gagal koneksi, akan muncul peringatan
- Pastikan semua langkah di atas sudah dilakukan

### 6️⃣ **JALANKAN ULANG APLIKASI**

```powershell
# Build ulang
dotnet build

# Jalankan di Windows
dotnet run --framework net9.0-windows10.0.19041.0

# Atau gunakan Visual Studio
F5 untuk debug
```

---

## 🎯 Checklist Sebelum Menyimpan Data

- [ ] MySQL di XAMPP sudah **Running** (hijau)
- [ ] Database `db_mahasiswa` sudah ada (cek di phpMyAdmin)
- [ ] Tabel `mahasiswa` sudah ada
- [ ] Port 3306 tidak terblokir firewall
- [ ] NIM yang dimasukkan **UNIK** (tidak duplikat)
- [ ] Semua field required sudah diisi (NIM, Nama, Jurusan)

---

## 🔍 Cara Melihat Log Error Detail

### Di Visual Studio:
1. Tekan F5 untuk debug
2. Buka **Output** window
3. Pilih dropdown **Debug**
4. Lihat pesan error detail di sana

### Di VS Code:
1. Buka **Debug Console**
2. Lihat log error yang muncul

---

## 💡 Tips Tambahan

### Insert Data Sample untuk Testing:
```sql
INSERT INTO mahasiswa (NIM, Nama, Jurusan, Email, NoTelepon, Alamat, TanggalLahir, JenisKelamin) 
VALUES 
('2101001', 'Ahmad Rizki', 'Teknik Informatika', 'ahmad@email.com', '081234567890', 'Jakarta', '2003-01-15', 'Laki-laki'),
('2101002', 'Siti Nurhaliza', 'Sistem Informasi', 'siti@email.com', '082345678901', 'Bandung', '2003-05-20', 'Perempuan');
```

### Hapus Semua Data (Reset):
```sql
TRUNCATE TABLE mahasiswa;
```

### Hapus Database (Mulai dari Awal):
```sql
DROP DATABASE db_mahasiswa;
```

---

## 📞 Jika Masih Error

Coba jalankan aplikasi dalam **Debug Mode** dan perhatikan pesan error detail yang muncul. Aplikasi sekarang akan menampilkan:
- Pesan error lengkap
- Saran solusi
- Checklist apa yang harus diperiksa

**Error message sekarang akan memberitahu Anda secara spesifik apa masalahnya!** 🎯
