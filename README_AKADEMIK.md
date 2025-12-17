# 📚 Aplikasi CRUD Akademik - Mahasiswa & Kelas

## 🎯 Deskripsi Aplikasi

Aplikasi .NET MAUI untuk mengelola data **Mahasiswa** dan **Kelas** menggunakan database MySQL dari XAMPP.

---

## 📊 Struktur Data

### **1. Data Mahasiswa**
- **NIM** (Nomor Induk Mahasiswa) - String, Unique
- **Nama Depan** - String
- **Nama Belakang** - String
- **Angkatan** - Integer (Tahun masuk, contoh: 2021, 2022)
- **Semester** - Integer (1-14)

### **2. Data Kelas**
- **Kode Mata Kuliah** - String (contoh: IF101, MTK202)
- **Kode Dosen** - String (contoh: DSN001, DSN002)
- **Hari** - String (Senin, Selasa, Rabu, dst)
- **Jam** - String (contoh: 08:00-10:00, 13:00-15:00)
- **Ruang Kelas** - String (contoh: A101, B202, Lab1)

---

## 🗄️ Database MySQL

### **Nama Database:** `db_akademik`

### **Tabel 1: mahasiswa**
```sql
CREATE TABLE mahasiswa (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    NIM VARCHAR(20) NOT NULL UNIQUE,
    NamaDepan VARCHAR(50) NOT NULL,
    NamaBelakang VARCHAR(50) NOT NULL,
    Angkatan INT NOT NULL,
    Semester INT NOT NULL,
    INDEX idx_nim (NIM),
    INDEX idx_angkatan (Angkatan)
);
```

### **Tabel 2: kelas**
```sql
CREATE TABLE kelas (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    KodeMataKuliah VARCHAR(20) NOT NULL,
    KodeDosen VARCHAR(20) NOT NULL,
    Hari VARCHAR(20) NOT NULL,
    Jam VARCHAR(20) NOT NULL,
    RuangKelas VARCHAR(20) NOT NULL,
    INDEX idx_matkul (KodeMataKuliah),
    INDEX idx_dosen (KodeDosen)
);
```

---

## ⚙️ Perubahan dari Versi Sebelumnya

### ❌ **Struktur Lama (SALAH):**
- Mahasiswa: NIM, Nama, Jurusan, Email, NoTelepon, Alamat, TanggalLahir, JenisKelamin
- Hanya 1 tabel (mahasiswa)

### ✅ **Struktur Baru (BENAR):**
- **Mahasiswa**: NIM, NamaDepan, NamaBelakang, Angkatan, Semester
- **Kelas**: KodeMataKuliah, KodeDosen, Hari, Jam, RuangKelas
- 2 tabel terpisah

---

## 🚀 Status Pengembangan

### ✅ Sudah Selesai:
1. ✅ Model Mahasiswa (struktur baru)
2. ✅ Model Kelas
3. ✅ DatabaseService (2 tabel)

### 🔄 Sedang Dikerjakan:
- Update MahasiswaRepository
- Update UI Mahasiswa
- Buat KelasRepository
- Buat UI Kelas

---

## 📝 Catatan Penting

**PERUBAHAN BESAR:** Aplikasi sedang diupdate ke struktur yang benar. 

**Tunggu hingga semua fitur selesai diupdate!**

Saya sedang membuat:
1. Repository untuk kedua tabel
2. UI form yang sesuai dengan field baru
3. Halaman list untuk Mahasiswa dan Kelas

---

## ⏳ Estimasi Waktu

Membutuhkan beberapa menit untuk:
- Update semua repository
- Update semua UI
- Test semua fungsi CRUD

**Mohon tunggu update selanjutnya...**
