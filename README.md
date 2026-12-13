# PBL-EDOM (Evaluasi Dosen Oleh Mahasiswa)

Aplikasi Desktop berbasis **Visual Basic .NET (.NET 8 Windows Forms)** untuk pengisian kuesioner **Evaluasi Dosen Oleh Mahasiswa (EDOM)** di lingkungan **Politeknik Negeri Jakarta (PNJ)**.

---

## Kebutuhan Sistem & Teknologi

* **Framework**: .NET 8.0 Windows (`net8.0-windows`)
* **IDE**: Visual Studio 2022 (Community / Professional / Enterprise)
* **Bahasa**: Visual Basic .NET (VB.NET) & Python 3 (`python` tersedia di `PATH` untuk perhitungan Fuzzy Mamdani pada `PBL/fuzzy_edom.py`)
* **UI Framework**: Windows Forms (WinForms)

---

## Cara Menjalankan Proyek

### 1. Setup Database (XAMPP / MySQL)
Berkas `database_edom.sql` di direktori utama membuat seluruh tabel yang dibutuhkan (`users`, `edom_settings`, `edom_questions`, `course_offerings`, `edom_answers`) beserta akun contoh. Jika database `edom_pbl` sudah berisi data produksi atau data pengujian yang ingin dipertahankan, jangan impor ulang `database_edom.sql` karena skrip ini menghapus dan membuat ulang tabel.

> Catatan migrasi skala nilai: kuesioner menggunakan skala `1` (`Sangat Kurang`) sampai `5` (`Sangat Baik`) dengan 81 aturan Fuzzy Mamdani. Jika masih menyimpan data lama skala `1..3`, konversi dengan:
> `UPDATE edom_answers SET nilai = CASE nilai WHEN 3 THEN 5 WHEN 2 THEN 3 ELSE 1 END WHERE nilai IN (1, 2, 3);`

1. Buka **XAMPP Control Panel** dan jalankan modul **MySQL** (dan Apache jika memakai phpMyAdmin).
2. Buka **phpMyAdmin** di browser (`http://localhost/phpmyadmin`).
3. Pilih menu **Import**, lalu pilih berkas `database_edom.sql` yang ada di direktori utama repositori ini.
4. Klik tombol **Import** di bagian bawah. Database `edom_pbl` dan seluruh tabel serta data testing akan otomatis terbuat.

> Catatan: Secara default aplikasi diarahkan ke `127.0.0.1` (port `3306` / fallback `3307`, database `edom_pbl`, user `root`). Jika konfigurasi server berbeda, atur lewat `PBL/ModKoneksi.vb` atau variabel lingkungan `EDOM_DB_HOST`, `EDOM_DB_PORT`, `EDOM_DB_NAME`, `EDOM_DB_USER`, dan `EDOM_DB_PASS`.
>
> Untuk memakai database bersama di cloud (misalnya TiDB Cloud), salin `.env.example` menjadi `.env`, isi `EDOM_DB_HOST`, `EDOM_DB_PORT`, `EDOM_DB_NAME`, `EDOM_DB_USER`, `EDOM_DB_PASS`, dan `EDOM_DB_SSL` (`VerifyFull` atau `Required`), lalu simpan hanya secara lokal tanpa meng-commit `.env` ke Git.

### 2. Menjalankan Aplikasi
1. Buka berkas solusi `PBL.sln` di **Visual Studio 2022**.
2. Pastikan target framework adalah `.NET 8.0-windows`.
3. Tekan **F5** atau klik tombol **Start** untuk menjalankan aplikasi.

### 3. Akun Pengujian (Testing Accounts)
| Peran (Role) | Email / Username | Kata Sandi | Halaman |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@pnj.ac.id` | `admin123` | Dashboard Admin |
| **Dosen** | `bambang.warsuta@pnj.ac.id` | `dosen123` | Dashboard Dosen |
| **Mahasiswa** | `rahmat.ti@pnj.ac.id` | `mhs123` | Dashboard Mahasiswa |

