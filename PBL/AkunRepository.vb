Imports System.Data
Imports System.Data.Common
Imports System.Linq

Public Class UserAccountModel
    Public Property Id As Long
    Public Property Role As String = "mahasiswa" ' "dosen" atau "mahasiswa"
    Public Property Nama As String = ""
    Public Property Email As String = ""
    Public Property PasswordHash As String = ""
    Public Property ProdiId As Integer = 1
    Public Property Prodi As String = "Teknik Informatika"

    ' Khusus Dosen
    Public Property Nidn As String = ""
    Public Property GelarDepan As String = ""
    Public Property GelarBelakang As String = ""

    ' Khusus Mahasiswa
    Public Property Nim As String = ""
    Public Property Angkatan As Integer = 2022
    Public Property Kelas As String = ""
    Public Property StatusEdom As String = "Selesai"

    ' Soft Delete Flag
    Public Property IsDeleted As Boolean = False

    Public ReadOnly Property Status As String
        Get
            Return If(IsDeleted, "Nonaktif", "Aktif")
        End Get
    End Property

    Public ReadOnly Property Identitas As String
        Get
            If Role.ToLower() = "dosen" Then
                Return If(String.IsNullOrWhiteSpace(Nidn), "-", Nidn.Trim())
            End If
            Return If(String.IsNullOrWhiteSpace(Nim), "-", Nim.Trim())
        End Get
    End Property

    Public ReadOnly Property NamaLengkapGelar As String
        Get
            If Role.ToLower() = "dosen" Then
                Dim hasil As String = Nama.Trim()
                If Not String.IsNullOrWhiteSpace(GelarDepan) Then hasil = GelarDepan.Trim() & " " & hasil
                If Not String.IsNullOrWhiteSpace(GelarBelakang) Then hasil = hasil & ", " & GelarBelakang.Trim()
                Return hasil
            End If
            Return Nama.Trim()
        End Get
    End Property
End Class

''' <summary>
''' Repository untuk operasi CRUD akun pengguna dengan dukungan database MySQL dan in-memory fallback.
''' </summary>
Public Module AkunRepository

    Public Const MinPasswordLength As Integer = 6
    Private ReadOnly inMemoryAccounts As New List(Of UserAccountModel)()
    Private isInitialized As Boolean = False
    Private columnChecked As Boolean = False

    Private Const OfflineAdminHash As String = "pbkdf2$100000$SfvAc/qaAkIxyD4J/NFWEw==$2RrGmjIWlBEYYW3jQ8OEZ8tzck5DdzmGnrVWe9h5riM="
    Private Const OfflineDosenHash As String = "pbkdf2$100000$OnYI48GJvYtI5+LCnP0Quw==$gG8d/itUmb8t+K3q1FKFUW9so2PVTI0aTRhbBwCab54="
    Private Const OfflineMhsHash As String = "pbkdf2$100000$fw4DThGDicRk3Y1O13dwpw==$q6mqn7WV1Aj5byKhgcl6mHP2tb1LpLIA/xq31pi3zik="

    Private Sub EnsureColumnExists()
        If columnChecked Then Return
        Try
            ModKoneksi.ExecuteNonQuery("ALTER TABLE users ADD COLUMN is_deleted TINYINT(1) NOT NULL DEFAULT 0")
        Catch
        End Try
        Try
            ModKoneksi.ExecuteNonQuery("ALTER TABLE mahasiswa_profiles ADD COLUMN kelas VARCHAR(20) NOT NULL DEFAULT ''")
        Catch
        End Try
        Try
            ModKoneksi.ExecuteNonQuery("ALTER TABLE users MODIFY COLUMN id BIGINT NOT NULL AUTO_INCREMENT")
        Catch
        End Try
        columnChecked = True
    End Sub

    Public Sub EnsureInitialized()
        If isInitialized Then Return
        EnsureColumnExists()

        ' Data awal sesuai schema database_edom.sql
        inMemoryAccounts.Clear()

        ' Akun Admin Master (untuk login offline)
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 1,
            .Role = "admin",
            .Nama = "Admin",
            .Email = "admin@pnj.ac.id",
            .PasswordHash = OfflineAdminHash,
            .ProdiId = 0,
            .Prodi = "Seluruh Jurusan"
        })

        ' Dosen (kelas TI-3C)
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 12,
            .Role = "dosen",
            .Nama = "Anggi Mardiyono",
            .Email = "anggi.mardiyono@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "-",
            .GelarDepan = "",
            .GelarBelakang = ""
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 4,
            .Role = "dosen",
            .Nama = "Anita Hidayati",
            .Email = "anita.hidayati@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "0014088202",
            .GelarDepan = "",
            .GelarBelakang = "S.Kom., M.Kom."
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 6,
            .Role = "dosen",
            .Nama = "Asep Taufik Muharram",
            .Email = "asep.taufik@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "0022037901",
            .GelarDepan = "",
            .GelarBelakang = "S.T., M.Kom."
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 2,
            .Role = "dosen",
            .Nama = "Bambang Warsuta",
            .Email = "bambang.warsuta@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "0012057801",
            .GelarDepan = "Dr.",
            .GelarBelakang = "S.Kom., M.T."
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 7,
            .Role = "dosen",
            .Nama = "Chairul Fikri",
            .Email = "chairul.fikri@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "0018098503",
            .GelarDepan = "",
            .GelarBelakang = "S.T., M.Sc."
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 8,
            .Role = "dosen",
            .Nama = "Defiana Arnaldy",
            .Email = "defiana.arnaldy@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "0025118704",
            .GelarDepan = "",
            .GelarBelakang = "S.Kom., M.Si."
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 13,
            .Role = "dosen",
            .Nama = "Fajar Septian",
            .Email = "fajar.septian@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "-",
            .GelarDepan = "",
            .GelarBelakang = ""
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 14,
            .Role = "dosen",
            .Nama = "Iwan Sonjaya",
            .Email = "iwan.sonjaya@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "-",
            .GelarDepan = "",
            .GelarBelakang = ""
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 15,
            .Role = "dosen",
            .Nama = "Risna Sari",
            .Email = "risna.sari@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "-",
            .GelarDepan = "",
            .GelarBelakang = ""
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 16,
            .Role = "dosen",
            .Nama = "Rizki Elisa Nalawati",
            .Email = "rizki.elisa@pnj.ac.id",
            .PasswordHash = OfflineDosenHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nidn = "-",
            .GelarDepan = "",
            .GelarBelakang = ""
        })

        ' Mahasiswa
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 3,
            .Role = "mahasiswa",
            .Nama = "Muhammad Rahmat",
            .Email = "rahmat.ti@pnj.ac.id",
            .PasswordHash = OfflineMhsHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nim = "2207421035",
            .Angkatan = 2022,
            .Kelas = "TI-3C",
            .StatusEdom = "Selesai"
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 5,
            .Role = "mahasiswa",
            .Nama = "Ahmad Fauzi",
            .Email = "ahmad.fauzi@pnj.ac.id",
            .PasswordHash = OfflineMhsHash,
            .ProdiId = 2,
            .Prodi = "Teknik Multimedia dan Jaringan",
            .Nim = "2207421001",
            .Angkatan = 2022,
            .Kelas = "TMJ-3A",
            .StatusEdom = "Selesai"
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 9,
            .Role = "mahasiswa",
            .Nama = "Bima Arya Prasetya",
            .Email = "bima.arya@pnj.ac.id",
            .PasswordHash = OfflineMhsHash,
            .ProdiId = 3,
            .Prodi = "Teknik Multimedia Digital",
            .Nim = "2207421002",
            .Angkatan = 2022,
            .Kelas = "TMD-3A",
            .StatusEdom = "Belum Lengkap"
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 10,
            .Role = "mahasiswa",
            .Nama = "Citra Kirana Lestari",
            .Email = "citra.lestari@pnj.ac.id",
            .PasswordHash = OfflineMhsHash,
            .ProdiId = 4,
            .Prodi = "Rekayasa Keamanan Siber",
            .Nim = "2207421003",
            .Angkatan = 2022,
            .Kelas = "RKS-3A",
            .StatusEdom = "Selesai"
        })
        inMemoryAccounts.Add(New UserAccountModel With {
            .Id = 11,
            .Role = "mahasiswa",
            .Nama = "Dinda Ayu Rahmawati",
            .Email = "dinda.ayu@pnj.ac.id",
            .PasswordHash = OfflineMhsHash,
            .ProdiId = 1,
            .Prodi = "Teknik Informatika",
            .Nim = "2207421004",
            .Angkatan = 2022,
            .Kelas = "TI-3C",
            .StatusEdom = "Selesai"
        })

        isInitialized = True
    End Sub

    ''' <summary>
    ''' Mengambil seluruh data akun (Dosen & Mahasiswa).
    ''' </summary>
    Public Function GetAllAccounts() As List(Of UserAccountModel)
        EnsureInitialized()

        Try
            Dim sql As String =
                "SELECT u.*, " &
                "       COALESCE(sp.name, 'Umum') AS prodi_name, " &
                "       dp.nidn, dp.gelar_depan, dp.gelar_belakang, " &
                "       mp.nim, mp.angkatan, mp.kelas " &
                "FROM users u " &
                "LEFT JOIN study_programs sp ON u.study_program_id = sp.id " &
                "LEFT JOIN dosen_profiles dp ON u.id = dp.user_id " &
                "LEFT JOIN mahasiswa_profiles mp ON u.id = mp.user_id " &
                "WHERE u.role IN ('dosen', 'mahasiswa') " &
                "ORDER BY u.role ASC, u.name ASC"

            Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim listFromDb As New List(Of UserAccountModel)()
                For Each r As DataRow In dt.Rows
                    Dim isDel As Boolean = False
                    If dt.Columns.Contains("is_deleted") AndAlso Not IsDBNull(r("is_deleted")) Then
                        isDel = (Convert.ToInt32(r("is_deleted")) = 1)
                    End If

                    Dim kelasVal As String = ""
                    If dt.Columns.Contains("kelas") AndAlso Not IsDBNull(r("kelas")) Then
                        kelasVal = r("kelas").ToString().Trim()
                    End If

                    Dim item As New UserAccountModel With {
                        .Id = Convert.ToInt64(r("id")),
                        .Role = r("role").ToString().Trim().ToLower(),
                        .Nama = r("name").ToString().Trim(),
                        .Email = r("email").ToString().Trim(),
                        .PasswordHash = If(IsDBNull(r("password_hash")), "", r("password_hash").ToString()),
                        .ProdiId = If(IsDBNull(r("study_program_id")), 1, Convert.ToInt32(r("study_program_id"))),
                        .Prodi = r("prodi_name").ToString().Trim(),
                        .Nidn = If(IsDBNull(r("nidn")), "", r("nidn").ToString().Trim()),
                        .GelarDepan = If(IsDBNull(r("gelar_depan")), "", r("gelar_depan").ToString().Trim()),
                        .GelarBelakang = If(IsDBNull(r("gelar_belakang")), "", r("gelar_belakang").ToString().Trim()),
                        .Nim = If(IsDBNull(r("nim")), "", r("nim").ToString().Trim()),
                        .Angkatan = If(IsDBNull(r("angkatan")), 2022, Convert.ToInt32(r("angkatan"))),
                        .Kelas = kelasVal,
                        .StatusEdom = "Selesai",
                        .IsDeleted = isDel
                    }
                    listFromDb.Add(item)
                Next
                Return listFromDb
            End If
        Catch ex As Exception
        End Try

        ' Fallback ke in-memory jika database tidak aktif
        Return inMemoryAccounts.Where(Function(a) a.Role.ToLower() <> "admin").ToList()
    End Function

    Private Function IsEmailAlreadyUsed(email As String, excludeUserId As Long, dbOnline As Boolean) As Boolean
        Dim normalizedEmail = email.Trim()
        If dbOnline Then
            Dim p As New Dictionary(Of String, Object) From {
                {"email", normalizedEmail},
                {"excludeId", excludeUserId}
            }
            Dim cntObj = ModKoneksi.ExecuteScalar(
                "SELECT COUNT(*) FROM users WHERE LOWER(email) = LOWER(@email) AND id <> @excludeId", p)
            Return cntObj IsNot Nothing AndAlso Not IsDBNull(cntObj) AndAlso Convert.ToInt32(cntObj) > 0
        End If

        For Each a In inMemoryAccounts
            If a.Id <> excludeUserId AndAlso a.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase) Then
                Return True
            End If
        Next
        Return False
    End Function

    ''' <summary>
    ''' Menambahkan akun baru (Mahasiswa atau Dosen) ke database dan in-memory.
    ''' </summary>
    Public Function CreateAccount(acc As UserAccountModel, ByRef errorMsg As String) As Boolean
        EnsureInitialized()

        Dim connErr As String = ""
        Dim dbOnline As Boolean = ModKoneksi.TestConnection(connErr)

        If IsEmailAlreadyUsed(acc.Email, 0, dbOnline) Then
            errorMsg = "Email '" & acc.Email & "' sudah digunakan oleh akun lain."
            Return False
        End If

        Dim rawPassword As String = If(acc.PasswordHash, "").Trim()
        If String.IsNullOrEmpty(rawPassword) Then
            errorMsg = "Kata sandi wajib diisi."
            Return False
        End If
        If rawPassword.Length < MinPasswordLength Then
            errorMsg = $"Kata sandi terlalu pendek. Gunakan minimal {MinPasswordLength} karakter."
            Return False
        End If

        Dim hashedPassword As String = ModKoneksi.HashPassword(rawPassword)
        acc.Kelas = If(acc.Kelas, "").Trim().ToUpper()

        If dbOnline Then
            Try
                Using conn As DbConnection = ModKoneksi.OpenConnection()
                    Using tx As DbTransaction = conn.BeginTransaction()
                        Try
                            Dim pUser As New Dictionary(Of String, Object) From {
                                {"prodi_id", acc.ProdiId},
                                {"name", acc.Nama},
                                {"email", acc.Email},
                                {"password", hashedPassword},
                                {"role", acc.Role.ToLower()}
                            }
                            Dim sqlUser = "INSERT INTO users (study_program_id, name, email, password_hash, role) " &
                                          "VALUES (@prodi_id, @name, @email, @password, @role)"
                            Using cmdUser As DbCommand = ModKoneksi.CreateCommand(sqlUser, conn, pUser)
                                cmdUser.Transaction = tx
                                cmdUser.ExecuteNonQuery()
                            End Using

                            Using cmdId As DbCommand = ModKoneksi.CreateCommand("SELECT LAST_INSERT_ID()", conn)
                                cmdId.Transaction = tx
                                acc.Id = Convert.ToInt64(cmdId.ExecuteScalar())
                            End Using

                            If acc.Role.ToLower() = "dosen" Then
                                Dim pDosen As New Dictionary(Of String, Object) From {
                                    {"user_id", acc.Id},
                                    {"nidn", acc.Nidn},
                                    {"gelar_depan", acc.GelarDepan},
                                    {"gelar_belakang", acc.GelarBelakang}
                                }
                                Dim sqlDosen = "INSERT INTO dosen_profiles (user_id, nidn, gelar_depan, gelar_belakang) " &
                                               "VALUES (@user_id, @nidn, @gelar_depan, @gelar_belakang)"
                                Using cmdDosen As DbCommand = ModKoneksi.CreateCommand(sqlDosen, conn, pDosen)
                                    cmdDosen.Transaction = tx
                                    cmdDosen.ExecuteNonQuery()
                                End Using
                            ElseIf acc.Role.ToLower() = "mahasiswa" Then
                                Dim pMhs As New Dictionary(Of String, Object) From {
                                    {"user_id", acc.Id},
                                    {"nim", acc.Nim},
                                    {"angkatan", acc.Angkatan},
                                    {"kelas", acc.Kelas}
                                }
                                Dim sqlMhs = "INSERT INTO mahasiswa_profiles (user_id, nim, angkatan, kelas) " &
                                             "VALUES (@user_id, @nim, @angkatan, @kelas)"
                                Using cmdMhs As DbCommand = ModKoneksi.CreateCommand(sqlMhs, conn, pMhs)
                                    cmdMhs.Transaction = tx
                                    cmdMhs.ExecuteNonQuery()
                                End Using
                            End If

                            tx.Commit()
                        Catch
                            tx.Rollback()
                            Throw
                        End Try
                    End Using
                End Using
            Catch ex As Exception
                errorMsg = "Gagal menyimpan akun ke database: " & ex.Message
                Return False
            End Try
        Else
            acc.Id = If(inMemoryAccounts.Count > 0, inMemoryAccounts.Max(Function(a) a.Id) + 1, 17)
        End If

        acc.PasswordHash = hashedPassword
        inMemoryAccounts.Add(acc)
        errorMsg = ""
        Return True
    End Function

    ''' <summary>
    ''' Memperbarui data akun (nama, email, prodi, profil) dan merubah password jika diisi.
    ''' </summary>
    Public Function UpdateAccount(acc As UserAccountModel, newPassword As String, ByRef errorMsg As String) As Boolean
        EnsureInitialized()

        Dim connErr As String = ""
        Dim dbOnline As Boolean = ModKoneksi.TestConnection(connErr)

        If IsEmailAlreadyUsed(acc.Email, acc.Id, dbOnline) Then
            errorMsg = "Email '" & acc.Email & "' sudah digunakan oleh akun lain."
            Return False
        End If

        Dim trimmedPassword As String = If(newPassword, "").Trim()
        Dim updatePassword As Boolean = Not String.IsNullOrEmpty(trimmedPassword)
        If updatePassword AndAlso trimmedPassword.Length < MinPasswordLength Then
            errorMsg = $"Kata sandi baru terlalu pendek. Gunakan minimal {MinPasswordLength} karakter."
            Return False
        End If
        Dim hashedPassword As String = If(updatePassword, ModKoneksi.HashPassword(trimmedPassword), acc.PasswordHash)
        acc.Kelas = If(acc.Kelas, "").Trim().ToUpper()

        If dbOnline Then
            Try
                Using conn As DbConnection = ModKoneksi.OpenConnection()
                    Using tx As DbTransaction = conn.BeginTransaction()
                        Try
                            Dim pUser As New Dictionary(Of String, Object) From {
                                {"id", acc.Id},
                                {"name", acc.Nama},
                                {"email", acc.Email},
                                {"prodi_id", acc.ProdiId}
                            }
                            Dim sqlUser As String
                            If updatePassword Then
                                pUser.Add("password", hashedPassword)
                                sqlUser = "UPDATE users SET name = @name, email = @email, study_program_id = @prodi_id, password_hash = @password WHERE id = @id"
                            Else
                                sqlUser = "UPDATE users SET name = @name, email = @email, study_program_id = @prodi_id WHERE id = @id"
                            End If
                            Using cmdUser As DbCommand = ModKoneksi.CreateCommand(sqlUser, conn, pUser)
                                cmdUser.Transaction = tx
                                cmdUser.ExecuteNonQuery()
                            End Using

                            If acc.Role.ToLower() = "dosen" Then
                                Dim pDosen As New Dictionary(Of String, Object) From {
                                    {"user_id", acc.Id},
                                    {"nidn", acc.Nidn},
                                    {"gelar_depan", acc.GelarDepan},
                                    {"gelar_belakang", acc.GelarBelakang}
                                }
                                Dim sqlDosen = "INSERT INTO dosen_profiles (user_id, nidn, gelar_depan, gelar_belakang) " &
                                               "VALUES (@user_id, @nidn, @gelar_depan, @gelar_belakang) " &
                                               "ON DUPLICATE KEY UPDATE nidn = @nidn, gelar_depan = @gelar_depan, gelar_belakang = @gelar_belakang"
                                Using cmdDosen As DbCommand = ModKoneksi.CreateCommand(sqlDosen, conn, pDosen)
                                    cmdDosen.Transaction = tx
                                    cmdDosen.ExecuteNonQuery()
                                End Using
                            ElseIf acc.Role.ToLower() = "mahasiswa" Then
                                Dim pMhs As New Dictionary(Of String, Object) From {
                                    {"user_id", acc.Id},
                                    {"nim", acc.Nim},
                                    {"angkatan", acc.Angkatan},
                                    {"kelas", acc.Kelas}
                                }
                                Dim sqlMhs = "INSERT INTO mahasiswa_profiles (user_id, nim, angkatan, kelas) " &
                                             "VALUES (@user_id, @nim, @angkatan, @kelas) " &
                                             "ON DUPLICATE KEY UPDATE nim = @nim, angkatan = @angkatan, kelas = @kelas"
                                Using cmdMhs As DbCommand = ModKoneksi.CreateCommand(sqlMhs, conn, pMhs)
                                    cmdMhs.Transaction = tx
                                    cmdMhs.ExecuteNonQuery()
                                End Using
                            End If

                            tx.Commit()
                        Catch
                            tx.Rollback()
                            Throw
                        End Try
                    End Using
                End Using
            Catch ex As Exception
                errorMsg = "Gagal memperbarui akun di database: " & ex.Message
                Return False
            End Try
        End If

        If updatePassword Then acc.PasswordHash = hashedPassword

        Dim existing = inMemoryAccounts.FirstOrDefault(Function(a) a.Id = acc.Id)
        If existing IsNot Nothing Then
            existing.Nama = acc.Nama
            existing.Email = acc.Email
            existing.ProdiId = acc.ProdiId
            existing.Prodi = acc.Prodi
            If updatePassword Then existing.PasswordHash = acc.PasswordHash
            existing.Nidn = acc.Nidn
            existing.GelarDepan = acc.GelarDepan
            existing.GelarBelakang = acc.GelarBelakang
            existing.Nim = acc.Nim
            existing.Angkatan = acc.Angkatan
            existing.Kelas = acc.Kelas
        End If

        errorMsg = ""
        Return True
    End Function

    ''' <summary>
    ''' Menonaktifkan akun (Soft Delete) tanpa menghapus data secara permanen.
    ''' </summary>
    Public Function SoftDeleteAccount(userId As Long, ByRef errorMsg As String) As Boolean
        EnsureInitialized()

        Try
            Dim p As New Dictionary(Of String, Object) From {{"user_id", userId}}
            ModKoneksi.ExecuteNonQuery("UPDATE users SET is_deleted = 1 WHERE id = @user_id", p)
        Catch ex As Exception
            errorMsg = "Gagal menonaktifkan akun di database: " & ex.Message
            Return False
        End Try

        Dim target = inMemoryAccounts.FirstOrDefault(Function(a) a.Id = userId)
        If target IsNot Nothing Then
            target.IsDeleted = True
        End If

        errorMsg = ""
        Return True
    End Function

    ''' <summary>
    ''' Mengaktifkan kembali akun yang dinonaktifkan (Restore dari soft delete).
    ''' </summary>
    Public Function RestoreAccount(userId As Long, ByRef errorMsg As String) As Boolean
        EnsureInitialized()

        Try
            Dim p As New Dictionary(Of String, Object) From {{"user_id", userId}}
            ModKoneksi.ExecuteNonQuery("UPDATE users SET is_deleted = 0 WHERE id = @user_id", p)
        Catch ex As Exception
            errorMsg = "Gagal memulihkan akun di database: " & ex.Message
            Return False
        End Try

        Dim target = inMemoryAccounts.FirstOrDefault(Function(a) a.Id = userId)
        If target IsNot Nothing Then
            target.IsDeleted = False
        End If

        errorMsg = ""
        Return True
    End Function

    ''' <summary>
    ''' Fitur delete admin strictly soft delete.
    ''' </summary>
    Public Function DeleteAccount(userId As Long, ByRef errorMsg As String) As Boolean
        Return SoftDeleteAccount(userId, errorMsg)
    End Function

    ''' <summary>
    ''' Autentikasi offline jika database server tidak aktif.
    ''' </summary>
    Public Function AuthenticateOffline(emailOrUser As String, password As String) As UserAccountModel
        EnsureInitialized()
        Dim trimmedEmail = emailOrUser.Trim()
        Dim found = inMemoryAccounts.FirstOrDefault(Function(a) (a.Email.Equals(trimmedEmail, StringComparison.OrdinalIgnoreCase) OrElse a.Nama.Equals(trimmedEmail, StringComparison.OrdinalIgnoreCase)) AndAlso ModKoneksi.VerifyPassword(password, a.PasswordHash))
        Return found
    End Function

    ''' <summary>
    ''' Mendapatkan nama prodi berdasarkan ID
    ''' </summary>
    Public Function GetProdiName(id As Integer) As String
        Select Case id
            Case 1 : Return "Teknik Informatika"
            Case 2 : Return "Teknik Multimedia dan Jaringan"
            Case 3 : Return "Teknik Multimedia Digital"
            Case 4 : Return "Rekayasa Keamanan Siber"
            Case Else : Return "Umum"
        End Select
    End Function

    ''' <summary>
    ''' Mendapatkan ID prodi berdasarkan nama
    ''' </summary>
    Public Function GetProdiId(name As String) As Integer
        Select Case name.Trim().ToLower()
            Case "teknik informatika" : Return 1
            Case "teknik multimedia dan jaringan" : Return 2
            Case "teknik multimedia digital" : Return 3
            Case "rekayasa keamanan siber" : Return 4
            Case Else : Return 1
        End Select
    End Function

End Module

