Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Linq
Imports System.Windows.Forms

Public Class AkunModalForm

    Private ReadOnly colorNavy As Color = Color.FromArgb(10, 37, 88)
    Private ReadOnly colorNavyHover As Color = Color.FromArgb(14, 48, 112)
    Private ReadOnly colorBorder As Color = Color.FromArgb(203, 213, 225)
    Private ReadOnly colorInputBorder As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly colorMuted As Color = Color.FromArgb(71, 85, 105)
    Private ReadOnly colorDark As Color = Color.FromArgb(15, 23, 42)
    Private ReadOnly colorDanger As Color = Color.FromArgb(185, 28, 28)
    Private ReadOnly colorDangerBg As Color = Color.FromArgb(254, 242, 242)
    Private ReadOnly colorSuccess As Color = Color.FromArgb(4, 120, 87)

    Private isEditMode As Boolean
    Private targetAccount As UserAccountModel
    Private accountSavedInModal As Boolean = False
    Private focusedBox As Panel = Nothing

    Private studyPrograms As New List(Of StudyProgramOption)()
    Private ReadOnly dosenOfferings As New List(Of CourseOfferingItem)()
    Private editingOffering As CourseOfferingItem = Nothing
    Private matkulSectionReady As Boolean = False
    Private mhsKelasReady As Boolean = False
    Private matkulLoadSucceeded As Boolean = True
    Private mkProdiManuallyChanged As Boolean = False
    Private isSyncingMkProdi As Boolean = False

    Private lblMhsKelas As Label
    Private pnlMhsKelasBox As Panel
    Private txtMhsKelas As TextBox

    Private lblMatkulSection As Label
    Private lblMatkulSubtitle As Label
    Private pnlMkForm As Panel
    Private lblMkProdi As Label
    Private cmbMkProdi As ComboBox
    Private lblMkSemester As Label
    Private cmbMkSemester As ComboBox
    Private lblMkKode As Label
    Private pnlKodeMkBox As Panel
    Private txtKodeMk As TextBox
    Private lblMkNama As Label
    Private pnlNamaMkBox As Panel
    Private txtNamaMk As TextBox
    Private lblMkSks As Label
    Private cmbMkSks As ComboBox
    Private lblMkKelas As Label
    Private pnlKelasMkBox As Panel
    Private txtMkKelas As TextBox
    Private btnTambahMatkul As Button
    Private btnBatalEditMk As Button
    Private lblMkFeedback As Label
    Private lblMkListTitle As Label
    Private pnlMkListContainer As Panel
    Private dgvDosenMatkul As DataGridView
    Private lblMkListState As Label

    Public Sub New(Optional accountToEdit As UserAccountModel = Nothing)
        InitializeComponent()
        targetAccount = accountToEdit
        isEditMode = (accountToEdit IsNot Nothing)
    End Sub

    Private Sub AkunModalForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.CancelButton = btnBatal
        btnClose.AccessibleName = "Tutup form akun"
        picTogglePassword.AccessibleName = "Tampilkan atau sembunyikan kata sandi"
        btnBatal.FlatAppearance.BorderColor = colorInputBorder

        LoadStudyProgramOptions()
        InitMahasiswaKelasField()
        InitDosenMatkulSection()

        If isEditMode Then
            lblTitle.Text = "Edit Akun Pengguna"
            lblSubtitle.Text = "Perbarui profil dan kata sandi untuk " & targetAccount.Nama
            btnSimpan.Text = "Simpan Perubahan"

            Dim roleName = If(targetAccount.Role.ToLower() = "dosen", "Dosen", "Mahasiswa")
            cmbRole.SelectedItem = roleName
            cmbRole.Enabled = False

            txtNama.Text = targetAccount.Nama
            txtEmail.Text = targetAccount.Email
            SelectProdiCombo(cmbProdi, targetAccount.ProdiId, targetAccount.Prodi)

            lblPassword.Text = "KATA SANDI (KOSONGKAN JIKA TIDAK DIUBAH)"
            lblPasswordHint.Text = $"Opsional. Jika diisi, gunakan minimal {AkunRepository.MinPasswordLength} karakter"
            txtPassword.PlaceholderText = "Masukkan kata sandi baru (opsional)"

            If targetAccount.Role.ToLower() = "dosen" Then
                txtNidn.Text = targetAccount.Nidn
                txtGelarDepan.Text = targetAccount.GelarDepan
                txtGelarBelakang.Text = targetAccount.GelarBelakang
                SyncMkProdiFromHomebase(True)
                LoadExistingDosenOfferings(targetAccount.Id)
            Else
                txtNim.Text = targetAccount.Nim
                txtAngkatan.Text = If(targetAccount.Angkatan > 0, targetAccount.Angkatan.ToString(), "2024")
                txtMhsKelas.Text = targetAccount.Kelas
            End If
        Else
            lblTitle.Text = "Tambah Akun Baru"
            lblSubtitle.Text = "Lengkapi data kredensial akun mahasiswa atau dosen"
            btnSimpan.Text = "Buat Akun"
            cmbRole.SelectedIndex = 0
            SyncMkProdiFromHomebase(True)
            RefreshMatkulGrid()
        End If

        UpdateRoleFieldVisibility()
        PositionCloseButton()
    End Sub

    Private Sub InitMahasiswaKelasField()
        If mhsKelasReady Then Return

        lblMhsKelas = New Label With {
            .Text = "KELAS *",
            .Font = New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
            .ForeColor = colorMuted,
            .Location = New Point(0, 74),
            .AutoSize = True
        }

        pnlMhsKelasBox = New Panel With {
            .BackColor = Color.FromArgb(248, 250, 252),
            .Location = New Point(0, 92),
            .Size = New Size(488, 38)
        }

        txtMhsKelas = New TextBox With {
            .BackColor = Color.FromArgb(248, 250, 252),
            .BorderStyle = BorderStyle.None,
            .Font = New Font("Segoe UI", 9.5!),
            .ForeColor = colorDark,
            .PlaceholderText = "Contoh: TI-3C",
            .MaxLength = 20,
            .Location = New Point(12, 9),
            .Size = New Size(464, 22),
            .TabIndex = 4,
            .AccessibleName = "Kelas mahasiswa"
        }

        pnlMhsKelasBox.Controls.Add(txtMhsKelas)
        AddHandler txtMhsKelas.Enter, AddressOf Input_Enter
        AddHandler txtMhsKelas.Leave, AddressOf Input_Leave
        AddHandler pnlMhsKelasBox.Paint, AddressOf Box_Paint
        AddHandler pnlMhsKelasBox.Click, Sub() txtMhsKelas.Focus()

        pnlMahasiswaFields.Controls.Add(lblMhsKelas)
        pnlMahasiswaFields.Controls.Add(pnlMhsKelasBox)
        pnlMahasiswaFields.Height = 144

        mhsKelasReady = True
    End Sub

    Private Sub LoadStudyProgramOptions()
        studyPrograms = EdomEvaluationRepository.GetStudyPrograms()
        cmbProdi.Items.Clear()
        For Each sp In studyPrograms
            cmbProdi.Items.Add(sp)
        Next
        If cmbProdi.Items.Count > 0 Then
            cmbProdi.SelectedIndex = 0
        End If
    End Sub

    Private Sub SelectProdiCombo(cmb As ComboBox, prodiId As Integer, prodiName As String)
        If cmb Is Nothing OrElse cmb.Items.Count = 0 Then Return
        For i As Integer = 0 To cmb.Items.Count - 1
            Dim sp = TryCast(cmb.Items(i), StudyProgramOption)
            If sp IsNot Nothing AndAlso (sp.Id = prodiId OrElse sp.Name.Equals(prodiName, StringComparison.OrdinalIgnoreCase)) Then
                cmb.SelectedIndex = i
                Return
            End If
        Next
        cmb.SelectedIndex = 0
    End Sub

    Private Sub InitDosenMatkulSection()
        If matkulSectionReady Then Return

        lblMatkulSection = New Label With {
            .Text = "MATA KULIAH & KELAS DIAMPU",
            .Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold),
            .ForeColor = colorDark,
            .Location = New Point(0, 76),
            .AutoSize = True
        }

        lblMatkulSubtitle = New Label With {
            .Text = "Tambahkan mata kuliah dan kelas yang diampu. Daftar ini otomatis muncul di halaman EDOM mahasiswa prodi terkait.",
            .Font = New Font("Segoe UI", 8.0!),
            .ForeColor = colorMuted,
            .Location = New Point(0, 96),
            .Size = New Size(668, 22),
            .AutoSize = False
        }

        pnlMkForm = New Panel With {
            .BackColor = Color.FromArgb(248, 250, 252),
            .Location = New Point(0, 124),
            .Size = New Size(668, 196)
        }
        AddHandler pnlMkForm.Paint, AddressOf pnlMkForm_Paint

        lblMkProdi = New Label With {
            .Text = "PROGRAM STUDI TARGET *",
            .Font = New Font("Segoe UI Semibold", 7.75!, FontStyle.Bold),
            .ForeColor = colorMuted,
            .Location = New Point(14, 12),
            .AutoSize = True
        }
        cmbMkProdi = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0!),
            .ForeColor = colorDark,
            .BackColor = Color.White,
            .Location = New Point(14, 30),
            .Size = New Size(390, 27),
            .TabIndex = 10
        }
        For Each sp In studyPrograms
            cmbMkProdi.Items.Add(sp)
        Next
        If cmbMkProdi.Items.Count > 0 Then cmbMkProdi.SelectedIndex = 0
        AddHandler cmbMkProdi.SelectedIndexChanged, Sub()
                                                        If Not isSyncingMkProdi Then mkProdiManuallyChanged = True
                                                    End Sub

        lblMkSemester = New Label With {
            .Text = "SEMESTER *",
            .Font = New Font("Segoe UI Semibold", 7.75!, FontStyle.Bold),
            .ForeColor = colorMuted,
            .Location = New Point(418, 12),
            .AutoSize = True
        }
        cmbMkSemester = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0!),
            .ForeColor = colorDark,
            .BackColor = Color.White,
            .Location = New Point(418, 30),
            .Size = New Size(236, 27),
            .TabIndex = 11
        }
        cmbMkSemester.Items.AddRange(EdomEvaluationRepository.SemesterOptions)
        If cmbMkSemester.Items.Count > 0 Then cmbMkSemester.SelectedIndex = 0

        lblMkKode = New Label With {
            .Text = "KODE MK *",
            .Font = New Font("Segoe UI Semibold", 7.75!, FontStyle.Bold),
            .ForeColor = colorMuted,
            .Location = New Point(14, 68),
            .AutoSize = True
        }
        pnlKodeMkBox = New Panel With {
            .BackColor = Color.White,
            .Location = New Point(14, 86),
            .Size = New Size(136, 34)
        }
        txtKodeMk = New TextBox With {
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .Font = New Font("Segoe UI", 9.0!),
            .ForeColor = colorDark,
            .PlaceholderText = "TIK305",
            .MaxLength = 20,
            .Location = New Point(10, 7),
            .Size = New Size(116, 20),
            .TabIndex = 12,
            .AccessibleName = "Kode mata kuliah"
        }
        pnlKodeMkBox.Controls.Add(txtKodeMk)

        lblMkNama = New Label With {
            .Text = "NAMA MATA KULIAH *",
            .Font = New Font("Segoe UI Semibold", 7.75!, FontStyle.Bold),
            .ForeColor = colorMuted,
            .Location = New Point(162, 68),
            .AutoSize = True
        }
        pnlNamaMkBox = New Panel With {
            .BackColor = Color.White,
            .Location = New Point(162, 86),
            .Size = New Size(382, 34)
        }
        txtNamaMk = New TextBox With {
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .Font = New Font("Segoe UI", 9.0!),
            .ForeColor = colorDark,
            .PlaceholderText = "Contoh: Basis Data",
            .MaxLength = 150,
            .Location = New Point(10, 7),
            .Size = New Size(362, 20),
            .TabIndex = 13,
            .AccessibleName = "Nama mata kuliah"
        }
        pnlNamaMkBox.Controls.Add(txtNamaMk)

        lblMkSks = New Label With {
            .Text = "SKS *",
            .Font = New Font("Segoe UI Semibold", 7.75!, FontStyle.Bold),
            .ForeColor = colorMuted,
            .Location = New Point(556, 68),
            .AutoSize = True
        }
        cmbMkSks = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0!),
            .ForeColor = colorDark,
            .BackColor = Color.White,
            .Location = New Point(556, 86),
            .Size = New Size(98, 27),
            .TabIndex = 14
        }
        cmbMkSks.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6"})
        cmbMkSks.SelectedItem = "3"

        lblMkKelas = New Label With {
            .Text = "KELAS * (pisahkan koma untuk beberapa kelas, contoh: TI-3A, TI-3B)",
            .Font = New Font("Segoe UI Semibold", 7.75!, FontStyle.Bold),
            .ForeColor = colorMuted,
            .Location = New Point(14, 130),
            .AutoSize = True
        }
        pnlKelasMkBox = New Panel With {
            .BackColor = Color.White,
            .Location = New Point(14, 148),
            .Size = New Size(458, 34)
        }
        txtMkKelas = New TextBox With {
            .BackColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .Font = New Font("Segoe UI", 9.0!),
            .ForeColor = colorDark,
            .PlaceholderText = "Contoh: TI-3A, TI-3B",
            .MaxLength = 120,
            .Location = New Point(10, 7),
            .Size = New Size(438, 20),
            .TabIndex = 15,
            .AccessibleName = "Kelas yang diampu"
        }
        pnlKelasMkBox.Controls.Add(txtMkKelas)

        btnTambahMatkul = New Button With {
            .Text = "+ Tambah ke Daftar",
            .Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold),
            .BackColor = colorNavy,
            .ForeColor = Color.White,
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(484, 148),
            .Size = New Size(170, 34),
            .Cursor = Cursors.Hand,
            .TabIndex = 16,
            .AccessibleName = "Tambah mata kuliah dan kelas ke daftar"
        }
        btnTambahMatkul.FlatAppearance.BorderSize = 0
        btnTambahMatkul.FlatAppearance.BorderColor = Color.White

        btnBatalEditMk = New Button With {
            .Text = "Batal",
            .Font = New Font("Segoe UI Semibold", 8.25!, FontStyle.Bold),
            .BackColor = Color.White,
            .ForeColor = colorMuted,
            .FlatStyle = FlatStyle.Flat,
            .Location = New Point(406, 148),
            .Size = New Size(70, 34),
            .Cursor = Cursors.Hand,
            .TabIndex = 17,
            .Visible = False,
            .AccessibleName = "Batal ubah baris mata kuliah"
        }
        btnBatalEditMk.FlatAppearance.BorderColor = colorInputBorder
        btnBatalEditMk.FlatAppearance.BorderSize = 1
        AddHandler btnBatalEditMk.Click, Sub() CancelEditMatkul()
        AddHandler btnBatalEditMk.MouseEnter, Sub() btnBatalEditMk.BackColor = Color.FromArgb(241, 245, 249)
        AddHandler btnBatalEditMk.MouseLeave, Sub() btnBatalEditMk.BackColor = Color.White

        AddHandler btnTambahMatkul.Click, AddressOf btnTambahMatkul_Click
        AddHandler btnTambahMatkul.MouseEnter, Sub() If btnTambahMatkul.Enabled Then btnTambahMatkul.BackColor = colorNavyHover
        AddHandler btnTambahMatkul.MouseLeave, Sub() If btnTambahMatkul.Enabled Then btnTambahMatkul.BackColor = colorNavy
        AddHandler btnTambahMatkul.Enter, Sub() btnTambahMatkul.FlatAppearance.BorderSize = 1
        AddHandler btnTambahMatkul.Leave, Sub() btnTambahMatkul.FlatAppearance.BorderSize = 0
        AddHandler pnlKodeMkBox.Click, Sub() txtKodeMk.Focus()
        AddHandler pnlNamaMkBox.Click, Sub() txtNamaMk.Focus()
        AddHandler pnlKelasMkBox.Click, Sub() txtMkKelas.Focus()

        For Each tb In {txtKodeMk, txtNamaMk, txtMkKelas}
            AddHandler tb.Enter, AddressOf Input_Enter
            AddHandler tb.Leave, AddressOf Input_Leave
            AddHandler tb.KeyDown, AddressOf MatkulInput_KeyDown
        Next
        For Each box In {pnlKodeMkBox, pnlNamaMkBox, pnlKelasMkBox}
            AddHandler box.Paint, AddressOf MkBox_Paint
        Next

        pnlMkForm.Controls.AddRange(New Control() {
            lblMkProdi, cmbMkProdi, lblMkSemester, cmbMkSemester,
            lblMkKode, pnlKodeMkBox, lblMkNama, pnlNamaMkBox, lblMkSks, cmbMkSks,
            lblMkKelas, pnlKelasMkBox, btnBatalEditMk, btnTambahMatkul
        })

        lblMkFeedback = New Label With {
            .Text = "",
            .Font = New Font("Segoe UI", 8.0!),
            .ForeColor = colorDanger,
            .Location = New Point(0, 326),
            .Size = New Size(668, 20),
            .AutoSize = False,
            .Visible = False
        }

        lblMkListTitle = New Label With {
            .Text = "Daftar Kelas Diampu (0)",
            .Font = New Font("Segoe UI Semibold", 8.5!, FontStyle.Bold),
            .ForeColor = colorDark,
            .Location = New Point(0, 350),
            .AutoSize = True
        }

        pnlMkListContainer = New Panel With {
            .BackColor = Color.White,
            .Location = New Point(0, 372),
            .Size = New Size(668, 198),
            .Padding = New Padding(1)
        }
        AddHandler pnlMkListContainer.Paint, AddressOf pnlMkListContainer_Paint

        dgvDosenMatkul = New DataGridView With {
            .Dock = DockStyle.Fill,
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .AllowUserToResizeRows = False,
            .AutoGenerateColumns = False,
            .BackgroundColor = Color.White,
            .BorderStyle = BorderStyle.None,
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            .ColumnHeadersHeight = 36,
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            .EnableHeadersVisualStyles = False,
            .GridColor = Color.FromArgb(241, 245, 249),
            .MultiSelect = False,
            .ReadOnly = True,
            .RowHeadersVisible = False,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .TabIndex = 17,
            .AccessibleName = "Daftar mata kuliah dan kelas yang diampu dosen"
        }
        dgvDosenMatkul.RowTemplate.Height = 38
        dgvDosenMatkul.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252)
        dgvDosenMatkul.ColumnHeadersDefaultCellStyle.ForeColor = colorMuted
        dgvDosenMatkul.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI Semibold", 7.75!, FontStyle.Bold)
        dgvDosenMatkul.DefaultCellStyle.Font = New Font("Segoe UI", 8.5!)
        dgvDosenMatkul.DefaultCellStyle.ForeColor = colorDark
        dgvDosenMatkul.DefaultCellStyle.SelectionBackColor = Color.FromArgb(241, 245, 249)
        dgvDosenMatkul.DefaultCellStyle.SelectionForeColor = colorDark

        dgvDosenMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMkKode", .HeaderText = "KODE", .Width = 68})
        dgvDosenMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMkNama", .HeaderText = "MATA KULIAH", .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 34.0!})
        dgvDosenMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMkKelas", .HeaderText = "KELAS", .Width = 68, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvDosenMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMkProdi", .HeaderText = "PRODI", .Width = 54, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvDosenMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMkSks", .HeaderText = "SKS", .Width = 40, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})
        dgvDosenMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMkSemester", .HeaderText = "SEMESTER", .Width = 114})
        dgvDosenMatkul.Columns.Add(New DataGridViewTextBoxColumn With {.Name = "colMkAksi", .HeaderText = "AKSI", .Width = 116, .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}})

        AddHandler dgvDosenMatkul.CellPainting, AddressOf dgvDosenMatkul_CellPainting
        AddHandler dgvDosenMatkul.CellMouseClick, AddressOf dgvDosenMatkul_CellMouseClick
        AddHandler dgvDosenMatkul.CellDoubleClick, AddressOf dgvDosenMatkul_CellDoubleClick
        AddHandler dgvDosenMatkul.CellMouseMove, AddressOf dgvDosenMatkul_CellMouseMove
        AddHandler dgvDosenMatkul.KeyDown, AddressOf dgvDosenMatkul_KeyDown

        lblMkListState = New Label With {
            .Dock = DockStyle.Fill,
            .BackColor = Color.White,
            .Font = New Font("Segoe UI", 8.75!),
            .ForeColor = colorMuted,
            .TextAlign = ContentAlignment.MiddleCenter,
            .Padding = New Padding(20, 0, 20, 0),
            .Visible = False
        }

        pnlMkListContainer.Controls.Add(lblMkListState)
        pnlMkListContainer.Controls.Add(dgvDosenMatkul)
        lblMkListState.BringToFront()

        pnlDosenFields.Controls.AddRange(New Control() {
            lblMatkulSection, lblMatkulSubtitle, pnlMkForm, lblMkFeedback, lblMkListTitle, pnlMkListContainer
        })
        pnlDosenFields.Height = 586

        matkulSectionReady = True
    End Sub

    Private Sub LoadExistingDosenOfferings(dosenId As Long)
        dosenOfferings.Clear()
        matkulLoadSucceeded = False
        ShowMatkulListState("Memuat daftar mata kuliah dosen...", colorMuted)

        Try
            Dim existing = EdomEvaluationRepository.GetOfferingsByDosen(dosenId)
            dosenOfferings.AddRange(existing)
            matkulLoadSucceeded = True
            SetMatkulInputsEnabled(True)
            RefreshMatkulGrid()
        Catch ex As Exception
            matkulLoadSucceeded = False
            SetMatkulInputsEnabled(False)
            ShowMatkulListState("Gagal memuat mata kuliah dari database. Periksa koneksi MySQL lalu buka ulang form ini." & vbCrLf & ex.Message, colorDanger)
        End Try
    End Sub

    Private Sub SetMatkulInputsEnabled(enabled As Boolean)
        If Not matkulSectionReady Then Return
        cmbMkProdi.Enabled = enabled
        cmbMkSemester.Enabled = enabled
        txtKodeMk.Enabled = enabled
        txtNamaMk.Enabled = enabled
        cmbMkSks.Enabled = enabled
        txtMkKelas.Enabled = enabled
        btnTambahMatkul.Enabled = enabled
        btnTambahMatkul.BackColor = If(enabled, colorNavy, Color.FromArgb(203, 213, 225))
        btnTambahMatkul.ForeColor = If(enabled, Color.White, colorMuted)
        btnTambahMatkul.Cursor = If(enabled, Cursors.Hand, Cursors.Default)
    End Sub

    Private Sub ShowMatkulListState(message As String, foreColor As Color)
        If lblMkListState Is Nothing Then Return
        lblMkListState.Text = message
        lblMkListState.ForeColor = foreColor
        lblMkListState.Visible = True
        lblMkListState.BringToFront()
    End Sub

    Private Sub RefreshMatkulGrid()
        If Not matkulSectionReady Then Return

        dgvDosenMatkul.Rows.Clear()
        lblMkListTitle.Text = "Daftar Kelas Diampu (" & dosenOfferings.Count.ToString() & ")"

        If Not matkulLoadSucceeded Then Return

        If dosenOfferings.Count = 0 Then
            ShowMatkulListState("Belum ada mata kuliah yang diampu. Isi form di atas lalu klik Tambah ke Daftar.", colorMuted)
            Return
        End If

        lblMkListState.Visible = False
        For Each item In dosenOfferings
            Dim prodiDisplay = If(String.IsNullOrWhiteSpace(item.ProdiCode), item.ProdiName, item.ProdiCode)
            Dim rowIdx = dgvDosenMatkul.Rows.Add(item.KodeMk, item.NamaMk, item.Kelas, prodiDisplay, item.Sks.ToString(), item.Semester, "Edit / Hapus")
            dgvDosenMatkul.Rows(rowIdx).Tag = item
            dgvDosenMatkul.Rows(rowIdx).Cells("colMkProdi").ToolTipText = item.ProdiName
        Next
        dgvDosenMatkul.ClearSelection()
    End Sub

    Private Sub ShowMkFeedback(message As String, isError As Boolean)
        If lblMkFeedback Is Nothing Then Return
        If String.IsNullOrWhiteSpace(message) Then
            lblMkFeedback.Visible = False
            lblMkFeedback.Text = ""
            Return
        End If
        lblMkFeedback.ForeColor = If(isError, colorDanger, colorSuccess)
        lblMkFeedback.Text = message
        lblMkFeedback.Visible = True
    End Sub

    Private Function TryAddCurrentMatkulInputs(showSuccessFeedback As Boolean) As Boolean
        Dim selectedProdi = TryCast(cmbMkProdi.SelectedItem, StudyProgramOption)
        If selectedProdi Is Nothing Then
            ShowMkFeedback("Pilih program studi target terlebih dahulu.", True)
            cmbMkProdi.Focus()
            Return False
        End If

        Dim semester = If(cmbMkSemester.SelectedItem IsNot Nothing, cmbMkSemester.SelectedItem.ToString().Trim(), "")
        Dim kode = txtKodeMk.Text.Trim().ToUpper()
        Dim nama = txtNamaMk.Text.Trim()
        Dim kelasRaw = txtMkKelas.Text.Trim()
        Dim sks As Integer = 3
        If cmbMkSks.SelectedItem IsNot Nothing Then Integer.TryParse(cmbMkSks.SelectedItem.ToString(), sks)

        If String.IsNullOrWhiteSpace(kode) Then
            ShowMkFeedback("Kode mata kuliah wajib diisi (contoh: TIK305).", True)
            txtKodeMk.Focus()
            Return False
        End If
        If kode.Length > 20 Then
            ShowMkFeedback("Kode mata kuliah maksimal 20 karakter.", True)
            txtKodeMk.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(nama) Then
            ShowMkFeedback("Nama mata kuliah wajib diisi.", True)
            txtNamaMk.Focus()
            Return False
        End If
        If nama.Length > 150 Then
            ShowMkFeedback("Nama mata kuliah maksimal 150 karakter.", True)
            txtNamaMk.Focus()
            Return False
        End If
        If String.IsNullOrWhiteSpace(kelasRaw) Then
            ShowMkFeedback("Kelas wajib diisi (contoh: TI-3A atau TI-3A, TI-3B).", True)
            txtMkKelas.Focus()
            Return False
        End If

        Dim kelasList = EdomEvaluationRepository.ParseKelasList(kelasRaw)
        If kelasList.Count = 0 Then
            ShowMkFeedback("Masukkan minimal satu nama kelas yang valid.", True)
            txtMkKelas.Focus()
            Return False
        End If

        For Each kName In kelasList
            If kName.Length > 20 Then
                ShowMkFeedback("Nama kelas '" & kName & "' melebihi 20 karakter.", True)
                txtMkKelas.Focus()
                Return False
            End If
        Next

        If editingOffering IsNot Nothing Then
            If kelasList.Count > 1 Then
                ShowMkFeedback("Saat mengubah baris, isi satu nama kelas saja (tanpa koma).", True)
                txtMkKelas.Focus()
                Return False
            End If

            Dim editedKelas = kelasList(0)
            Dim duplicateOther = dosenOfferings.Any(Function(x) Not Object.ReferenceEquals(x, editingOffering) AndAlso
                                                                x.StudyProgramId = selectedProdi.Id AndAlso
                                                                x.KodeMk.Equals(kode, StringComparison.OrdinalIgnoreCase) AndAlso
                                                                x.Kelas.Equals(editedKelas, StringComparison.OrdinalIgnoreCase) AndAlso
                                                                x.Semester.Equals(semester, StringComparison.OrdinalIgnoreCase))
            If duplicateOther Then
                ShowMkFeedback("Baris untuk " & kode & " (" & editedKelas & ") sudah ada di daftar.", True)
                txtMkKelas.Focus()
                Return False
            End If

            editingOffering.StudyProgramId = selectedProdi.Id
            editingOffering.ProdiCode = selectedProdi.Code
            editingOffering.ProdiName = selectedProdi.Name
            editingOffering.KodeMk = kode
            editingOffering.NamaMk = nama
            editingOffering.Kelas = editedKelas
            editingOffering.Sks = sks
            editingOffering.Semester = semester

            CancelEditMatkul()
            RefreshMatkulGrid()
            If showSuccessFeedback Then
                ShowMkFeedback("Baris " & kode & " (" & editedKelas & ") diperbarui.", False)
            End If
            Return True
        End If

        Dim addedCount As Integer = 0
        Dim skippedDuplicates As New List(Of String)()

        For Each kelasName In kelasList
            Dim exists = dosenOfferings.Any(Function(x) x.StudyProgramId = selectedProdi.Id AndAlso
                                                        x.KodeMk.Equals(kode, StringComparison.OrdinalIgnoreCase) AndAlso
                                                        x.Kelas.Equals(kelasName, StringComparison.OrdinalIgnoreCase) AndAlso
                                                        x.Semester.Equals(semester, StringComparison.OrdinalIgnoreCase))
            If exists Then
                skippedDuplicates.Add(kelasName)
                Continue For
            End If

            dosenOfferings.Add(New CourseOfferingItem With {
                .OfferingId = 0,
                .StudyProgramId = selectedProdi.Id,
                .ProdiCode = selectedProdi.Code,
                .ProdiName = selectedProdi.Name,
                .KodeMk = kode,
                .NamaMk = nama,
                .Kelas = kelasName,
                .Sks = sks,
                .Semester = semester
            })
            addedCount += 1
        Next

        If addedCount = 0 Then
            ShowMkFeedback("Mata kuliah " & kode & " untuk kelas tersebut sudah ada di daftar.", True)
            txtMkKelas.Focus()
            Return False
        End If

        RefreshMatkulGrid()
        txtKodeMk.Clear()
        txtNamaMk.Clear()
        txtMkKelas.Clear()
        txtKodeMk.Focus()

        If showSuccessFeedback Then
            Dim msg = addedCount.ToString() & " kelas ditambahkan ke daftar."
            If skippedDuplicates.Count > 0 Then
                msg &= " Duplikat dilewati: " & String.Join(", ", skippedDuplicates) & "."
            End If
            ShowMkFeedback(msg, False)
        End If

        Return True
    End Function

    Private Sub StartEditMatkulRow(rowIndex As Integer)
        If rowIndex < 0 OrElse rowIndex >= dgvDosenMatkul.Rows.Count Then Return
        Dim item = TryCast(dgvDosenMatkul.Rows(rowIndex).Tag, CourseOfferingItem)
        If item Is Nothing Then Return

        editingOffering = item
        isSyncingMkProdi = True
        SelectProdiCombo(cmbMkProdi, item.StudyProgramId, item.ProdiName)
        isSyncingMkProdi = False
        cmbMkSemester.SelectedItem = item.Semester
        txtKodeMk.Text = item.KodeMk
        txtNamaMk.Text = item.NamaMk
        cmbMkSks.SelectedItem = item.Sks.ToString()
        txtMkKelas.Text = item.Kelas

        btnTambahMatkul.Text = "Simpan Baris"
        btnBatalEditMk.Visible = True
        UpdateFieldWidths()
        ApplyRegions()
        ShowMkFeedback("Mengubah baris " & item.KodeMk & " (" & item.Kelas & "). Klik Simpan Baris setelah selesai.", False)
        txtKodeMk.Focus()
    End Sub

    Private Sub CancelEditMatkul()
        editingOffering = Nothing
        btnTambahMatkul.Text = "+ Tambah ke Daftar"
        btnBatalEditMk.Visible = False
        txtKodeMk.Clear()
        txtNamaMk.Clear()
        txtMkKelas.Clear()
        UpdateFieldWidths()
        ApplyRegions()
    End Sub

    Private Sub btnTambahMatkul_Click(sender As Object, e As EventArgs)
        TryAddCurrentMatkulInputs(True)
    End Sub

    Private Sub MatkulInput_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            TryAddCurrentMatkulInputs(True)
        End If
    End Sub

    Private Sub RemoveMatkulRowAt(rowIndex As Integer)
        If rowIndex < 0 OrElse rowIndex >= dgvDosenMatkul.Rows.Count Then Return
        Dim item = TryCast(dgvDosenMatkul.Rows(rowIndex).Tag, CourseOfferingItem)
        If item Is Nothing Then Return

        If item.OfferingId > 0 Then
            Try
                Dim answerCount = EdomEvaluationRepository.CountAnswersForOffering(item.OfferingId)
                If answerCount > 0 Then
                    Dim confirm = MessageBox.Show(
                        "Kelas " & item.DisplayMatkul & " sudah memiliki " & answerCount.ToString() & " data jawaban EDOM mahasiswa." & vbCrLf &
                        "Menghapus kelas ini akan ikut menghapus jawaban evaluasi tersebut saat Anda klik Simpan Perubahan." & vbCrLf & vbCrLf &
                        "Lanjutkan hapus kelas ini dari daftar?",
                        "Konfirmasi Hapus Kelas", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If confirm <> DialogResult.Yes Then Return
                End If
            Catch ex As Exception
                MessageBox.Show(
                    "Gagal memeriksa jawaban EDOM di database. Penghapusan dibatalkan agar data tidak hilang." & vbCrLf & ex.Message,
                    "Koneksi Database Bermasalah", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try
        End If

        If Object.ReferenceEquals(editingOffering, item) Then
            CancelEditMatkul()
        End If

        dosenOfferings.Remove(item)
        RefreshMatkulGrid()
        ShowMkFeedback("Kelas " & item.KodeMk & " (" & item.Kelas & ") dihapus dari daftar.", False)
    End Sub

    Private Sub dgvDosenMatkul_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex <> 6 Then Return

        e.PaintBackground(e.CellBounds, True)
        Dim btnY As Integer = e.CellBounds.Y + (e.CellBounds.Height - 24) \ 2
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim editRect As New Rectangle(e.CellBounds.X + 6, btnY, 48, 24)
        Using pathEdit = GetRoundedPath(editRect, 5),
              brEditBg As New SolidBrush(Color.FromArgb(239, 246, 255)),
              penEditBdr As New Pen(colorNavy, 1.0!)
            e.Graphics.FillPath(brEditBg, pathEdit)
            e.Graphics.DrawPath(penEditBdr, pathEdit)
        End Using
        Using fontBtn As New Font("Segoe UI Semibold", 7.75!, FontStyle.Bold),
              brText As New SolidBrush(colorNavy),
              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            e.Graphics.DrawString("Edit", fontBtn, brText, editRect, sf)
        End Using

        Dim hapusRect As New Rectangle(e.CellBounds.X + 60, btnY, 50, 24)
        Using pathHapus = GetRoundedPath(hapusRect, 5),
              brHapusBg As New SolidBrush(colorDangerBg),
              penHapusBdr As New Pen(colorDanger, 1.0!)
            e.Graphics.FillPath(brHapusBg, pathHapus)
            e.Graphics.DrawPath(penHapusBdr, pathHapus)
        End Using
        Using fontBtn As New Font("Segoe UI Semibold", 7.75!, FontStyle.Bold),
              brText As New SolidBrush(colorDanger),
              sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
            e.Graphics.DrawString("Hapus", fontBtn, brText, hapusRect, sf)
        End Using

        e.Handled = True
    End Sub

    Private Sub dgvDosenMatkul_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex <> 6 OrElse e.Button <> MouseButtons.Left Then Return

        Dim relX = e.X
        If relX >= 6 AndAlso relX <= 54 Then
            StartEditMatkulRow(e.RowIndex)
        ElseIf relX >= 60 AndAlso relX <= 110 Then
            RemoveMatkulRowAt(e.RowIndex)
        End If
    End Sub

    Private Sub dgvDosenMatkul_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return
        StartEditMatkulRow(e.RowIndex)
    End Sub

    Private Sub dgvDosenMatkul_CellMouseMove(sender As Object, e As DataGridViewCellMouseEventArgs)
        dgvDosenMatkul.Cursor = If(e.RowIndex >= 0 AndAlso e.ColumnIndex = 6, Cursors.Hand, Cursors.Default)
    End Sub

    Private Sub dgvDosenMatkul_KeyDown(sender As Object, e As KeyEventArgs)
        If dgvDosenMatkul.CurrentRow Is Nothing Then Return
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            StartEditMatkulRow(dgvDosenMatkul.CurrentRow.Index)
        ElseIf e.KeyCode = Keys.Delete Then
            e.SuppressKeyPress = True
            RemoveMatkulRowAt(dgvDosenMatkul.CurrentRow.Index)
        End If
    End Sub

    Private Sub SyncMkProdiFromHomebase(force As Boolean)
        If Not matkulSectionReady OrElse cmbProdi.SelectedItem Is Nothing Then Return
        If Not force AndAlso mkProdiManuallyChanged Then Return

        Dim homebase = TryCast(cmbProdi.SelectedItem, StudyProgramOption)
        If homebase Is Nothing Then Return

        isSyncingMkProdi = True
        SelectProdiCombo(cmbMkProdi, homebase.Id, homebase.Name)
        isSyncingMkProdi = False
    End Sub

    Private Sub cmbProdi_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbProdi.SelectedIndexChanged
        SyncMkProdiFromHomebase(False)
    End Sub

    Private Sub UpdateRoleFieldVisibility()
        Dim isDosen As Boolean = (cmbRole.SelectedItem IsNot Nothing AndAlso cmbRole.SelectedItem.ToString() = "Dosen")
        Dim offsetY As Integer = If(isDosen, 70, 0)

        pnlBody.SuspendLayout()
        ' Reset scroll offset before shifting coordinates so WinForms AutoScroll does not skew .Top values.
        pnlBody.AutoScrollPosition = New Point(0, 0)

        pnlGelarFields.Visible = isDosen
        pnlDosenFields.Visible = isDosen
        pnlMahasiswaFields.Visible = Not isDosen

        lblEmail.Top = 154 + offsetY
        pnlEmailBox.Top = 174 + offsetY
        lblPassword.Top = 228 + offsetY
        pnlPasswordBox.Top = 248 + offsetY
        lblPasswordHint.Top = 290 + offsetY
        lblProdi.Top = 316 + offsetY
        cmbProdi.Top = 336 + offsetY
        pnlDosenFields.Top = 382 + offsetY
        pnlMahasiswaFields.Top = 382

        Dim screenArea = Screen.FromControl(If(Me.Owner, Me)).WorkingArea
        Dim targetW As Integer = If(isDosen, Math.Min(740, screenArea.Width - 48), 560)
        Dim targetH As Integer = If(isDosen, Math.Min(760, screenArea.Height - 48), Math.Min(690, screenArea.Height - 48))

        If Me.ClientSize.Width <> targetW OrElse Me.ClientSize.Height <> targetH Then
            Me.ClientSize = New Size(targetW, targetH)
            CenterOverOwner()
        End If

        UpdateFieldWidths()
        ApplyRegions()
        PositionCloseButton()
        pnlBody.ResumeLayout(True)
        Me.Invalidate()
    End Sub

    Private Sub CenterOverOwner()
        Dim refBounds As Rectangle = If(Me.Owner IsNot Nothing, Me.Owner.Bounds, Screen.PrimaryScreen.WorkingArea)
        Dim screenArea As Rectangle = Screen.FromControl(If(Me.Owner, Me)).WorkingArea
        Dim targetX = Math.Max(screenArea.Left + 16, Math.Min(screenArea.Right - Me.Width - 16, refBounds.Left + (refBounds.Width - Me.Width) \ 2))
        Dim targetY = Math.Max(screenArea.Top + 16, Math.Min(screenArea.Bottom - Me.Height - 16, refBounds.Top + (refBounds.Height - Me.Height) \ 2))
        Me.Location = New Point(targetX, targetY)
    End Sub

    Private Sub UpdateFieldWidths()
        Dim contentW As Integer = Math.Max(460, Me.ClientSize.Width - 72)
        Dim halfW As Integer = (contentW - 16) \ 2
        Dim rightW As Integer = contentW - halfW - 16

        cmbRole.Width = contentW
        pnlNamaBox.Width = contentW
        txtNama.Width = contentW - 24
        pnlEmailBox.Width = contentW
        txtEmail.Width = contentW - 24
        pnlPasswordBox.Width = contentW
        picTogglePassword.Left = contentW - 36
        txtPassword.Width = contentW - 54
        cmbProdi.Width = contentW

        pnlMahasiswaFields.Width = contentW
        pnlNimBox.Width = halfW
        txtNim.Width = halfW - 24
        lblAngkatan.Left = halfW + 16
        pnlAngkatanBox.Left = halfW + 16
        pnlAngkatanBox.Width = rightW
        txtAngkatan.Width = rightW - 24
        If mhsKelasReady Then
            pnlMhsKelasBox.Width = contentW
            txtMhsKelas.Width = contentW - 24
        End If

        pnlGelarFields.Width = contentW
        pnlGelarDBox.Width = halfW
        txtGelarDepan.Width = halfW - 24
        lblGelarBelakang.Left = halfW + 16
        pnlGelarBBox.Left = halfW + 16
        pnlGelarBBox.Width = rightW
        txtGelarBelakang.Width = rightW - 24

        pnlDosenFields.Width = contentW
        pnlNidnBox.Width = contentW
        txtNidn.Width = contentW - 24

        If matkulSectionReady Then
            lblMatkulSubtitle.Width = contentW
            pnlMkForm.Width = contentW

            Dim innerW As Integer = contentW - 28
            Dim semW As Integer = Math.Min(230, Math.Max(180, innerW \ 3))
            Dim prodiW As Integer = innerW - semW - 14
            cmbMkProdi.Width = prodiW
            lblMkSemester.Left = 14 + prodiW + 14
            cmbMkSemester.Left = lblMkSemester.Left
            cmbMkSemester.Width = semW

            Dim kodeW As Integer = 132
            Dim sksW As Integer = 92
            Dim namaW As Integer = innerW - kodeW - sksW - 24
            pnlKodeMkBox.Width = kodeW
            txtKodeMk.Width = kodeW - 20
            lblMkNama.Left = 14 + kodeW + 12
            pnlNamaMkBox.Left = lblMkNama.Left
            pnlNamaMkBox.Width = namaW
            txtNamaMk.Width = namaW - 20
            lblMkSks.Left = pnlNamaMkBox.Right + 12
            cmbMkSks.Left = lblMkSks.Left
            cmbMkSks.Width = sksW

            Dim btnW As Integer = If(btnBatalEditMk.Visible, 128, 170)
            Dim cancelW As Integer = If(btnBatalEditMk.Visible, 76, 0)
            Dim kelasW As Integer = innerW - btnW - cancelW - 12
            pnlKelasMkBox.Width = kelasW
            txtMkKelas.Width = kelasW - 20
            If btnBatalEditMk.Visible Then
                btnBatalEditMk.Left = pnlKelasMkBox.Right + 8
                btnBatalEditMk.Width = 68
                btnTambahMatkul.Left = btnBatalEditMk.Right + 8
            Else
                btnTambahMatkul.Left = pnlKelasMkBox.Right + 12
            End If
            btnTambahMatkul.Width = btnW

            lblMkFeedback.Width = contentW
            pnlMkListContainer.Width = contentW
        End If
    End Sub

    Private Sub cmbRole_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbRole.SelectedIndexChanged
        UpdateRoleFieldVisibility()
    End Sub

    Private Sub ApplyRegions()
        Me.Region = New Region(GetRoundedPath(New Rectangle(0, 0, Me.Width, Me.Height), 12))
        btnBatal.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnBatal.Width, btnBatal.Height), 6))
        btnSimpan.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnSimpan.Width, btnSimpan.Height), 6))
        btnClose.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnClose.Width, btnClose.Height), 6))

        Dim boxes = {pnlNamaBox, pnlEmailBox, pnlPasswordBox, pnlNidnBox, pnlGelarDBox, pnlGelarBBox, pnlNimBox, pnlAngkatanBox}
        For Each box In boxes
            If box IsNot Nothing Then
                box.Region = New Region(GetRoundedPath(New Rectangle(0, 0, box.Width, box.Height), 6))
            End If
        Next

        If mhsKelasReady AndAlso pnlMhsKelasBox IsNot Nothing Then
            pnlMhsKelasBox.Region = New Region(GetRoundedPath(New Rectangle(0, 0, pnlMhsKelasBox.Width, pnlMhsKelasBox.Height), 6))
        End If

        If matkulSectionReady Then
            btnTambahMatkul.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnTambahMatkul.Width, btnTambahMatkul.Height), 6))
            btnBatalEditMk.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnBatalEditMk.Width, btnBatalEditMk.Height), 6))
            For Each mkBox In {pnlKodeMkBox, pnlNamaMkBox, pnlKelasMkBox}
                mkBox.Region = New Region(GetRoundedPath(New Rectangle(0, 0, mkBox.Width, mkBox.Height), 6))
            Next
        End If
    End Sub

    Private Sub pnlMkForm_Paint(sender As Object, e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using path = GetRoundedPath(New Rectangle(0, 0, pnlMkForm.Width - 1, pnlMkForm.Height - 1), 8),
              pen As New Pen(colorBorder, 1.0!)
            e.Graphics.DrawPath(pen, path)
        End Using
    End Sub

    Private Sub pnlMkListContainer_Paint(sender As Object, e As PaintEventArgs)
        Using pen As New Pen(colorBorder, 1.0!)
            e.Graphics.DrawRectangle(pen, 0, 0, pnlMkListContainer.Width - 1, pnlMkListContainer.Height - 1)
        End Using
    End Sub

    Private Sub MkBox_Paint(sender As Object, e As PaintEventArgs)
        Dim box = CType(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim isFocus = (box Is focusedBox)
        Dim bdrColor = If(isFocus, colorNavy, colorInputBorder)
        Using path = GetRoundedPath(New Rectangle(0, 0, box.Width - 1, box.Height - 1), 6),
              pen As New Pen(bdrColor, If(isFocus, 1.5!, 1.0!))
            e.Graphics.DrawPath(pen, path)
        End Using
    End Sub

    Private Sub PositionCloseButton()
        If btnClose IsNot Nothing AndAlso pnlHeader IsNot Nothing Then
            btnClose.Location = New Point(pnlHeader.ClientSize.Width - btnClose.Width - 24, 18)
            btnClose.BringToFront()
        End If
    End Sub

    Private Sub pnlHeader_Resize(sender As Object, e As EventArgs) Handles pnlHeader.Resize
        PositionCloseButton()
    End Sub

    Private Sub AkunModalForm_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using penBdr As New Pen(Color.FromArgb(203, 213, 225), 1.0!)
            e.Graphics.DrawPath(penBdr, GetRoundedPath(New Rectangle(0, 0, Me.Width - 1, Me.Height - 1), 12))
        End Using
    End Sub

    ' Input Focus Highlight
    Private Sub Input_Enter(sender As Object, e As EventArgs) Handles txtNama.Enter, txtEmail.Enter, txtPassword.Enter,
                                                                      txtNidn.Enter, txtGelarDepan.Enter, txtGelarBelakang.Enter,
                                                                      txtNim.Enter, txtAngkatan.Enter
        Dim tb = CType(sender, TextBox)
        focusedBox = TryCast(tb.Parent, Panel)
        If focusedBox IsNot Nothing Then focusedBox.Invalidate()
    End Sub

    Private Sub Input_Leave(sender As Object, e As EventArgs) Handles txtNama.Leave, txtEmail.Leave, txtPassword.Leave,
                                                                      txtNidn.Leave, txtGelarDepan.Leave, txtGelarBelakang.Leave,
                                                                      txtNim.Leave, txtAngkatan.Leave
        Dim prevBox = focusedBox
        focusedBox = Nothing
        If prevBox IsNot Nothing Then prevBox.Invalidate()
    End Sub

    Private Sub Box_Paint(sender As Object, e As PaintEventArgs) Handles pnlNamaBox.Paint, pnlEmailBox.Paint, pnlPasswordBox.Paint,
                                                                         pnlNidnBox.Paint, pnlGelarDBox.Paint, pnlGelarBBox.Paint,
                                                                         pnlNimBox.Paint, pnlAngkatanBox.Paint
        Dim box = CType(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim isFocus = (box Is focusedBox)
        Dim bdrColor = If(isFocus, colorNavy, colorBorder)
        Using path = GetRoundedPath(New Rectangle(0, 0, box.Width - 1, box.Height - 1), 6),
              pen As New Pen(bdrColor, If(isFocus, 1.5!, 1.0!))
            e.Graphics.DrawPath(pen, path)
        End Using
    End Sub

    ' Toggle Mask Password
    Private Sub picTogglePassword_Click(sender As Object, e As EventArgs) Handles picTogglePassword.Click
        txtPassword.UseSystemPasswordChar = Not txtPassword.UseSystemPasswordChar
        picTogglePassword.Invalidate()
    End Sub

    Private Sub picTogglePassword_Paint(sender As Object, e As PaintEventArgs) Handles picTogglePassword.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Using pen As New Pen(colorMuted, 1.4!)
            Dim ptsTop() As Point = {New Point(2, 9), New Point(10, 4), New Point(18, 9)}
            Dim ptsBtm() As Point = {New Point(2, 9), New Point(10, 14), New Point(18, 9)}
            e.Graphics.DrawCurve(pen, ptsTop)
            e.Graphics.DrawCurve(pen, ptsBtm)
            Using br As New SolidBrush(colorMuted)
                e.Graphics.FillEllipse(br, 8, 7, 4, 4)
            End Using
            If txtPassword.UseSystemPasswordChar Then
                e.Graphics.DrawLine(pen, 3, 3, 17, 15)
            End If
        End Using
    End Sub

    ' Tombol Batal & Tutup
    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click, btnClose.Click
        Me.DialogResult = If(accountSavedInModal, DialogResult.OK, DialogResult.Cancel)
        Me.Close()
    End Sub

    Private Sub btnClose_MouseEnter(sender As Object, e As EventArgs) Handles btnClose.MouseEnter
        btnClose.BackColor = Color.FromArgb(241, 245, 249)
        btnClose.ForeColor = Color.FromArgb(15, 23, 42)
    End Sub

    Private Sub btnClose_MouseLeave(sender As Object, e As EventArgs) Handles btnClose.MouseLeave
        btnClose.BackColor = Color.White
        btnClose.ForeColor = colorMuted
    End Sub

    Private Sub btnSimpan_MouseEnter(sender As Object, e As EventArgs) Handles btnSimpan.MouseEnter
        btnSimpan.BackColor = colorNavyHover
    End Sub

    Private Sub btnSimpan_MouseLeave(sender As Object, e As EventArgs) Handles btnSimpan.MouseLeave
        btnSimpan.BackColor = colorNavy
    End Sub

    Private Sub btnBatal_MouseEnter(sender As Object, e As EventArgs) Handles btnBatal.MouseEnter
        btnBatal.BackColor = Color.FromArgb(241, 245, 249)
    End Sub

    Private Sub btnBatal_MouseLeave(sender As Object, e As EventArgs) Handles btnBatal.MouseLeave
        btnBatal.BackColor = Color.White
    End Sub

    ' Validasi dan Simpan
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim roleStr = If(cmbRole.SelectedItem IsNot Nothing, cmbRole.SelectedItem.ToString().ToLower(), "mahasiswa")
        Dim nama = txtNama.Text.Trim()
        Dim email = txtEmail.Text.Trim()
        Dim password = txtPassword.Text.Trim()
        Dim selectedProdi = TryCast(cmbProdi.SelectedItem, StudyProgramOption)
        Dim prodiName = If(selectedProdi IsNot Nothing, selectedProdi.Name, If(cmbProdi.SelectedItem IsNot Nothing, cmbProdi.SelectedItem.ToString(), "Teknik Informatika"))
        Dim prodiId = If(selectedProdi IsNot Nothing, selectedProdi.Id, AkunRepository.GetProdiId(prodiName))

        ' Validasi Nama
        If String.IsNullOrWhiteSpace(nama) Then
            MessageBox.Show("Nama lengkap pengguna wajib diisi.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNama.Focus()
            Return
        End If

        ' Validasi Email
        If String.IsNullOrWhiteSpace(email) OrElse Not email.Contains("@") Then
            MessageBox.Show("Email kampus tidak valid. Pastikan format email sudah benar (contoh: user@pnj.ac.id).", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return
        End If

        ' Validasi Kata Sandi
        If Not isEditMode Then
            If String.IsNullOrEmpty(password) Then
                MessageBox.Show("Kata sandi awal wajib diisi untuk akun baru.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return
            End If
            If password.Length < AkunRepository.MinPasswordLength Then
                MessageBox.Show($"Kata sandi terlalu pendek. Gunakan minimal {AkunRepository.MinPasswordLength} karakter.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return
            End If
        Else
            If Not String.IsNullOrEmpty(password) AndAlso password.Length < AkunRepository.MinPasswordLength Then
                MessageBox.Show($"Kata sandi baru terlalu pendek. Gunakan minimal {AkunRepository.MinPasswordLength} karakter.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Focus()
                Return
            End If
        End If

        ' Validasi Role Specific
        Dim nidnVal As String = ""
        Dim gelarDVal As String = ""
        Dim gelarBVal As String = ""
        Dim nimVal As String = ""
        Dim angkatanVal As Integer = 2024
        Dim mhsKelasVal As String = ""

        If roleStr = "dosen" Then
            nidnVal = txtNidn.Text.Trim()
            If String.IsNullOrWhiteSpace(nidnVal) Then
                MessageBox.Show("Nomor Induk Dosen Nasional (NIDN) wajib diisi.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNidn.Focus()
                Return
            End If
            gelarDVal = txtGelarDepan.Text.Trim()
            gelarBVal = txtGelarBelakang.Text.Trim()

            If matkulLoadSucceeded AndAlso
               (Not String.IsNullOrWhiteSpace(txtKodeMk.Text) OrElse Not String.IsNullOrWhiteSpace(txtNamaMk.Text) OrElse Not String.IsNullOrWhiteSpace(txtMkKelas.Text)) Then
                Dim promptText = If(editingOffering IsNot Nothing,
                    "Anda sedang mengubah baris mata kuliah yang belum disimpan. Simpan perubahan baris tersebut sebelum menyimpan akun?",
                    "Anda mengisi input mata kuliah yang belum ditambahkan ke daftar. Tambahkan ke daftar sebelum menyimpan akun?")
                Dim prompt = MessageBox.Show(
                    promptText,
                    "Input Mata Kuliah Belum Disimpan", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                If prompt = DialogResult.Cancel Then Return
                If prompt = DialogResult.Yes Then
                    If Not TryAddCurrentMatkulInputs(False) Then Return
                End If
            End If
        Else
            nimVal = txtNim.Text.Trim()
            If String.IsNullOrWhiteSpace(nimVal) Then
                MessageBox.Show("Nomor Induk Mahasiswa (NIM) wajib diisi.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtNim.Focus()
                Return
            End If
            If Not Integer.TryParse(txtAngkatan.Text.Trim(), angkatanVal) OrElse angkatanVal < 2000 OrElse angkatanVal > 2035 Then
                MessageBox.Show("Tahun angkatan harus berupa angka 4 digit yang valid (contoh: 2024).", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtAngkatan.Focus()
                Return
            End If
            mhsKelasVal = txtMhsKelas.Text.Trim().ToUpper()
            If String.IsNullOrWhiteSpace(mhsKelasVal) Then
                MessageBox.Show("Kelas mahasiswa wajib diisi (contoh: TI-3C).", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtMhsKelas.Focus()
                Return
            End If
            If mhsKelasVal.Length > 20 Then
                MessageBox.Show("Nama kelas mahasiswa maksimal 20 karakter.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtMhsKelas.Focus()
                Return
            End If
        End If

        ' Eksekusi Simpan / Update
        Dim err As String = ""
        If Not isEditMode Then
            Dim newAcc As New UserAccountModel With {
                .Role = roleStr,
                .Nama = nama,
                .Email = email,
                .PasswordHash = password,
                .ProdiId = prodiId,
                .Prodi = prodiName,
                .Nidn = nidnVal,
                .GelarDepan = gelarDVal,
                .GelarBelakang = gelarBVal,
                .Nim = nimVal,
                .Angkatan = angkatanVal,
                .Kelas = mhsKelasVal
            }
            If Not AkunRepository.CreateAccount(newAcc, err) Then
                MessageBox.Show(err, "Gagal Menambahkan Akun", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            accountSavedInModal = True
            targetAccount = newAcc
            isEditMode = True
            cmbRole.Enabled = False
            lblTitle.Text = "Edit Akun Pengguna"
            btnSimpan.Text = "Simpan Perubahan"
            txtPassword.Clear()
            lblPassword.Text = "KATA SANDI (KOSONGKAN JIKA TIDAK DIUBAH)"
            lblPasswordHint.Text = $"Opsional. Jika diisi, gunakan minimal {AkunRepository.MinPasswordLength} karakter"
            txtPassword.PlaceholderText = "Masukkan kata sandi baru (opsional)"

            Dim mkInfo As String = ""
            If roleStr = "dosen" AndAlso dosenOfferings.Count > 0 Then
                Dim mkErr As String = ""
                If Not EdomEvaluationRepository.SaveDosenOfferings(newAcc.Id, dosenOfferings, mkErr) Then
                    MessageBox.Show(
                        "Akun dosen berhasil dibuat, tetapi daftar mata kuliah gagal disimpan ke database:" & vbCrLf & mkErr & vbCrLf & vbCrLf &
                        "Perbaiki daftar mata kuliah lalu klik Simpan Perubahan.",
                        "Peringatan Simpan Mata Kuliah", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                mkInfo = " dengan " & dosenOfferings.Count.ToString() & " kelas mata kuliah"
            End If

            MessageBox.Show("Akun " & roleStr & " untuk '" & nama & "' berhasil dibuat" & mkInfo & ".", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            targetAccount.Nama = nama
            targetAccount.Email = email
            targetAccount.ProdiId = prodiId
            targetAccount.Prodi = prodiName
            If roleStr = "dosen" Then
                targetAccount.Nidn = nidnVal
                targetAccount.GelarDepan = gelarDVal
                targetAccount.GelarBelakang = gelarBVal
            Else
                targetAccount.Nim = nimVal
                targetAccount.Angkatan = angkatanVal
                targetAccount.Kelas = mhsKelasVal
            End If

            If Not AkunRepository.UpdateAccount(targetAccount, password, err) Then
                MessageBox.Show(err, "Gagal Memperbarui Akun", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            accountSavedInModal = True

            Dim mkInfo As String = ""
            If roleStr = "dosen" AndAlso matkulLoadSucceeded Then
                Dim mkErr As String = ""
                If Not EdomEvaluationRepository.SaveDosenOfferings(targetAccount.Id, dosenOfferings, mkErr) Then
                    MessageBox.Show(
                        "Profil dosen berhasil diperbarui, tetapi daftar mata kuliah gagal disimpan:" & vbCrLf & mkErr,
                        "Gagal Menyimpan Mata Kuliah", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
                End If
                mkInfo = " Daftar mata kuliah diperbarui (" & dosenOfferings.Count.ToString() & " kelas)."
            End If

            Dim passInfo = If(Not String.IsNullOrWhiteSpace(password), " Kata sandi berhasil diperbarui.", "")
            MessageBox.Show("Perubahan akun untuk '" & nama & "' berhasil disimpan." & passInfo & mkInfo, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    ' Header Dragging
    Private isDragging As Boolean = False
    Private dragCursorPoint As Point
    Private dragFormPoint As Point

    Private Sub pnlHeader_MouseDown(sender As Object, e As MouseEventArgs) Handles pnlHeader.MouseDown, lblTitle.MouseDown, lblSubtitle.MouseDown
        isDragging = True
        dragCursorPoint = Cursor.Position
        dragFormPoint = Me.Location
    End Sub

    Private Sub pnlHeader_MouseMove(sender As Object, e As MouseEventArgs) Handles pnlHeader.MouseMove, lblTitle.MouseMove, lblSubtitle.MouseMove
        If isDragging Then
            Dim diff = Point.Subtract(Cursor.Position, New Size(dragCursorPoint))
            Me.Location = Point.Add(dragFormPoint, New Size(diff))
        End If
    End Sub

    Private Sub pnlHeader_MouseUp(sender As Object, e As MouseEventArgs) Handles pnlHeader.MouseUp, lblTitle.MouseUp, lblSubtitle.MouseUp
        isDragging = False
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

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData = Keys.Enter AndAlso dgvDosenMatkul IsNot Nothing AndAlso dgvDosenMatkul.Focused AndAlso dgvDosenMatkul.CurrentRow IsNot Nothing Then
            StartEditMatkulRow(dgvDosenMatkul.CurrentRow.Index)
            Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    Private Sub lblPasswordHint_Click(sender As Object, e As EventArgs) Handles lblPasswordHint.Click

    End Sub
End Class

