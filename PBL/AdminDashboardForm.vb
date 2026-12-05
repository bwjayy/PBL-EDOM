Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Linq
Imports System.Windows.Forms

Public Class AdminDashboardForm

    Private ReadOnly colorNavy As Color = Color.FromArgb(10, 37, 88)
    Private ReadOnly colorNavyHover As Color = Color.FromArgb(14, 48, 112)
    Private ReadOnly colorBorder As Color = Color.FromArgb(226, 232, 240)
    Private ReadOnly colorMuted As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly colorDark As Color = Color.FromArgb(15, 23, 42)
    Private ReadOnly colorBlue As Color = Color.FromArgb(37, 99, 235)
    Private ReadOnly colorBlueBg As Color = Color.FromArgb(239, 246, 255)

    Private currentTab As String = "DOSEN" ' "DOSEN" atau "MAHASISWA"
    Private dtSource As DataTable = Nothing
    Private searchFocused As Boolean = False
    Private lblEdomLockStatus As Label
    Private lblEdomLockDescription As Label
    Private btnEdomLock As Button

    ' State & Komponen Manajemen Akun
    Private currentMenu As String = "DASHBOARD" ' "DASHBOARD", "MANAJEMEN_AKUN", atau "KELOLA_SOAL"
    Private akunCurrentRoleFilter As String = "ALL" ' "ALL", "DOSEN", "MAHASISWA", atau "NONAKTIF"
    Private akunSearchFocused As Boolean = False

    ' State & Komponen Kelola Soal Kuisioner
    Private pnlContentSoal As Panel
    Private pnlSoalKpiRow As Panel
    Private cardSoalTotal As Panel
    Private lblSoalTotalValue As Label
    Private cardSoalAktif As Panel
    Private lblSoalAktifValue As Label
    Private cardSoalKategori As Panel
    Private lblSoalKategoriValue As Label

    Private pnlSoalTableCard As Panel
    Private pnlSoalHeaderRow As Panel
    Private lblSoalTableTitle As Label
    Private lblSoalTableSub As Label
    Private btnTambahSoal As Button

    Private pnlSoalFilterToolbar As Panel
    Private btnSoalTabAll As Button
    Private btnSoalTabPedagogik As Button
    Private btnSoalTabProfesional As Button
    Private btnSoalTabKepribadian As Button
    Private btnSoalTabSosial As Button

    Private pnlSoalSearchBox As Panel
    Private txtSoalSearch As TextBox
    Private dgvSoal As DataGridView

    Private soalCurrentCategoryFilter As Integer = 0
    Private soalSearchFocused As Boolean = False

    Private Sub AdminDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblSidebarUserName.Text = If(UserSession.IsLoggedIn AndAlso Not String.IsNullOrWhiteSpace(UserSession.Nama), UserSession.Nama, "Admin")
        lblSidebarUserRole.Text = "admin"
        lblBadgeProdi.Visible = False

        PopulateProdiFilter()
        InitManajemenAkunView()
        InitKelolaSoalView()
        SetupEdomLockControls()
        RefreshEdomLockStatus()
        ApplyControlRegions()
        SwitchMenu("DASHBOARD")
        AturLayoutResponsif()
    End Sub

    Private Sub SetupEdomLockControls()
        Dim lockCard As New Panel With {
            .Name = "pnlEdomLock", .BackColor = Color.White, .Left = 0, .Top = 132,
            .Height = 72, .Width = pnlContent.Width - 1, .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        lblEdomLockStatus = New Label With {
            .AutoSize = False, .Location = New Point(18, 10), .Size = New Size(300, 22),
            .Font = New Font("Segoe UI Semibold", 9.0!, FontStyle.Bold), .ForeColor = colorDark
        }
        lblEdomLockDescription = New Label With {
            .AutoSize = False, .Location = New Point(18, 34), .Size = New Size(Math.Max(200, lockCard.Width - 36), 24),
            .Font = New Font("Segoe UI", 8.0!), .ForeColor = colorMuted
        }
        Dim scale As Single = Math.Max(1.0F, btnTabDosen.Height / 32.0F)
        btnEdomLock = New Button With {
            .Name = "btnEdomLock", .Text = "Kunci EDOM",
            .Size = New Size(CInt(Math.Round(102 * scale)), btnTabDosen.Height),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left, .FlatStyle = FlatStyle.Flat,
            .BackColor = Color.FromArgb(185, 28, 28), .ForeColor = Color.White,
            .Font = btnTabDosen.Font, .Cursor = Cursors.Hand
        }
        btnEdomLock.FlatAppearance.BorderSize = 0
        AddHandler btnEdomLock.Click, AddressOf btnEdomLock_Click
        lockCard.Controls.Add(lblEdomLockStatus)
        lockCard.Controls.Add(lblEdomLockDescription)
        pnlContent.Controls.Add(lockCard)
        lockCard.BringToFront()
        pnlTableToolbar.Controls.Add(btnEdomLock)
        btnEdomLock.BringToFront()
        cmbFilterProdi.DropDownWidth = Math.Max(cmbFilterProdi.Width, CInt(Math.Round(220 * scale)))
        pnlTableCard.Top = 218
        pnlContent.Height = Math.Max(pnlContent.Height, pnlTableCard.Bottom + 24)
    End Sub

    Private Sub RefreshEdomLockStatus()
        Try
            Dim studyProgramId = GetSelectedStudyProgramId()
            If studyProgramId <= 0 Then
                lblEdomLockStatus.Text = "Pilih program studi"
                lblEdomLockStatus.ForeColor = colorMuted
                lblEdomLockDescription.Text = "Pilih program studi pada filter untuk melihat atau mengubah status EDOM."
                btnEdomLock.Enabled = False
                Return
            End If

            Dim locked = EdomLockService.IsLocked(studyProgramId)
            lblEdomLockStatus.Text = If(locked, "EDOM TERKUNCI", "EDOM TERBUKA")
            lblEdomLockStatus.ForeColor = If(locked, Color.FromArgb(185, 28, 28), Color.FromArgb(5, 150, 105))
            lblEdomLockDescription.Text = If(locked, "Mahasiswa tidak dapat mengisi atau mengirim evaluasi.", "Pengisian EDOM masih dibuka untuk mahasiswa prodi ini.")
            btnEdomLock.Text = If(locked, "Buka Kembali", "Kunci EDOM")
            btnEdomLock.BackColor = If(locked, colorNavy, Color.FromArgb(185, 28, 28))
            btnEdomLock.Enabled = String.Equals(UserSession.Role, "admin", StringComparison.OrdinalIgnoreCase)
        Catch ex As Exception
            lblEdomLockStatus.Text = "Status EDOM tidak tersedia"
            lblEdomLockDescription.Text = "Periksa koneksi database dan pastikan tabel edom_settings sudah dibuat."
            btnEdomLock.Enabled = False
        End Try
    End Sub

    Private Sub btnEdomLock_Click(sender As Object, e As EventArgs)
        If Not String.Equals(UserSession.Role, "admin", StringComparison.OrdinalIgnoreCase) Then Return
        Try
            Dim studyProgramId = GetSelectedStudyProgramId()
            If studyProgramId <= 0 Then
                MessageBox.Show("Pilih satu program studi terlebih dahulu.", "Program Studi Belum Dipilih", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim currentlyLocked = EdomLockService.IsLocked(studyProgramId)
            Dim nextLocked = Not currentlyLocked
            Dim message = If(nextLocked,
                "Kunci pengisian EDOM untuk seluruh mahasiswa program studi ini?",
                "Buka kembali pengisian EDOM untuk mahasiswa program studi ini?")
            If MessageBox.Show(message, "Konfirmasi Penguncian EDOM", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return

            EdomLockService.SetLocked(studyProgramId, nextLocked)
            RefreshEdomLockStatus()
            MessageBox.Show(If(nextLocked, "Pengisian EDOM berhasil dikunci.", "Pengisian EDOM berhasil dibuka kembali."), "Status EDOM", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Status EDOM gagal diperbarui. Pastikan database dan tabel edom_settings tersedia." & vbCrLf & ex.Message,
                            "Gagal Mengubah Status", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetSelectedStudyProgramId() As Integer
        If cmbFilterProdi.SelectedIndex <= 0 OrElse cmbFilterProdi.SelectedItem Is Nothing Then Return 0

        Try
            Dim parameters As New Dictionary(Of String, Object) From {
                {"name", cmbFilterProdi.SelectedItem.ToString()}
            }
            Dim result = ModKoneksi.ExecuteScalar("SELECT id FROM study_programs WHERE name = @name", parameters)
            If result IsNot Nothing AndAlso result IsNot DBNull.Value Then Return Convert.ToInt32(result)
        Catch
        End Try

        Select Case cmbFilterProdi.SelectedItem.ToString().Trim().ToLower()
            Case "teknik informatika" : Return 1
            Case "teknik multimedia dan jaringan" : Return 2
            Case "teknik multimedia digital" : Return 3
            Case "rekayasa keamanan siber" : Return 4
            Case Else : Return 0
        End Select
    End Function

    Private Sub PopulateProdiFilter()
        cmbFilterProdi.Items.Clear()
        cmbFilterProdi.Items.Add("Semua Program Studi")

        Try
            Dim dtProdi As DataTable = ModKoneksi.ExecuteQuery("SELECT name FROM study_programs ORDER BY id ASC")
            If dtProdi IsNot Nothing AndAlso dtProdi.Rows.Count > 0 Then
                For Each r As DataRow In dtProdi.Rows
                    cmbFilterProdi.Items.Add(r("name").ToString())
                Next
            Else
                cmbFilterProdi.Items.AddRange(New Object() {
                    "Teknik Informatika",
                    "Teknik Multimedia dan Jaringan",
                    "Teknik Multimedia Digital",
                    "Rekayasa Keamanan Siber"
                })
            End If
        Catch
            cmbFilterProdi.Items.AddRange(New Object() {
                "Teknik Informatika",
                "Teknik Multimedia dan Jaringan",
                "Teknik Multimedia Digital",
                "Rekayasa Keamanan Siber"
            })
        End Try

        cmbFilterProdi.SelectedIndex = 0
    End Sub

    Private Sub ApplyControlRegions()
        btnNavDashboard.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnNavDashboard.Width, btnNavDashboard.Height), 8))
        btnNavManajemenAkun.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnNavManajemenAkun.Width, btnNavManajemenAkun.Height), 8))
        If btnNavKelolaSoal IsNot Nothing Then
            btnNavKelolaSoal.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnNavKelolaSoal.Width, btnNavKelolaSoal.Height), 8))
        End If

        btnLogout.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnLogout.Width, btnLogout.Height), 6))
        If lblBadgeProdi.Visible Then
            lblBadgeProdi.Region = New Region(GetRoundedPath(New Rectangle(0, 0, lblBadgeProdi.Width, lblBadgeProdi.Height), 8))
        End If
        UpdateToolbarRegions()

        If btnTambahAkun IsNot Nothing Then
            btnTambahAkun.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnTambahAkun.Width, btnTambahAkun.Height), 6))
        End If
        If btnAkunTabAll IsNot Nothing Then
            btnAkunTabAll.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnAkunTabAll.Width, btnAkunTabAll.Height), 6))
            btnAkunTabDosen.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnAkunTabDosen.Width, btnAkunTabDosen.Height), 6))
            btnAkunTabMahasiswa.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnAkunTabMahasiswa.Width, btnAkunTabMahasiswa.Height), 6))
            If btnAkunTabNonaktif IsNot Nothing Then
                btnAkunTabNonaktif.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnAkunTabNonaktif.Width, btnAkunTabNonaktif.Height), 6))
            End If
        End If
        If pnlAkunSearchBox IsNot Nothing Then
            pnlAkunSearchBox.Region = New Region(GetRoundedPath(New Rectangle(0, 0, pnlAkunSearchBox.Width, pnlAkunSearchBox.Height), 6))
        End If

        If btnTambahSoal IsNot Nothing Then
            btnTambahSoal.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnTambahSoal.Width, btnTambahSoal.Height), 6))
        End If
        If btnSoalTabAll IsNot Nothing Then
            btnSoalTabAll.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnSoalTabAll.Width, btnSoalTabAll.Height), 6))
            btnSoalTabPedagogik.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnSoalTabPedagogik.Width, btnSoalTabPedagogik.Height), 6))
            btnSoalTabProfesional.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnSoalTabProfesional.Width, btnSoalTabProfesional.Height), 6))
            btnSoalTabKepribadian.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnSoalTabKepribadian.Width, btnSoalTabKepribadian.Height), 6))
            btnSoalTabSosial.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnSoalTabSosial.Width, btnSoalTabSosial.Height), 6))
        End If
        If pnlSoalSearchBox IsNot Nothing Then
            pnlSoalSearchBox.Region = New Region(GetRoundedPath(New Rectangle(0, 0, pnlSoalSearchBox.Width, pnlSoalSearchBox.Height), 6))
        End If
    End Sub

    Private Sub UpdateToolbarRegions()
        btnTabDosen.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnTabDosen.Width, btnTabDosen.Height), 6))
        btnTabMahasiswa.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnTabMahasiswa.Width, btnTabMahasiswa.Height), 6))
        If btnEdomLock IsNot Nothing Then
            btnEdomLock.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnEdomLock.Width, btnEdomLock.Height), 6))
        End If
        btnRefresh.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnRefresh.Width, btnRefresh.Height), 6))
        pnlSearchBox.Region = New Region(GetRoundedPath(New Rectangle(0, 0, pnlSearchBox.Width, pnlSearchBox.Height), 6))
    End Sub

    ' Navigasi Menu Sidebar
    Private Sub btnNavDashboard_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click
        SwitchMenu("DASHBOARD")
    End Sub

    Private Sub btnNavManajemenAkun_Click(sender As Object, e As EventArgs) Handles btnNavManajemenAkun.Click
        SwitchMenu("MANAJEMEN_AKUN")
    End Sub

    Private Sub btnNavKelolaSoal_Click(sender As Object, e As EventArgs) Handles btnNavKelolaSoal.Click
        SwitchMenu("KELOLA_SOAL")
    End Sub

    Public Sub SwitchMenu(menu As String)
        currentMenu = menu
        If menu = "DASHBOARD" Then
            btnNavDashboard.BackColor = colorNavy
            btnNavDashboard.ForeColor = Color.White
            btnNavManajemenAkun.BackColor = Color.Transparent
            btnNavManajemenAkun.ForeColor = colorMuted
            If btnNavKelolaSoal IsNot Nothing Then
                btnNavKelolaSoal.BackColor = Color.Transparent
                btnNavKelolaSoal.ForeColor = colorMuted
            End If

            pnlContent.Visible = True
            If pnlContentAkun IsNot Nothing Then pnlContentAkun.Visible = False
            If pnlContentSoal IsNot Nothing Then pnlContentSoal.Visible = False

            lblBreadcrumbTitle.Text = "Dashboard Admin - Monitoring Prodi"
            lblBreadcrumbSub.Text = "Selamat datang, " & lblSidebarUserName.Text & " (Monitoring seluruh sivitas akademika)"
            SwitchTab(currentTab)
        ElseIf menu = "MANAJEMEN_AKUN" Then
            btnNavManajemenAkun.BackColor = colorNavy
            btnNavManajemenAkun.ForeColor = Color.White
            btnNavDashboard.BackColor = Color.Transparent
            btnNavDashboard.ForeColor = colorMuted
            If btnNavKelolaSoal IsNot Nothing Then
                btnNavKelolaSoal.BackColor = Color.Transparent
                btnNavKelolaSoal.ForeColor = colorMuted
            End If

            pnlContent.Visible = False
            If pnlContentAkun IsNot Nothing Then pnlContentAkun.Visible = True
            If pnlContentSoal IsNot Nothing Then pnlContentSoal.Visible = False

            lblBreadcrumbTitle.Text = "Manajemen Akun - Sistem EDOM"
            lblBreadcrumbSub.Text = "Kelola kredensial, buat akun baru, ubah kata sandi, dan hapus akun sivitas akademika"
            LoadDataAkun()
        ElseIf menu = "KELOLA_SOAL" Then
            If btnNavKelolaSoal IsNot Nothing Then
                btnNavKelolaSoal.BackColor = colorNavy
                btnNavKelolaSoal.ForeColor = Color.White
            End If
            btnNavDashboard.BackColor = Color.Transparent
            btnNavDashboard.ForeColor = colorMuted
            btnNavManajemenAkun.BackColor = Color.Transparent
            btnNavManajemenAkun.ForeColor = colorMuted

            pnlContent.Visible = False
            If pnlContentAkun IsNot Nothing Then pnlContentAkun.Visible = False
            If pnlContentSoal IsNot Nothing Then pnlContentSoal.Visible = True

            lblBreadcrumbTitle.Text = "Kelola Soal Kuisioner - Instrumen EDOM"
            lblBreadcrumbSub.Text = "Kelola bank soal evaluasi dosen secara dinamis: tambah, ubah, dan hapus butir pernyataan"
            LoadDataSoal()
        End If
        AturLayoutResponsif()
    End Sub

    ''' <summary>
    ''' Berpindah tab antara Data Dosen dan Data Mahasiswa
    ''' </summary>
    Private Sub SwitchTab(tab As String)
        currentTab = tab
        If tab = "DOSEN" Then
            btnTabDosen.BackColor = colorNavy
            btnTabDosen.ForeColor = Color.White
            btnTabDosen.FlatAppearance.BorderSize = 0

            btnTabMahasiswa.BackColor = Color.White
            btnTabMahasiswa.ForeColor = colorMuted
            btnTabMahasiswa.FlatAppearance.BorderSize = 1

            lblTableTitle.Text = "Daftar Seluruh Dosen"
            lblTableSub.Text = "Data seluruh dosen lintas program studi aktif"
            LoadDataDosen()
        Else
            btnTabMahasiswa.BackColor = colorNavy
            btnTabMahasiswa.ForeColor = Color.White
            btnTabMahasiswa.FlatAppearance.BorderSize = 0

            btnTabDosen.BackColor = Color.White
            btnTabDosen.ForeColor = colorMuted
            btnTabDosen.FlatAppearance.BorderSize = 1

            lblTableTitle.Text = "Daftar Seluruh Mahasiswa"
            lblTableSub.Text = "Data seluruh mahasiswa terdaftar lintas program studi"
            LoadDataMahasiswa()
        End If
    End Sub

    Private Sub LoadDataDosen()
        dgvAdminData.Columns.Clear()
        dgvAdminData.AutoGenerateColumns = False
        dgvAdminData.RowTemplate.Height = 46

        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "NO", .Width = 45, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNidn", .HeaderText = "NIDN", .Width = 105, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNama", .HeaderText = "NAMA LENGKAP & GELAR", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 34.0!})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProdi", .HeaderText = "PROGRAM STUDI", .Width = 150})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMatkul", .HeaderText = "MATKUL & KELAS", .Width = 128, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colEmail", .HeaderText = "EMAIL KAMPUS", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 30.0!})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatus", .HeaderText = "STATUS", .Width = 85, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})

        RefreshTotalKelasKpi()
        RefreshMahasiswaKpi()

        Try
            Dim offeringSummary = EdomEvaluationRepository.GetOfferingSummaryByDosen()
            Dim sql As String =
                "SELECT u.id, u.name, dp.nidn, dp.gelar_depan, dp.gelar_belakang, u.email, " &
                "       COALESCE(sp.name, 'Umum') AS prodi_name " &
                "FROM users u " &
                "INNER JOIN dosen_profiles dp ON u.id = dp.user_id " &
                "LEFT JOIN study_programs sp ON u.study_program_id = sp.id " &
                "WHERE u.role = 'dosen' AND COALESCE(u.is_deleted, 0) = 0 " &
                "ORDER BY u.name ASC"

            Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim no As Integer = 1
                For Each r As DataRow In dt.Rows
                    Dim dosenId As Long = Convert.ToInt64(r("id"))
                    Dim gelarD As String = If(IsDBNull(r("gelar_depan")), "", r("gelar_depan").ToString().Trim())
                    Dim gelarB As String = If(IsDBNull(r("gelar_belakang")), "", r("gelar_belakang").ToString().Trim())
                    Dim namaLengkap As String = r("name").ToString()
                    If Not String.IsNullOrEmpty(gelarD) Then namaLengkap = gelarD & " " & namaLengkap
                    If Not String.IsNullOrEmpty(gelarB) Then namaLengkap = namaLengkap & ", " & gelarB

                    Dim nidn As String = If(IsDBNull(r("nidn")), "-", r("nidn").ToString())
                    Dim email As String = r("email").ToString()
                    Dim prodi As String = r("prodi_name").ToString()
                    Dim matkulSummary As String = If(offeringSummary.ContainsKey(dosenId), offeringSummary(dosenId), "Belum diatur")
                    dgvAdminData.Rows.Add(no, nidn, namaLengkap, prodi, matkulSummary, email, "Aktif")
                    no += 1
                Next
                lblKpi1Value.Text = dt.Rows.Count.ToString() & " Dosen"
                FilterData()
                Return
            End If
        Catch ex As Exception
        End Try

        ' Fallback mock data jika database belum terkoneksi
        Dim mockDosen = {
            New Object() {1, "-", "Anggi Mardiyono", "Teknik Informatika", "1 MK (1 Kelas)", "anggi.mardiyono@pnj.ac.id", "Aktif"},
            New Object() {2, "0014088202", "Anita Hidayati, S.Kom., M.Kom.", "Teknik Informatika", "1 MK (1 Kelas)", "anita.hidayati@pnj.ac.id", "Aktif"},
            New Object() {3, "0022037901", "Asep Taufik Muharram, S.T., M.Kom.", "Teknik Informatika", "1 MK (1 Kelas)", "asep.taufik@pnj.ac.id", "Aktif"},
            New Object() {4, "0012057801", "Dr. Bambang Warsuta, S.Kom., M.T.", "Teknik Informatika", "1 MK (1 Kelas)", "bambang.warsuta@pnj.ac.id", "Aktif"},
            New Object() {5, "0018098503", "Chairul Fikri, S.T., M.Sc.", "Teknik Informatika", "1 MK (1 Kelas)", "chairul.fikri@pnj.ac.id", "Aktif"},
            New Object() {6, "0025118704", "Defiana Arnaldy, S.Kom., M.Si.", "Teknik Informatika", "1 MK (1 Kelas)", "defiana.arnaldy@pnj.ac.id", "Aktif"},
            New Object() {7, "-", "Fajar Septian", "Teknik Informatika", "1 MK (1 Kelas)", "fajar.septian@pnj.ac.id", "Aktif"},
            New Object() {8, "-", "Iwan Sonjaya", "Teknik Informatika", "1 MK (1 Kelas)", "iwan.sonjaya@pnj.ac.id", "Aktif"},
            New Object() {9, "-", "Risna Sari", "Teknik Informatika", "1 MK (1 Kelas)", "risna.sari@pnj.ac.id", "Aktif"},
            New Object() {10, "-", "Rizki Elisa Nalawati", "Teknik Informatika", "1 MK (1 Kelas)", "rizki.elisa@pnj.ac.id", "Aktif"}
        }
        For Each r In mockDosen
            dgvAdminData.Rows.Add(r)
        Next
        lblKpi1Value.Text = mockDosen.Length.ToString() & " Dosen"
        FilterData()
    End Sub

    Private Sub RefreshTotalKelasKpi()
        Try
            Dim totalKelas = EdomEvaluationRepository.GetTotalOfferingsCount()
            lblKpi3Value.Text = totalKelas.ToString() & " Kelas Aktif"
            lblKpi3Sub.Text = "Semester 2026/2027 Ganjil"
        Catch
            lblKpi3Value.Text = "- Kelas Aktif"
            lblKpi3Sub.Text = "Menunggu koneksi database"
        End Try
    End Sub

    Private Sub UpdateMahasiswaKpi(totalMhs As Integer, selesaiMhs As Integer)
        lblKpi2Value.Text = totalMhs.ToString() & " Mahasiswa"
        If totalMhs <= 0 Then
            lblKpi2Sub.Text = "Belum ada mahasiswa aktif"
            lblKpi2Sub.ForeColor = colorMuted
            Return
        End If

        Dim pct As Integer = CInt(Math.Round((selesaiMhs * 100.0) / totalMhs))
        lblKpi2Sub.Text = $"{pct}% ({selesaiMhs}/{totalMhs}) telah menyelesaikan EDOM"
        lblKpi2Sub.ForeColor = If(pct > 0, Color.FromArgb(4, 120, 87), colorMuted)
    End Sub

    Private Sub RefreshMahasiswaKpi()
        Try
            EdomEvaluationRepository.EnsureTablesReady()
            Dim sql As String =
                "SELECT COUNT(*) AS total_mhs, " &
                "       COALESCE(SUM(CASE WHEN total_mk > 0 AND terisi_mk >= total_mk THEN 1 ELSE 0 END), 0) AS selesai_mhs " &
                "FROM (" &
                "    SELECT u.id, " &
                "           (SELECT COUNT(*) FROM course_offerings co " &
                "            WHERE co.study_program_id = u.study_program_id " &
                "              AND co.semester = '2026/2027 Ganjil') AS total_mk, " &
                "           (SELECT COUNT(DISTINCT a.offering_id) " &
                "            FROM edom_answers a " &
                "            INNER JOIN course_offerings co ON co.id = a.offering_id " &
                "            WHERE a.mahasiswa_id = u.id " &
                "              AND co.study_program_id = u.study_program_id " &
                "              AND co.semester = '2026/2027 Ganjil') AS terisi_mk " &
                "    FROM users u " &
                "    INNER JOIN mahasiswa_profiles mp ON u.id = mp.user_id " &
                "    WHERE u.role = 'mahasiswa' AND COALESCE(u.is_deleted, 0) = 0" &
                ") t"

            Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim r = dt.Rows(0)
                Dim totalMhs As Integer = If(IsDBNull(r("total_mhs")), 0, Convert.ToInt32(r("total_mhs")))
                Dim selesaiMhs As Integer = If(IsDBNull(r("selesai_mhs")), 0, Convert.ToInt32(r("selesai_mhs")))
                UpdateMahasiswaKpi(totalMhs, selesaiMhs)
                Return
            End If
        Catch
        End Try

        lblKpi2Value.Text = "- Mahasiswa"
        lblKpi2Sub.Text = "Menunggu koneksi database"
        lblKpi2Sub.ForeColor = colorMuted
    End Sub

    Private Sub LoadDataMahasiswa()
        dgvAdminData.Columns.Clear()
        dgvAdminData.AutoGenerateColumns = False
        dgvAdminData.RowTemplate.Height = 46

        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNo", .HeaderText = "NO", .Width = 45, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNim", .HeaderText = "NIM", .Width = 110, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colNama", .HeaderText = "NAMA MAHASISWA", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 36.0!})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colProdi", .HeaderText = "PROGRAM STUDI", .Width = 150})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAngkatan", .HeaderText = "ANGKATAN", .Width = 85, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colEmail", .HeaderText = "EMAIL KAMPUS", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 34.0!})
        dgvAdminData.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colStatusEdom", .HeaderText = "STATUS EDOM", .Width = 110, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})

        RefreshTotalKelasKpi()

        Try
            EdomEvaluationRepository.EnsureTablesReady()
            Dim sql As String =
                "SELECT u.id, u.name, mp.nim, mp.angkatan, u.email, " &
                "       COALESCE(sp.name, 'Umum') AS prodi_name, " &
                "       (SELECT COUNT(*) FROM course_offerings co " &
                "        WHERE co.study_program_id = u.study_program_id " &
                "          AND co.semester = '2026/2027 Ganjil') AS total_mk, " &
                "       (SELECT COUNT(DISTINCT a.offering_id) " &
                "        FROM edom_answers a " &
                "        INNER JOIN course_offerings co ON co.id = a.offering_id " &
                "        WHERE a.mahasiswa_id = u.id " &
                "          AND co.study_program_id = u.study_program_id " &
                "          AND co.semester = '2026/2027 Ganjil') AS terisi_mk " &
                "FROM users u " &
                "INNER JOIN mahasiswa_profiles mp ON u.id = mp.user_id " &
                "LEFT JOIN study_programs sp ON u.study_program_id = sp.id " &
                "WHERE u.role = 'mahasiswa' AND COALESCE(u.is_deleted, 0) = 0 " &
                "ORDER BY u.name ASC"

            Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql)
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                Dim no As Integer = 1
                Dim selesaiMhs As Integer = 0
                For Each r As DataRow In dt.Rows
                    Dim nim As String = If(IsDBNull(r("nim")), "-", r("nim").ToString())
                    Dim angkatan As String = If(IsDBNull(r("angkatan")), "-", r("angkatan").ToString())
                    Dim nama As String = r("name").ToString()
                    Dim email As String = r("email").ToString()
                    Dim prodi As String = r("prodi_name").ToString()
                    Dim totalMk As Integer = If(IsDBNull(r("total_mk")), 0, Convert.ToInt32(r("total_mk")))
                    Dim terisiMk As Integer = If(IsDBNull(r("terisi_mk")), 0, Convert.ToInt32(r("terisi_mk")))
                    Dim statusEdom As String
                    If totalMk = 0 Then
                        statusEdom = "Belum Ada MK"
                    ElseIf terisiMk >= totalMk Then
                        statusEdom = "Selesai"
                        selesaiMhs += 1
                    ElseIf terisiMk > 0 Then
                        statusEdom = "Belum Lengkap"
                    Else
                        statusEdom = "Belum Mengisi"
                    End If
                    dgvAdminData.Rows.Add(no, nim, nama, prodi, angkatan, email, statusEdom)
                    no += 1
                Next
                UpdateMahasiswaKpi(dt.Rows.Count, selesaiMhs)
                FilterData()
                Return
            End If
        Catch ex As Exception
        End Try

        ' Fallback mock data mahasiswa
        Dim mockMhs = {
            New Object() {1, "2207421035", "Muhammad Rahmat", "Teknik Informatika", "2022", "rahmat.ti@pnj.ac.id", "Selesai"},
            New Object() {2, "2207421001", "Ahmad Fauzi", "Teknik Multimedia dan Jaringan", "2022", "ahmad.fauzi@pnj.ac.id", "Selesai"},
            New Object() {3, "2207421002", "Bima Arya Prasetya", "Teknik Multimedia Digital", "2022", "bima.arya@pnj.ac.id", "Belum Lengkap"},
            New Object() {4, "2207421003", "Citra Kirana Lestari", "Rekayasa Keamanan Siber", "2022", "citra.lestari@pnj.ac.id", "Selesai"},
            New Object() {5, "2207421004", "Dinda Ayu Rahmawati", "Teknik Informatika", "2022", "dinda.ayu@pnj.ac.id", "Selesai"}
        }
        Dim mockSelesai As Integer = 0
        For Each r In mockMhs
            dgvAdminData.Rows.Add(r)
            If CStr(r(6)) = "Selesai" Then mockSelesai += 1
        Next
        UpdateMahasiswaKpi(mockMhs.Length, mockSelesai)
        FilterData()
    End Sub

    ' Filter Pencarian & Program Studi
    Private Sub FilterData()
        dgvAdminData.CurrentCell = Nothing
        Dim q As String = txtSearch.Text.Trim().ToLower()
        Dim selectedProdi As String = ""
        If cmbFilterProdi IsNot Nothing AndAlso cmbFilterProdi.SelectedIndex > 0 Then
            selectedProdi = cmbFilterProdi.SelectedItem.ToString().Trim().ToLower()
        End If

        Dim visibleNo As Integer = 1
        For Each row As DataGridViewRow In dgvAdminData.Rows
            Dim matchSearch As Boolean = String.IsNullOrEmpty(q)
            Dim matchProdi As Boolean = String.IsNullOrEmpty(selectedProdi)

            If Not matchSearch Then
                For i As Integer = 1 To row.Cells.Count - 1
                    If row.Cells(i).Value IsNot Nothing AndAlso row.Cells(i).Value.ToString().ToLower().Contains(q) Then
                        matchSearch = True
                        Exit For
                    End If
                Next
            End If

            If Not matchProdi Then
                If row.Cells("colProdi").Value IsNot Nothing AndAlso row.Cells("colProdi").Value.ToString().ToLower() = selectedProdi Then
                    matchProdi = True
                End If
            End If

            row.Visible = matchSearch AndAlso matchProdi
            If row.Visible Then
                row.Cells(0).Value = visibleNo
                visibleNo += 1
            End If
        Next
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        FilterData()
    End Sub

    Private Sub cmbFilterProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterProdi.SelectedIndexChanged
        FilterData()
        If btnEdomLock IsNot Nothing Then RefreshEdomLockStatus()
    End Sub

    Private Sub btnTabDosen_Click(sender As Object, e As EventArgs) Handles btnTabDosen.Click
        SwitchTab("DOSEN")
    End Sub

    Private Sub btnTabMahasiswa_Click(sender As Object, e As EventArgs) Handles btnTabMahasiswa.Click
        SwitchTab("MAHASISWA")
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        If currentMenu = "DASHBOARD" Then
            SwitchTab(currentTab)
        ElseIf currentMenu = "MANAJEMEN_AKUN" Then
            LoadDataAkun()
        ElseIf currentMenu = "KELOLA_SOAL" Then
            LoadDataSoal()
        End If
        MessageBox.Show("Data berhasil diperbarui dari server.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub txtSearch_Enter(sender As Object, e As EventArgs) Handles txtSearch.Enter
        searchFocused = True
        pnlSearchBox.Invalidate()
    End Sub

    Private Sub txtSearch_Leave(sender As Object, e As EventArgs) Handles txtSearch.Leave
        searchFocused = False
        pnlSearchBox.Invalidate()
    End Sub

    Private Sub pnlSearchBox_Paint(sender As Object, e As PaintEventArgs) Handles pnlSearchBox.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnlSearchBox.Width - 1, pnlSearchBox.Height - 1)
        Dim bdrColor As Color = If(searchFocused, colorNavy, colorBorder)
        Using path As GraphicsPath = GetRoundedPath(rect, 6), penBdr As New Pen(bdrColor, If(searchFocused, 1.5!, 1.0!))
            e.Graphics.DrawPath(penBdr, path)
        End Using
    End Sub

    ' Paint events
    Private Sub pnlSidebar_Paint(sender As Object, e As PaintEventArgs) Handles pnlSidebar.Paint
        Using penBdr As New Pen(colorBorder, 1.0!)
            e.Graphics.DrawLine(penBdr, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height)
        End Using
    End Sub

    Private Sub pnlTopbar_Paint(sender As Object, e As PaintEventArgs) Handles pnlTopbar.Paint
        Using penBdr As New Pen(colorBorder, 1.0!)
            e.Graphics.DrawLine(penBdr, 0, pnlTopbar.Height - 1, pnlTopbar.Width, pnlTopbar.Height - 1)
        End Using
    End Sub

    Private Sub pnlUserCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlUserCard.Paint
        Using penBdr As New Pen(colorBorder, 1.0!)
            e.Graphics.DrawLine(penBdr, 0, 0, pnlUserCard.Width, 0)
        End Using
    End Sub

    Private Sub picSidebarLogo_Paint(sender As Object, e As PaintEventArgs) Handles picSidebarLogo.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(1, 1, picSidebarLogo.Width - 3, picSidebarLogo.Height - 3)
        Using path As GraphicsPath = GetRoundedPath(rect, 8), br As New SolidBrush(colorNavy)
            e.Graphics.FillPath(br, path)
        End Using
        Using fontLogo As New Font("Segoe UI", 13.0!, FontStyle.Bold), brWhite As New SolidBrush(Color.White)
            e.Graphics.DrawString("E", fontLogo, brWhite, rect, New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center})
        End Using
    End Sub

    Private Sub picUserAvatar_Paint(sender As Object, e As PaintEventArgs) Handles picUserAvatar.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(1, 1, picUserAvatar.Width - 3, picUserAvatar.Height - 3)
        Using brBg As New SolidBrush(colorNavy)
            e.Graphics.FillEllipse(brBg, rect)
        End Using
        Dim initials As String = If(UserSession.IsLoggedIn, UserSession.GetInitials(), "AD")
        Using fontAvatar As New Font("Segoe UI Semibold", 9.0!, FontStyle.Bold), brText As New SolidBrush(Color.White)
            e.Graphics.DrawString(initials, fontAvatar, brText, rect, New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center})
        End Using
    End Sub

    Private Sub ModernCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlTableCard.Paint, cardDosen.Paint, cardMhs.Paint, cardKelas.Paint
        Dim pnl = CType(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Using path As GraphicsPath = GetRoundedPath(rect, 10), br As New SolidBrush(Color.White), penBdr As New Pen(colorBorder, 1.0!)
            e.Graphics.FillPath(br, path)
            e.Graphics.DrawPath(penBdr, path)
        End Using
    End Sub

    ' Responsive Layout
    Private Sub AdminDashboardForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize, pnlScrollBody.Resize
        AturLayoutResponsif()
    End Sub

    Private Sub AturLayoutResponsif()
        If pnlContent Is Nothing OrElse pnlScrollBody Is Nothing OrElse btnTabDosen Is Nothing OrElse cmbFilterProdi Is Nothing Then Return
        Dim scale As Single = Math.Max(1.0F, btnTabDosen.Height / 32.0F)
        Dim marginX As Integer = CInt(Math.Round(32 * scale))
        Dim gap As Integer = CInt(Math.Round(8 * scale))
        Dim padX As Integer = pnlTableToolbar.Left * 2
        Dim minSearchW As Integer = CInt(Math.Round(168 * scale))
        Dim maxSearchW As Integer = CInt(Math.Round(236 * scale))

        ' Posisikan tab, Kunci EDOM (tengah), dan pilihan prodi tetap pada posisi kiri saat resize/minimize/maximize
        btnTabDosen.Left = 0
        btnTabDosen.Top = CInt(Math.Round(4 * scale))

        btnTabMahasiswa.Left = btnTabDosen.Right + gap
        btnTabMahasiswa.Top = btnTabDosen.Top

        If btnEdomLock IsNot Nothing Then
            btnEdomLock.Size = New Size(CInt(Math.Round(102 * scale)), btnTabDosen.Height)
            btnEdomLock.Left = btnTabMahasiswa.Right + gap
            btnEdomLock.Top = btnTabDosen.Top
            cmbFilterProdi.Left = btnEdomLock.Right + gap
        Else
            cmbFilterProdi.Left = btnTabMahasiswa.Right + gap
        End If
        cmbFilterProdi.Top = btnTabDosen.Top + Math.Max(0, (btnTabDosen.Height - cmbFilterProdi.Height) \ 2)

        Dim leftEnd As Integer = cmbFilterProdi.Right
        Dim minToolbarW As Integer = leftEnd + gap + minSearchW + gap + btnRefresh.Width
        Dim minContentW As Integer = Math.Max(CInt(Math.Round(860 * scale)), minToolbarW + padX)
        Dim w As Integer = Math.Max(minContentW, pnlScrollBody.ClientSize.Width - (marginX * 2))
        pnlContent.Left = marginX
        pnlContent.Width = w

        pnlKpiRow.Width = w

        Dim cardGap As Integer = CInt(Math.Round(16 * scale))
        Dim cardW As Integer = (w - (cardGap * 2)) \ 3
        cardDosen.Width = cardW
        cardMhs.Width = cardW
        cardMhs.Left = cardW + cardGap
        cardKelas.Width = cardW
        cardKelas.Left = (cardW * 2) + (cardGap * 2)

        pnlTableCard.Width = w
        pnlTableToolbar.Width = w - padX
        dgvAdminData.Width = w - padX

        btnRefresh.Top = btnTabDosen.Top
        btnRefresh.Left = pnlTableToolbar.Width - btnRefresh.Width

        Dim availableSearchW As Integer = btnRefresh.Left - gap - (leftEnd + gap)
        Dim searchW As Integer = Math.Max(minSearchW, Math.Min(maxSearchW, availableSearchW))
        pnlSearchBox.Width = searchW
        pnlSearchBox.Top = btnTabDosen.Top
        pnlSearchBox.Left = btnRefresh.Left - gap - pnlSearchBox.Width

        txtSearch.Left = lblSearchIcon.Right + CInt(Math.Round(2 * scale))
        txtSearch.Width = Math.Max(CInt(Math.Round(80 * scale)), pnlSearchBox.Width - txtSearch.Left - CInt(Math.Round(10 * scale)))

        UpdateToolbarRegions()

        Dim lockCard = pnlContent.Controls("pnlEdomLock")
        If lockCard IsNot Nothing Then
            lockCard.Width = w
            If lblEdomLockDescription IsNot Nothing Then
                lblEdomLockDescription.Width = Math.Max(200, lockCard.ClientSize.Width - lblEdomLockDescription.Left - 18)
            End If
        End If

        If pnlContentAkun IsNot Nothing Then
            pnlContentAkun.Left = marginX
            pnlContentAkun.Width = w
            pnlAkunKpiRow.Width = w

            cardAkunTotal.Width = cardW
            cardAkunDosen.Width = cardW
            cardAkunDosen.Left = cardW + cardGap
            cardAkunMhs.Width = cardW
            cardAkunMhs.Left = (cardW * 2) + (cardGap * 2)

            pnlAkunTableCard.Width = w
            pnlAkunHeaderRow.Width = w - 40
            pnlAkunFilterToolbar.Width = w - 40
            dgvAkun.Width = w - 40

            btnTambahAkun.Left = pnlAkunHeaderRow.Width - btnTambahAkun.Width
            pnlAkunSearchBox.Left = pnlAkunFilterToolbar.Width - pnlAkunSearchBox.Width
            cmbAkunFilterProdi.Left = pnlAkunSearchBox.Left - cmbAkunFilterProdi.Width - 12
        End If

        If pnlContentSoal IsNot Nothing Then
            pnlContentSoal.Left = marginX
            pnlContentSoal.Width = w
            pnlSoalKpiRow.Width = w

            cardSoalTotal.Width = cardW
            cardSoalAktif.Width = cardW
            cardSoalAktif.Left = cardW + cardGap
            cardSoalKategori.Width = cardW
            cardSoalKategori.Left = (cardW * 2) + (cardGap * 2)

            pnlSoalTableCard.Width = w
            pnlSoalHeaderRow.Width = w - 40
            pnlSoalFilterToolbar.Width = w - 40
            dgvSoal.Width = w - 40

            btnTambahSoal.Left = pnlSoalHeaderRow.Width - btnTambahSoal.Width
            pnlSoalSearchBox.Left = pnlSoalFilterToolbar.Width - pnlSoalSearchBox.Width
        End If
    End Sub

    ' ==========================================================
    ' MANAJEMEN AKUN VIEW & CRUD (Khusus Role Admin)
    ' ==========================================================
    Private Sub InitManajemenAkunView()
        If pnlContentAkun IsNot Nothing Then Return

        pnlContentAkun = New Panel With {
            .Location = New Point(32, 24),
            .Size = New Size(896, 630),
            .Visible = False
        }

        ' KPI Row
        pnlAkunKpiRow = New Panel With {.Location = New Point(0, 0), .Size = New Size(896, 120)}
        cardAkunTotal = CreateKpiCard("TOTAL AKUN TERDAFTAR", "0 Akun", "Sivitas akademika aktif", Color.FromArgb(37, 99, 235), lblAkunTotalValue)
        cardAkunDosen = CreateKpiCard("AKUN DOSEN", "0 Dosen", "Dosen pengajar aktif", Color.FromArgb(5, 150, 105), lblAkunDosenValue)
        cardAkunMhs = CreateKpiCard("AKUN MAHASISWA", "0 Mahasiswa", "Mahasiswa pengisi EDOM", Color.FromArgb(217, 119, 6), lblAkunMhsValue)

        pnlAkunKpiRow.Controls.Add(cardAkunMhs)
        pnlAkunKpiRow.Controls.Add(cardAkunDosen)
        pnlAkunKpiRow.Controls.Add(cardAkunTotal)

        ' Table Card
        pnlAkunTableCard = New Panel With {
            .BackColor = Color.White,
            .Location = New Point(0, 136),
            .Padding = New Padding(20),
            .Size = New Size(896, 490)
        }

        ' Header Row
        pnlAkunHeaderRow = New Panel With {.Dock = DockStyle.Top, .Height = 50}
        lblAkunTableTitle = New Label With {
            .Text = "Manajemen Akun Sivitas Akademika",
            .Font = New Font("Segoe UI", 11.0!, FontStyle.Bold),
            .ForeColor = colorDark,
            .Location = New Point(0, 4),
            .AutoSize = True
        }
        lblAkunTableSub = New Label With {
            .Text = "Kelola kredensial, buat akun baru, ubah kata sandi, dan hapus akun dosen atau mahasiswa",
            .Font = New Font("Segoe UI", 8.25!),
            .ForeColor = colorMuted,
            .Location = New Point(0, 26),
            .AutoSize = True
        }
        btnTambahAkun = New Button With {
            .Text = "+ Tambah Akun Baru",
            .Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold),
            .BackColor = colorNavy,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Size = New Size(160, 36),
            .Cursor = Cursors.Hand
        }
        btnTambahAkun.FlatAppearance.BorderSize = 0
        AddHandler btnTambahAkun.Click, AddressOf btnTambahAkun_Click

        pnlAkunHeaderRow.Controls.Add(btnTambahAkun)
        pnlAkunHeaderRow.Controls.Add(lblAkunTableSub)
        pnlAkunHeaderRow.Controls.Add(lblAkunTableTitle)

        ' Filter Toolbar
        pnlAkunFilterToolbar = New Panel With {.Dock = DockStyle.Top, .Height = 44}
        btnAkunTabAll = CreateTabButton("Semua (0)", 0, True, 88)
        btnAkunTabDosen = CreateTabButton("Dosen (0)", 93, False, 88)
        btnAkunTabMahasiswa = CreateTabButton("Mahasiswa (0)", 186, False, 105)
        btnAkunTabNonaktif = CreateTabButton("Nonaktif (0)", 296, False, 98)

        AddHandler btnAkunTabAll.Click, Sub() SetAkunRoleFilter("ALL")
        AddHandler btnAkunTabDosen.Click, Sub() SetAkunRoleFilter("DOSEN")
        AddHandler btnAkunTabMahasiswa.Click, Sub() SetAkunRoleFilter("MAHASISWA")
        AddHandler btnAkunTabNonaktif.Click, Sub() SetAkunRoleFilter("NONAKTIF")

        cmbAkunFilterProdi = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.5!),
            .ForeColor = colorDark,
            .Width = 190,
            .Height = 32
        }
        cmbAkunFilterProdi.Items.AddRange(New Object() {
            "Semua Program Studi",
            "Teknik Informatika",
            "Teknik Multimedia dan Jaringan",
            "Teknik Multimedia Digital",
            "Rekayasa Keamanan Siber"
        })
        cmbAkunFilterProdi.SelectedIndex = 0
        AddHandler cmbAkunFilterProdi.SelectedIndexChanged, Sub() FilterAkunData()

        pnlAkunSearchBox = New Panel With {
            .BackColor = Color.FromArgb(248, 250, 252),
            .Width = 220,
            .Height = 32
        }
        txtAkunSearch = New TextBox With {
            .BorderStyle = BorderStyle.None,
            .BackColor = Color.FromArgb(248, 250, 252),
            .Font = New Font("Segoe UI", 8.5!),
            .ForeColor = colorDark,
            .PlaceholderText = "Cari nama, email, identitas...",
            .Location = New Point(10, 7),
            .Width = 200
        }
        AddHandler txtAkunSearch.TextChanged, Sub() FilterAkunData()
        AddHandler txtAkunSearch.Enter, Sub()
                                            akunSearchFocused = True
                                            pnlAkunSearchBox.Invalidate()
                                        End Sub
        AddHandler txtAkunSearch.Leave, Sub()
                                            akunSearchFocused = False
                                            pnlAkunSearchBox.Invalidate()
                                        End Sub
        AddHandler pnlAkunSearchBox.Paint, AddressOf pnlAkunSearchBox_Paint
        pnlAkunSearchBox.Controls.Add(txtAkunSearch)

        pnlAkunFilterToolbar.Controls.Add(btnAkunTabAll)
        pnlAkunFilterToolbar.Controls.Add(btnAkunTabDosen)
        pnlAkunFilterToolbar.Controls.Add(btnAkunTabMahasiswa)
        pnlAkunFilterToolbar.Controls.Add(btnAkunTabNonaktif)
        pnlAkunFilterToolbar.Controls.Add(cmbAkunFilterProdi)
        pnlAkunFilterToolbar.Controls.Add(pnlAkunSearchBox)

        ' DataGridView Akun
        dgvAkun = New DataGridView With {
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            .ColumnHeadersHeight = 44,
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            .GridColor = Color.FromArgb(241, 245, 249),
            .MultiSelect = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
        }
        dgvAkun.EnableHeadersVisualStyles = False
        dgvAkun.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        dgvAkun.ColumnHeadersDefaultCellStyle.ForeColor = colorMuted
        dgvAkun.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold)
        dgvAkun.DefaultCellStyle.Font = New Font("Segoe UI", 8.75!)
        dgvAkun.DefaultCellStyle.ForeColor = colorDark
        dgvAkun.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249)
        dgvAkun.DefaultCellStyle.SelectionForeColor = colorDark

        InitDgvAkunColumns()
        AddHandler dgvAkun.CellPainting, AddressOf dgvAkun_CellPainting
        AddHandler dgvAkun.CellClick, AddressOf dgvAkun_CellClick

        pnlAkunTableCard.Controls.Add(dgvAkun)
        pnlAkunTableCard.Controls.Add(pnlAkunFilterToolbar)
        pnlAkunTableCard.Controls.Add(pnlAkunHeaderRow)

        AddHandler pnlAkunTableCard.Paint, AddressOf ModernCard_Paint

        pnlContentAkun.Controls.Add(pnlAkunTableCard)
        pnlContentAkun.Controls.Add(pnlAkunKpiRow)

        pnlScrollBody.Controls.Add(pnlContentAkun)
    End Sub

    Private Function CreateKpiCard(title As String, val As String, subText As String, subColor As Color, ByRef outValLabel As Label) As Panel
        Dim pnl As New Panel With {.BackColor = Color.White, .Padding = New Padding(18), .Size = New Size(288, 120)}
        Dim lblTitle As New Label With {
            .Text = title,
            .Font = New Font("Segoe UI Semibold", 8.25!, FontStyle.Bold),
            .ForeColor = colorMuted,
            .Location = New Point(18, 18),
            .AutoSize = True
        }
        outValLabel = New Label With {
            .Text = val,
            .Font = New Font("Segoe UI", 18.0!, FontStyle.Bold),
            .ForeColor = colorDark,
            .Location = New Point(18, 44),
            .AutoSize = True
        }
        Dim lblSub As New Label With {
            .Text = subText,
            .Font = New Font("Segoe UI", 8.0!),
            .ForeColor = subColor,
            .Location = New Point(18, 86),
            .AutoSize = True
        }
        pnl.Controls.Add(lblSub)
        pnl.Controls.Add(outValLabel)
        pnl.Controls.Add(lblTitle)
        AddHandler pnl.Paint, AddressOf ModernCard_Paint
        Return pnl
    End Function

    Private Function CreateTabButton(text As String, leftPos As Integer, isActive As Boolean, Optional width As Integer = 90) As Button
        Dim btn As New Button With {
            .Text = text,
            .Left = leftPos,
            .Top = 6,
            .Height = 32,
            .Width = width,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI Semibold", 8.25!, FontStyle.Bold),
            .BackColor = If(isActive, colorNavy, Color.White),
            .ForeColor = If(isActive, Color.White, colorMuted),
            .Cursor = Cursors.Hand,
            .Padding = New Padding(2, 0, 2, 0),
            .TextAlign = ContentAlignment.MiddleCenter
        }
        btn.FlatAppearance.BorderColor = colorBorder
        btn.FlatAppearance.BorderSize = If(isActive, 0, 1)
        Return btn
    End Function

    Private Sub InitDgvAkunColumns()
        dgvAkun.Columns.Clear()
        dgvAkun.AutoGenerateColumns = False
        dgvAkun.RowTemplate.Height = 48

        dgvAkun.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAkunNo", .HeaderText = "NO", .Width = 45, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvAkun.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAkunIdentitas", .HeaderText = "NIM / NIDN", .Width = 105, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter, .Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold)}})
        dgvAkun.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAkunNama", .HeaderText = "NAMA LENGKAP & GELAR", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 32.0!})
        dgvAkun.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAkunEmail", .HeaderText = "EMAIL KAMPUS", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 28.0!})
        dgvAkun.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAkunRole", .HeaderText = "JENIS AKUN", .Width = 95, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvAkun.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAkunProdi", .HeaderText = "PROGRAM STUDI", .Width = 150})
        dgvAkun.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAkunStatus", .HeaderText = "STATUS", .Width = 85, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvAkun.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colAkunAksi", .HeaderText = "TINDAKAN", .Width = 145, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
    End Sub

    Public Sub LoadDataAkun()
        If dgvAkun Is Nothing Then Return
        dgvAkun.Rows.Clear()

        Dim list = AkunRepository.GetAllAccounts()
        If list Is Nothing Then list = New List(Of UserAccountModel)()

        ' Update KPI & Tab (aman dari Role Nothing / Null / spasi)
        Dim countActive As Integer = list.Where(Function(a) Not a.IsDeleted).Count()
        Dim countDosen As Integer = list.Where(Function(a) Not a.IsDeleted AndAlso NormalizeRole(a.Role) = "dosen").Count()
        Dim countMhs As Integer = list.Where(Function(a) Not a.IsDeleted AndAlso NormalizeRole(a.Role) = "mahasiswa").Count()
        Dim countNonaktif As Integer = list.Where(Function(a) a.IsDeleted).Count()

        If lblAkunTotalValue IsNot Nothing Then lblAkunTotalValue.Text = countActive.ToString() & " Akun"
        If lblAkunDosenValue IsNot Nothing Then lblAkunDosenValue.Text = countDosen.ToString() & " Dosen"
        If lblAkunMhsValue IsNot Nothing Then lblAkunMhsValue.Text = countMhs.ToString() & " Mahasiswa"

        If btnAkunTabAll IsNot Nothing Then btnAkunTabAll.Text = "Semua (" & countActive.ToString() & ")"
        If btnAkunTabDosen IsNot Nothing Then btnAkunTabDosen.Text = "Dosen (" & countDosen.ToString() & ")"
        If btnAkunTabMahasiswa IsNot Nothing Then btnAkunTabMahasiswa.Text = "Mahasiswa (" & countMhs.ToString() & ")"
        If btnAkunTabNonaktif IsNot Nothing Then btnAkunTabNonaktif.Text = "Nonaktif (" & countNonaktif.ToString() & ")"

        Dim no As Integer = 1
        For Each acc In list
            Dim roleNorm As String = NormalizeRole(acc.Role)
            Dim displayRole As String = If(roleNorm = "dosen", "Dosen", "Mahasiswa")

            Dim displayStatus As String = ""
            If Not String.IsNullOrEmpty(acc.Status) Then
                displayStatus = acc.Status
            Else
                displayStatus = If(acc.IsDeleted, "Nonaktif", "Aktif")
            End If

            Dim displayIdentitas As String = If(Not String.IsNullOrEmpty(acc.Identitas), acc.Identitas, "-")
            Dim displayNama As String = If(Not String.IsNullOrEmpty(acc.NamaLengkapGelar), acc.NamaLengkapGelar, "-")
            Dim displayEmail As String = If(Not String.IsNullOrEmpty(acc.Email), acc.Email, "-")
            Dim displayProdi As String = If(Not String.IsNullOrEmpty(acc.Prodi), acc.Prodi, "-")

            Dim rowIndex As Integer = dgvAkun.Rows.Add(
                no,
                displayIdentitas,
                displayNama,
                displayEmail,
                displayRole,
                displayProdi,
                displayStatus,
                ""
            )
            dgvAkun.Rows(rowIndex).Tag = acc
            no += 1
        Next

        FilterAkunData()
    End Sub

    Private Function NormalizeRole(roleVal As String) As String
        If String.IsNullOrEmpty(roleVal) Then Return ""
        Return roleVal.Trim().ToLower()
    End Function
    Private Sub SetAkunRoleFilter(role As String)
        akunCurrentRoleFilter = role
        If btnAkunTabAll IsNot Nothing Then
            btnAkunTabAll.BackColor = If(role = "ALL", colorNavy, Color.White)
            btnAkunTabAll.ForeColor = If(role = "ALL", Color.White, colorMuted)
            btnAkunTabAll.FlatAppearance.BorderSize = If(role = "ALL", 0, 1)

            btnAkunTabDosen.BackColor = If(role = "DOSEN", colorNavy, Color.White)
            btnAkunTabDosen.ForeColor = If(role = "DOSEN", Color.White, colorMuted)
            btnAkunTabDosen.FlatAppearance.BorderSize = If(role = "DOSEN", 0, 1)

            btnAkunTabMahasiswa.BackColor = If(role = "MAHASISWA", colorNavy, Color.White)
            btnAkunTabMahasiswa.ForeColor = If(role = "MAHASISWA", Color.White, colorMuted)
            btnAkunTabMahasiswa.FlatAppearance.BorderSize = If(role = "MAHASISWA", 0, 1)

            If btnAkunTabNonaktif IsNot Nothing Then
                btnAkunTabNonaktif.BackColor = If(role = "NONAKTIF", colorNavy, Color.White)
                btnAkunTabNonaktif.ForeColor = If(role = "NONAKTIF", Color.White, colorMuted)
                btnAkunTabNonaktif.FlatAppearance.BorderSize = If(role = "NONAKTIF", 0, 1)
            End If
        End If
        FilterAkunData()
    End Sub

    Private Sub FilterAkunData()
        If dgvAkun Is Nothing Then Return
        dgvAkun.CurrentCell = Nothing

        Dim q As String = ""
        If txtAkunSearch IsNot Nothing Then
            q = txtAkunSearch.Text.Trim().ToLower()
        End If

        Dim selectedProdi As String = ""
        If cmbAkunFilterProdi IsNot Nothing AndAlso cmbAkunFilterProdi.SelectedIndex > 0 AndAlso cmbAkunFilterProdi.SelectedItem IsNot Nothing Then
            selectedProdi = cmbAkunFilterProdi.SelectedItem.ToString().Trim().ToLower()
        End If

        Dim visibleNo As Integer = 1
        For Each row As DataGridViewRow In dgvAkun.Rows
            Dim acc = TryCast(row.Tag, UserAccountModel)
            If acc Is Nothing Then Continue For

            Dim roleNorm As String = NormalizeRole(acc.Role)
            Dim prodiNorm As String = If(Not String.IsNullOrEmpty(acc.Prodi), acc.Prodi.Trim().ToLower(), "")

            Dim matchRole As Boolean = False
            Select Case akunCurrentRoleFilter
                Case "ALL"
                    matchRole = Not acc.IsDeleted
                Case "DOSEN"
                    matchRole = (Not acc.IsDeleted) AndAlso (roleNorm = "dosen")
                Case "MAHASISWA"
                    matchRole = (Not acc.IsDeleted) AndAlso (roleNorm = "mahasiswa")
                Case "NONAKTIF"
                    matchRole = acc.IsDeleted
                Case Else
                    matchRole = Not acc.IsDeleted
            End Select

            Dim matchProdi As Boolean = String.IsNullOrEmpty(selectedProdi) OrElse prodiNorm = selectedProdi

            Dim namaVal As String = If(Not String.IsNullOrEmpty(acc.Nama), acc.Nama.ToLower(), "")
            Dim emailVal As String = If(Not String.IsNullOrEmpty(acc.Email), acc.Email.ToLower(), "")
            Dim idVal As String = If(Not String.IsNullOrEmpty(acc.Identitas), acc.Identitas.ToLower(), "")

            Dim matchSearch As Boolean = String.IsNullOrEmpty(q) OrElse
                                         namaVal.Contains(q) OrElse
                                         emailVal.Contains(q) OrElse
                                         idVal.Contains(q)

            Dim isVisible As Boolean = matchRole AndAlso matchProdi AndAlso matchSearch
            row.Visible = isVisible
            If isVisible Then
                row.Cells(0).Value = visibleNo
                visibleNo += 1
            End If
        Next
    End Sub

    Private Sub dgvAkun_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 Then Return

        ' Pill Badge Role (Dosen / Mahasiswa)
        If e.ColumnIndex = 4 AndAlso e.Value IsNot Nothing Then
            e.PaintBackground(e.CellBounds, True)
            Dim isDosen = e.Value.ToString().ToLower().Contains("dosen")
            Dim pillRect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - 84) \ 2, e.CellBounds.Y + (e.CellBounds.Height - 24) \ 2, 84, 24)
            Dim bgPill = If(isDosen, Color.FromArgb(239, 246, 255), Color.FromArgb(236, 253, 245))
            Dim txtPill = If(isDosen, Color.FromArgb(29, 78, 216), Color.FromArgb(4, 120, 87))

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using path = GetRoundedPath(pillRect, 12), brBg As New SolidBrush(bgPill)
                e.Graphics.FillPath(brBg, path)
            End Using
            Using fontPill As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                  brText As New SolidBrush(txtPill),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(If(isDosen, "Dosen", "Mahasiswa"), fontPill, brText, pillRect, sf)
            End Using
            e.Handled = True
            Return
        End If

        ' Pill Badge Status (Aktif / Nonaktif)
        If e.ColumnIndex = 6 AndAlso e.Value IsNot Nothing Then
            e.PaintBackground(e.CellBounds, True)
            Dim isNonaktif = e.Value.ToString().ToLower().Contains("nonaktif")
            Dim pillRect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - 76) \ 2, e.CellBounds.Y + (e.CellBounds.Height - 24) \ 2, 76, 24)
            Dim bgPill = If(isNonaktif, Color.FromArgb(254, 242, 242), Color.FromArgb(236, 253, 245))
            Dim txtPill = If(isNonaktif, Color.FromArgb(220, 38, 38), Color.FromArgb(4, 120, 87))

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using path = GetRoundedPath(pillRect, 12), brBg As New SolidBrush(bgPill)
                e.Graphics.FillPath(brBg, path)
            End Using
            Using fontPill As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                  brText As New SolidBrush(txtPill),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(If(isNonaktif, "Nonaktif", "Aktif"), fontPill, brText, pillRect, sf)
            End Using
            e.Handled = True
            Return
        End If

        ' Tombol Aksi (Col 7: Edit & Hapus / Pulihkan)
        If e.ColumnIndex = 7 Then
            e.PaintBackground(e.CellBounds, True)
            Dim btnH As Integer = 26
            Dim btnY As Integer = e.CellBounds.Y + (e.CellBounds.Height - btnH) \ 2

            ' Edit Button
            Dim editRect As New Rectangle(e.CellBounds.X + 6, btnY, 50, btnH)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using pathEdit = GetRoundedPath(editRect, 5),
                  brEditBg As New SolidBrush(Color.FromArgb(239, 246, 255)),
                  penEditBdr As New Pen(Color.FromArgb(191, 219, 254), 1.0!)
                e.Graphics.FillPath(brEditBg, pathEdit)
                e.Graphics.DrawPath(penEditBdr, pathEdit)
            End Using
            Using fontBtn As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                  brText As New SolidBrush(colorNavy),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString("Edit", fontBtn, brText, editRect, sf)
            End Using

            ' Tombol Hapus (Soft Delete) atau Pulihkan
            Dim acc = TryCast(dgvAkun.Rows(e.RowIndex).Tag, UserAccountModel)
            Dim isDeleted = If(acc IsNot Nothing, acc.IsDeleted, False)

            If Not isDeleted Then
                Dim hapusRect As New Rectangle(e.CellBounds.X + 62, btnY, 58, btnH)
                Using pathHapus = GetRoundedPath(hapusRect, 5),
                      brHapusBg As New SolidBrush(Color.FromArgb(254, 242, 242)),
                      penHapusBdr As New Pen(Color.FromArgb(254, 202, 202), 1.0!)
                    e.Graphics.FillPath(brHapusBg, pathHapus)
                    e.Graphics.DrawPath(penHapusBdr, pathHapus)
                End Using
                Using fontBtn As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                      brText As New SolidBrush(Color.FromArgb(220, 38, 38)),
                      sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    e.Graphics.DrawString("Hapus", fontBtn, brText, hapusRect, sf)
                End Using
            Else
                Dim pulihkanRect As New Rectangle(e.CellBounds.X + 62, btnY, 70, btnH)
                Using pathRestore = GetRoundedPath(pulihkanRect, 5),
                      brRestoreBg As New SolidBrush(Color.FromArgb(236, 253, 245)),
                      penRestoreBdr As New Pen(Color.FromArgb(167, 243, 208), 1.0!)
                    e.Graphics.FillPath(brRestoreBg, pathRestore)
                    e.Graphics.DrawPath(penRestoreBdr, pathRestore)
                End Using
                Using fontBtn As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                      brText As New SolidBrush(Color.FromArgb(5, 150, 105)),
                      sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    e.Graphics.DrawString("Pulihkan", fontBtn, brText, pulihkanRect, sf)
                End Using
            End If

            e.Handled = True
            Return
        End If
    End Sub

    Private Sub dgvAkun_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        If e.ColumnIndex = 7 Then
            Dim row = dgvAkun.Rows(e.RowIndex)
            Dim targetAcc = TryCast(row.Tag, UserAccountModel)
            If targetAcc Is Nothing Then Return

            Dim clickPt = dgvAkun.PointToClient(Cursor.Position)
            Dim cellDisplay = dgvAkun.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, False)
            Dim relX = clickPt.X - cellDisplay.X

            If relX >= 6 AndAlso relX <= 56 Then
                ' EDIT AKUN
                ShowAkunModal(targetAcc)
            ElseIf relX >= 62 AndAlso relX <= 136 Then
                If Not targetAcc.IsDeleted Then
                    ' SOFT DELETE AKUN
                    Dim konfirmasi = MessageBox.Show(
                        "Apakah Anda yakin ingin menonaktifkan akun '" & targetAcc.Nama & "' (" & targetAcc.Role & ")?" & vbCrLf & vbCrLf &
                        "Catatan: Tindakan ini bersifat Soft Delete. Akun akan dinonaktifkan sehingga tidak dapat masuk ke sistem, namun seluruh data tetap tersimpan.",
                        "Konfirmasi Nonaktifkan Akun", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

                    If konfirmasi = DialogResult.Yes Then
                        Dim err As String = ""
                        If AkunRepository.SoftDeleteAccount(targetAcc.Id, err) Then
                            MessageBox.Show("Akun '" & targetAcc.Nama & "' berhasil dinonaktifkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            LoadDataAkun()
                        Else
                            MessageBox.Show("Gagal menonaktifkan akun: " & err, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End If
                Else
                    ' PULIHKAN AKUN
                    Dim konfirmasi = MessageBox.Show(
                        "Apakah Anda yakin ingin memulihkan (mengaktifkan kembali) akun '" & targetAcc.Nama & "'?",
                        "Konfirmasi Pulihkan Akun", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                    If konfirmasi = DialogResult.Yes Then
                        Dim err As String = ""
                        If AkunRepository.RestoreAccount(targetAcc.Id, err) Then
                            MessageBox.Show("Akun '" & targetAcc.Nama & "' berhasil diaktifkan kembali.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            LoadDataAkun()
                        Else
                            MessageBox.Show("Gagal mengaktifkan kembali akun: " & err, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        End If
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub btnTambahAkun_Click(sender As Object, e As EventArgs)
        ShowAkunModal(Nothing)
    End Sub

    Private Sub ShowAkunModal(Optional accToEdit As UserAccountModel = Nothing)
        Using overlay As New Form()
            overlay.StartPosition = FormStartPosition.Manual
            overlay.FormBorderStyle = FormBorderStyle.None
            overlay.Opacity = 0.5R
            overlay.BackColor = Color.FromArgb(15, 23, 42)
            overlay.ShowInTaskbar = False
            overlay.Bounds = Me.Bounds
            overlay.Show(Me)

            Using modal As New AkunModalForm(accToEdit)
                If modal.ShowDialog(overlay) = DialogResult.OK Then
                    LoadDataAkun()
                End If
            End Using

            overlay.Close()
        End Using
    End Sub

    Private Sub pnlAkunSearchBox_Paint(sender As Object, e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnlAkunSearchBox.Width - 1, pnlAkunSearchBox.Height - 1)
        Dim bdrColor As Color = If(akunSearchFocused, colorNavy, colorBorder)
        Using path As GraphicsPath = GetRoundedPath(rect, 6), penBdr As New Pen(bdrColor, If(akunSearchFocused, 1.5!, 1.0!))
            e.Graphics.DrawPath(penBdr, path)
        End Using
    End Sub

    ' Kelola soal kuisioner view dan CRUD khusus role admin
    Private Sub InitKelolaSoalView()
        If pnlContentSoal IsNot Nothing Then Return

        pnlContentSoal = New Panel With {
            .Location = New Point(32, 24),
            .Size = New Size(896, 630),
            .Visible = False
        }

        ' KPI Row
        pnlSoalKpiRow = New Panel With {.Location = New Point(0, 0), .Size = New Size(896, 120)}
        cardSoalTotal = CreateKpiCard("TOTAL SOAL EDOM", "0 Butir", "Instrumen evaluasi terdaftar", Color.FromArgb(37, 99, 235), lblSoalTotalValue)
        cardSoalAktif = CreateKpiCard("SOAL AKTIF", "0 Aktif", "Ditampilkan dalam kuisioner", Color.FromArgb(5, 150, 105), lblSoalAktifValue)
        cardSoalKategori = CreateKpiCard("KATEGORI KOMPETENSI", "4 Kategori", "Pedagogik, Profesional, Kepribadian, Sosial", Color.FromArgb(217, 119, 6), lblSoalKategoriValue)

        pnlSoalKpiRow.Controls.Add(cardSoalKategori)
        pnlSoalKpiRow.Controls.Add(cardSoalAktif)
        pnlSoalKpiRow.Controls.Add(cardSoalTotal)

        ' Table Card
        pnlSoalTableCard = New Panel With {
            .BackColor = Color.White,
            .Location = New Point(0, 136),
            .Padding = New Padding(20),
            .Size = New Size(896, 490)
        }

        ' Header Row
        pnlSoalHeaderRow = New Panel With {.Dock = DockStyle.Top, .Height = 50}
        lblSoalTableTitle = New Label With {
            .Text = "Bank Soal Kuisioner EDOM",
            .Font = New Font("Segoe UI", 11.0!, FontStyle.Bold),
            .ForeColor = colorDark,
            .Location = New Point(0, 4),
            .AutoSize = True
        }
        lblSoalTableSub = New Label With {
            .Text = "Kelola butir pernyataan evaluasi dosen secara dinamis. Perubahan langsung tercermin pada kuisioner mahasiswa.",
            .Font = New Font("Segoe UI", 8.25!),
            .ForeColor = colorMuted,
            .Location = New Point(0, 26),
            .AutoSize = True
        }
        btnTambahSoal = New Button With {
            .Text = "+ Tambah Soal Baru",
            .Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold),
            .BackColor = colorNavy,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Size = New Size(160, 36),
            .Cursor = Cursors.Hand
        }
        btnTambahSoal.FlatAppearance.BorderSize = 0
        AddHandler btnTambahSoal.Click, AddressOf btnTambahSoal_Click

        pnlSoalHeaderRow.Controls.Add(btnTambahSoal)
        pnlSoalHeaderRow.Controls.Add(lblSoalTableSub)
        pnlSoalHeaderRow.Controls.Add(lblSoalTableTitle)

        ' Filter Toolbar
        pnlSoalFilterToolbar = New Panel With {.Dock = DockStyle.Top, .Height = 44}
        btnSoalTabAll = CreateTabButton("Semua (0)", 0, True, 95)
        btnSoalTabPedagogik = CreateTabButton("Pedagogik (0)", 101, False, 122)
        btnSoalTabProfesional = CreateTabButton("Profesional (0)", 229, False, 126)
        btnSoalTabKepribadian = CreateTabButton("Kepribadian (0)", 361, False, 126)
        btnSoalTabSosial = CreateTabButton("Sosial (0)", 493, False, 100)

        AddHandler btnSoalTabAll.Click, Sub() SetSoalCategoryFilter(0)
        AddHandler btnSoalTabPedagogik.Click, Sub() SetSoalCategoryFilter(1)
        AddHandler btnSoalTabProfesional.Click, Sub() SetSoalCategoryFilter(2)
        AddHandler btnSoalTabKepribadian.Click, Sub() SetSoalCategoryFilter(3)
        AddHandler btnSoalTabSosial.Click, Sub() SetSoalCategoryFilter(4)

        pnlSoalSearchBox = New Panel With {
            .BackColor = Color.FromArgb(248, 250, 252),
            .Width = 220,
            .Height = 32
        }
        txtSoalSearch = New TextBox With {
            .BorderStyle = BorderStyle.None,
            .BackColor = Color.FromArgb(248, 250, 252),
            .Font = New Font("Segoe UI", 8.5!),
            .ForeColor = colorDark,
            .PlaceholderText = "Cari nomor, kategori, teks...",
            .Location = New Point(10, 7),
            .Width = 200
        }
        AddHandler txtSoalSearch.TextChanged, Sub() FilterSoalData()
        AddHandler txtSoalSearch.Enter, Sub()
                                            soalSearchFocused = True
                                            pnlSoalSearchBox.Invalidate()
                                        End Sub
        AddHandler txtSoalSearch.Leave, Sub()
                                            soalSearchFocused = False
                                            pnlSoalSearchBox.Invalidate()
                                        End Sub
        AddHandler pnlSoalSearchBox.Paint, AddressOf pnlSoalSearchBox_Paint
        pnlSoalSearchBox.Controls.Add(txtSoalSearch)

        pnlSoalFilterToolbar.Controls.Add(btnSoalTabAll)
        pnlSoalFilterToolbar.Controls.Add(btnSoalTabPedagogik)
        pnlSoalFilterToolbar.Controls.Add(btnSoalTabProfesional)
        pnlSoalFilterToolbar.Controls.Add(btnSoalTabKepribadian)
        pnlSoalFilterToolbar.Controls.Add(btnSoalTabSosial)
        pnlSoalFilterToolbar.Controls.Add(pnlSoalSearchBox)

        ' DataGridView Soal
        dgvSoal = New DataGridView With {
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            .ColumnHeadersHeight = 44,
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            .GridColor = Color.FromArgb(241, 245, 249),
            .MultiSelect = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
        }
        dgvSoal.EnableHeadersVisualStyles = False
        dgvSoal.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        dgvSoal.ColumnHeadersDefaultCellStyle.ForeColor = colorMuted
        dgvSoal.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold)
        dgvSoal.DefaultCellStyle.Font = New Font("Segoe UI", 8.75!)
        dgvSoal.DefaultCellStyle.ForeColor = colorDark
        dgvSoal.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249)
        dgvSoal.DefaultCellStyle.SelectionForeColor = colorDark

        InitDgvSoalColumns()
        AddHandler dgvSoal.CellPainting, AddressOf dgvSoal_CellPainting
        AddHandler dgvSoal.CellClick, AddressOf dgvSoal_CellClick

        pnlSoalTableCard.Controls.Add(dgvSoal)
        pnlSoalTableCard.Controls.Add(pnlSoalFilterToolbar)
        pnlSoalTableCard.Controls.Add(pnlSoalHeaderRow)
        AddHandler pnlSoalTableCard.Paint, AddressOf ModernCard_Paint

        pnlContentSoal.Controls.Add(pnlSoalTableCard)
        pnlContentSoal.Controls.Add(pnlSoalKpiRow)

        pnlScrollBody.Controls.Add(pnlContentSoal)
    End Sub

    Private Sub InitDgvSoalColumns()
        dgvSoal.Columns.Clear()
        dgvSoal.AutoGenerateColumns = False
        dgvSoal.RowTemplate.Height = 48

        dgvSoal.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSoalNo", .HeaderText = "NO", .Width = 45, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvSoal.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSoalNomor", .HeaderText = "URUTAN", .Width = 70, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter, .Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold)}})
        dgvSoal.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSoalKategori", .HeaderText = "KATEGORI", .Width = 135, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvSoal.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSoalTeks", .HeaderText = "PERNYATAAN / TEKS SOAL EVALUASI", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 60.0!})
        dgvSoal.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSoalStatus", .HeaderText = "STATUS", .Width = 90, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvSoal.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colSoalAksi", .HeaderText = "TINDAKAN", .Width = 145, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
    End Sub

    Public Sub LoadDataSoal()
        If dgvSoal Is Nothing Then Return
        dgvSoal.Rows.Clear()

        Dim list = SoalKuisionerRepository.GetAllSoal()

        Dim countTotal = list.Count
        Dim countActive = list.Where(Function(s) s.IsActive).Count()
        Dim countKategori = list.Select(Function(s) s.KategoriIndex).Distinct().Count()

        If lblSoalTotalValue IsNot Nothing Then lblSoalTotalValue.Text = countTotal.ToString() & " Butir"
        If lblSoalAktifValue IsNot Nothing Then lblSoalAktifValue.Text = countActive.ToString() & " Aktif"
        If lblSoalKategoriValue IsNot Nothing Then lblSoalKategoriValue.Text = countKategori.ToString() & " Kategori"

        Dim countPed = list.Where(Function(s) s.KategoriIndex = 1).Count()
        Dim countPro = list.Where(Function(s) s.KategoriIndex = 2).Count()
        Dim countKep = list.Where(Function(s) s.KategoriIndex = 3).Count()
        Dim countSos = list.Where(Function(s) s.KategoriIndex = 4).Count()

        If btnSoalTabAll IsNot Nothing Then btnSoalTabAll.Text = "Semua (" & countTotal.ToString() & ")"
        If btnSoalTabPedagogik IsNot Nothing Then btnSoalTabPedagogik.Text = "Pedagogik (" & countPed.ToString() & ")"
        If btnSoalTabProfesional IsNot Nothing Then btnSoalTabProfesional.Text = "Profesional (" & countPro.ToString() & ")"
        If btnSoalTabKepribadian IsNot Nothing Then btnSoalTabKepribadian.Text = "Kepribadian (" & countKep.ToString() & ")"
        If btnSoalTabSosial IsNot Nothing Then btnSoalTabSosial.Text = "Sosial (" & countSos.ToString() & ")"

        Dim no As Integer = 1
        For Each s In list
            Dim rowIndex = dgvSoal.Rows.Add(
                no,
                s.Nomor.ToString("D2"),
                s.KategoriBadgeName,
                s.Teks,
                s.StatusText,
                ""
            )
            dgvSoal.Rows(rowIndex).Tag = s
            no += 1
        Next

        FilterSoalData()
    End Sub

    Private Sub SetSoalCategoryFilter(kategoriIndex As Integer)
        soalCurrentCategoryFilter = kategoriIndex
        If btnSoalTabAll IsNot Nothing Then
            btnSoalTabAll.BackColor = If(kategoriIndex = 0, colorNavy, Color.White)
            btnSoalTabAll.ForeColor = If(kategoriIndex = 0, Color.White, colorMuted)
            btnSoalTabAll.FlatAppearance.BorderSize = If(kategoriIndex = 0, 0, 1)

            btnSoalTabPedagogik.BackColor = If(kategoriIndex = 1, colorNavy, Color.White)
            btnSoalTabPedagogik.ForeColor = If(kategoriIndex = 1, Color.White, colorMuted)
            btnSoalTabPedagogik.FlatAppearance.BorderSize = If(kategoriIndex = 1, 0, 1)

            btnSoalTabProfesional.BackColor = If(kategoriIndex = 2, colorNavy, Color.White)
            btnSoalTabProfesional.ForeColor = If(kategoriIndex = 2, Color.White, colorMuted)
            btnSoalTabProfesional.FlatAppearance.BorderSize = If(kategoriIndex = 2, 0, 1)

            btnSoalTabKepribadian.BackColor = If(kategoriIndex = 3, colorNavy, Color.White)
            btnSoalTabKepribadian.ForeColor = If(kategoriIndex = 3, Color.White, colorMuted)
            btnSoalTabKepribadian.FlatAppearance.BorderSize = If(kategoriIndex = 3, 0, 1)

            btnSoalTabSosial.BackColor = If(kategoriIndex = 4, colorNavy, Color.White)
            btnSoalTabSosial.ForeColor = If(kategoriIndex = 4, Color.White, colorMuted)
            btnSoalTabSosial.FlatAppearance.BorderSize = If(kategoriIndex = 4, 0, 1)
        End If
        FilterSoalData()
    End Sub

    Private Sub FilterSoalData()
        If dgvSoal Is Nothing Then Return
        dgvSoal.CurrentCell = Nothing
        Dim q As String = If(txtSoalSearch IsNot Nothing, txtSoalSearch.Text.Trim().ToLower(), "")

        Dim visibleNo As Integer = 1
        For Each row As DataGridViewRow In dgvSoal.Rows
            Dim s = TryCast(row.Tag, SoalKuisionerModel)
            If s Is Nothing Then Continue For

            Dim matchCat As Boolean = (soalCurrentCategoryFilter = 0 OrElse s.KategoriIndex = soalCurrentCategoryFilter)
            Dim matchSearch As Boolean = String.IsNullOrEmpty(q) OrElse
                                         s.Teks.ToLower().Contains(q) OrElse
                                         s.KategoriBadgeName.ToLower().Contains(q) OrElse
                                         s.Nomor.ToString().Contains(q)

            row.Visible = matchCat AndAlso matchSearch
            If row.Visible Then
                row.Cells(0).Value = visibleNo
                visibleNo += 1
            End If
        Next
    End Sub

    Private Sub dgvSoal_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 Then Return

        ' Kategori Pill Badge
        If e.ColumnIndex = 2 AndAlso e.Value IsNot Nothing Then
            e.PaintBackground(e.CellBounds, True)
            Dim s = TryCast(dgvSoal.Rows(e.RowIndex).Tag, SoalKuisionerModel)
            Dim katIdx = If(s IsNot Nothing, s.KategoriIndex, 1)

            Dim bgPill As Color
            Dim txtPill As Color
            Select Case katIdx
                Case 1
                    bgPill = Color.FromArgb(239, 246, 255)
                    txtPill = Color.FromArgb(29, 78, 216)
                Case 2
                    bgPill = Color.FromArgb(243, 232, 255)
                    txtPill = Color.FromArgb(126, 34, 206)
                Case 3
                    bgPill = Color.FromArgb(254, 243, 199)
                    txtPill = Color.FromArgb(180, 83, 9)
                Case Else
                    bgPill = Color.FromArgb(236, 253, 245)
                    txtPill = Color.FromArgb(4, 120, 87)
            End Select

            Dim pillRect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - 96) \ 2, e.CellBounds.Y + (e.CellBounds.Height - 24) \ 2, 96, 24)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using path = GetRoundedPath(pillRect, 12), brBg As New SolidBrush(bgPill)
                e.Graphics.FillPath(brBg, path)
            End Using
            Using fontPill As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                  brText As New SolidBrush(txtPill),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(e.Value.ToString(), fontPill, brText, pillRect, sf)
            End Using
            e.Handled = True
            Return
        End If

        ' Status Pill Badge
        If e.ColumnIndex = 4 AndAlso e.Value IsNot Nothing Then
            e.PaintBackground(e.CellBounds, True)
            Dim isAktif = (e.Value.ToString().ToLower() = "aktif")
            Dim pillRect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - 76) \ 2, e.CellBounds.Y + (e.CellBounds.Height - 24) \ 2, 76, 24)
            Dim bgPill = If(isAktif, Color.FromArgb(236, 253, 245), Color.FromArgb(254, 242, 242))
            Dim txtPill = If(isAktif, Color.FromArgb(4, 120, 87), Color.FromArgb(220, 38, 38))

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using path = GetRoundedPath(pillRect, 12), brBg As New SolidBrush(bgPill)
                e.Graphics.FillPath(brBg, path)
            End Using
            Using fontPill As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                  brText As New SolidBrush(txtPill),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(If(isAktif, "Aktif", "Nonaktif"), fontPill, brText, pillRect, sf)
            End Using
            e.Handled = True
            Return
        End If

        ' Tindakan Buttons (Col 5: Edit & Hapus)
        If e.ColumnIndex = 5 Then
            e.PaintBackground(e.CellBounds, True)
            Dim btnH As Integer = 26
            Dim btnY As Integer = e.CellBounds.Y + (e.CellBounds.Height - btnH) \ 2

            ' Edit Button
            Dim editRect As New Rectangle(e.CellBounds.X + 12, btnY, 52, btnH)
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using pathEdit = GetRoundedPath(editRect, 5),
                  brEditBg As New SolidBrush(Color.FromArgb(239, 246, 255)),
                  penEditBdr As New Pen(Color.FromArgb(191, 219, 254), 1.0!)
                e.Graphics.FillPath(brEditBg, pathEdit)
                e.Graphics.DrawPath(penEditBdr, pathEdit)
            End Using
            Using fontBtn As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                  brText As New SolidBrush(colorNavy),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString("Edit", fontBtn, brText, editRect, sf)
            End Using

            ' Hapus Button
            Dim hapusRect As New Rectangle(e.CellBounds.X + 70, btnY, 58, btnH)
            Using pathHapus = GetRoundedPath(hapusRect, 5),
                  brHapusBg As New SolidBrush(Color.FromArgb(254, 242, 242)),
                  penHapusBdr As New Pen(Color.FromArgb(254, 202, 202), 1.0!)
                e.Graphics.FillPath(brHapusBg, pathHapus)
                e.Graphics.DrawPath(penHapusBdr, pathHapus)
            End Using
            Using fontBtn As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                  brText As New SolidBrush(Color.FromArgb(220, 38, 38)),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString("Hapus", fontBtn, brText, hapusRect, sf)
            End Using

            e.Handled = True
            Return
        End If
    End Sub

    Private Sub dgvSoal_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        If e.ColumnIndex = 5 Then
            Dim row = dgvSoal.Rows(e.RowIndex)
            Dim targetSoal = TryCast(row.Tag, SoalKuisionerModel)
            If targetSoal Is Nothing Then Return

            Dim clickPt = dgvSoal.PointToClient(Cursor.Position)
            Dim cellDisplay = dgvSoal.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, False)
            Dim relX = clickPt.X - cellDisplay.X

            If relX >= 12 AndAlso relX <= 64 Then
                ' EDIT SOAL
                ShowSoalModal(targetSoal)
            ElseIf relX >= 70 AndAlso relX <= 130 Then
                ' HAPUS SOAL
                Dim konfirmasi = MessageBox.Show(
                    "Apakah Anda yakin ingin menghapus butir soal nomor " & targetSoal.Nomor.ToString() & " dari kategori " & targetSoal.KategoriBadgeName & "?" & vbCrLf & vbCrLf &
                    """" & targetSoal.Teks & """",
                    "Konfirmasi Hapus Soal", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)

                If konfirmasi = DialogResult.Yes Then
                    Dim err As String = ""
                    If SoalKuisionerRepository.DeleteSoal(targetSoal.Id, err) Then
                        MessageBox.Show("Butir soal kuisioner berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                        LoadDataSoal()
                    Else
                        MessageBox.Show("Gagal menghapus soal: " & err, "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub btnTambahSoal_Click(sender As Object, e As EventArgs)
        ShowSoalModal(Nothing)
    End Sub

    Private Sub ShowSoalModal(Optional soalToEdit As SoalKuisionerModel = Nothing)
        Using overlay As New Form()
            overlay.StartPosition = FormStartPosition.Manual
            overlay.FormBorderStyle = FormBorderStyle.None
            overlay.Opacity = 0.5R
            overlay.BackColor = Color.FromArgb(15, 23, 42)
            overlay.ShowInTaskbar = False
            overlay.Bounds = Me.Bounds
            overlay.Show(Me)

            Using modal As New SoalModalForm(soalToEdit)
                If modal.ShowDialog(overlay) = DialogResult.OK Then
                    LoadDataSoal()
                End If
            End Using

            overlay.Close()
        End Using
    End Sub

    Private Sub pnlSoalSearchBox_Paint(sender As Object, e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnlSoalSearchBox.Width - 1, pnlSoalSearchBox.Height - 1)
        Dim bdrColor As Color = If(soalSearchFocused, colorNavy, colorBorder)
        Using path As GraphicsPath = GetRoundedPath(rect, 6), penBdr As New Pen(bdrColor, If(soalSearchFocused, 1.5!, 1.0!))
            e.Graphics.DrawPath(penBdr, path)
        End Using
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim konfirmasi = MessageBox.Show("Apakah Anda yakin ingin keluar dari sistem?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If konfirmasi = DialogResult.Yes Then
            UserSession.Clear()
            Dim login = Application.OpenForms.OfType(Of LoginForm)().FirstOrDefault()
            If login Is Nothing Then login = New LoginForm()
            login.Show()
            login.BringToFront()
            Me.Close()
        End If
    End Sub

    Private Sub AdminDashboardForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Not Application.OpenForms.Cast(Of Form)().Any(Function(f) f IsNot Me AndAlso f.Visible) Then
            Application.Exit()
        End If
    End Sub

    Private Function GetRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2
        If d > rect.Width Then d = rect.Width
        If d > rect.Height Then d = rect.Height
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

End Class