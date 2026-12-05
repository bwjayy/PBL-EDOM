<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AkunModalForm
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    Friend WithEvents pnlMainCard As System.Windows.Forms.Panel
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblSubtitle As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button

    Friend WithEvents pnlFooter As System.Windows.Forms.Panel
    Friend WithEvents btnBatal As System.Windows.Forms.Button
    Friend WithEvents btnSimpan As System.Windows.Forms.Button

    Friend WithEvents pnlBody As System.Windows.Forms.Panel

    ' Input Controls
    Friend WithEvents lblRole As System.Windows.Forms.Label
    Friend WithEvents cmbRole As System.Windows.Forms.ComboBox

    Friend WithEvents lblNama As System.Windows.Forms.Label
    Friend WithEvents pnlNamaBox As System.Windows.Forms.Panel
    Friend WithEvents txtNama As System.Windows.Forms.TextBox

    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents pnlEmailBox As System.Windows.Forms.Panel
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox

    Friend WithEvents lblPassword As System.Windows.Forms.Label
    Friend WithEvents pnlPasswordBox As System.Windows.Forms.Panel
    Friend WithEvents txtPassword As System.Windows.Forms.TextBox
    Friend WithEvents picTogglePassword As System.Windows.Forms.PictureBox
    Friend WithEvents lblPasswordHint As System.Windows.Forms.Label

    Friend WithEvents lblProdi As System.Windows.Forms.Label
    Friend WithEvents cmbProdi As System.Windows.Forms.ComboBox

    ' Dynamic Role Panels
    Friend WithEvents pnlGelarFields As System.Windows.Forms.Panel
    Friend WithEvents pnlDosenFields As System.Windows.Forms.Panel
    Friend WithEvents lblNidn As System.Windows.Forms.Label
    Friend WithEvents pnlNidnBox As System.Windows.Forms.Panel
    Friend WithEvents txtNidn As System.Windows.Forms.TextBox
    Friend WithEvents lblGelarDepan As System.Windows.Forms.Label
    Friend WithEvents pnlGelarDBox As System.Windows.Forms.Panel
    Friend WithEvents txtGelarDepan As System.Windows.Forms.TextBox
    Friend WithEvents lblGelarBelakang As System.Windows.Forms.Label
    Friend WithEvents pnlGelarBBox As System.Windows.Forms.Panel
    Friend WithEvents txtGelarBelakang As System.Windows.Forms.TextBox

    Friend WithEvents pnlMahasiswaFields As System.Windows.Forms.Panel
    Friend WithEvents lblNim As System.Windows.Forms.Label
    Friend WithEvents pnlNimBox As System.Windows.Forms.Panel
    Friend WithEvents txtNim As System.Windows.Forms.TextBox
    Friend WithEvents lblAngkatan As System.Windows.Forms.Label
    Friend WithEvents pnlAngkatanBox As System.Windows.Forms.Panel
    Friend WithEvents txtAngkatan As System.Windows.Forms.TextBox

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlMainCard = New Panel()
        pnlBody = New Panel()
        pnlMahasiswaFields = New Panel()
        pnlAngkatanBox = New Panel()
        txtAngkatan = New TextBox()
        lblAngkatan = New Label()
        pnlNimBox = New Panel()
        txtNim = New TextBox()
        lblNim = New Label()
        pnlDosenFields = New Panel()
        pnlNidnBox = New Panel()
        txtNidn = New TextBox()
        lblNidn = New Label()
        pnlGelarFields = New Panel()
        pnlGelarBBox = New Panel()
        txtGelarBelakang = New TextBox()
        lblGelarBelakang = New Label()
        pnlGelarDBox = New Panel()
        txtGelarDepan = New TextBox()
        lblGelarDepan = New Label()
        cmbProdi = New ComboBox()
        lblProdi = New Label()
        lblPasswordHint = New Label()
        pnlPasswordBox = New Panel()
        picTogglePassword = New PictureBox()
        txtPassword = New TextBox()
        lblPassword = New Label()
        pnlEmailBox = New Panel()
        txtEmail = New TextBox()
        lblEmail = New Label()
        pnlNamaBox = New Panel()
        txtNama = New TextBox()
        lblNama = New Label()
        cmbRole = New ComboBox()
        lblRole = New Label()
        pnlFooter = New Panel()
        btnSimpan = New Button()
        btnBatal = New Button()
        pnlHeader = New Panel()
        btnClose = New Button()
        lblSubtitle = New Label()
        lblTitle = New Label()
        pnlMainCard.SuspendLayout()
        pnlBody.SuspendLayout()
        pnlMahasiswaFields.SuspendLayout()
        pnlAngkatanBox.SuspendLayout()
        pnlNimBox.SuspendLayout()
        pnlDosenFields.SuspendLayout()
        pnlNidnBox.SuspendLayout()
        pnlGelarFields.SuspendLayout()
        pnlGelarBBox.SuspendLayout()
        pnlGelarDBox.SuspendLayout()
        pnlPasswordBox.SuspendLayout()
        CType(picTogglePassword, ComponentModel.ISupportInitialize).BeginInit()
        pnlEmailBox.SuspendLayout()
        pnlNamaBox.SuspendLayout()
        pnlFooter.SuspendLayout()
        pnlHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlMainCard
        ' 
        pnlMainCard.BackColor = Color.White
        pnlMainCard.Controls.Add(pnlBody)
        pnlMainCard.Controls.Add(pnlFooter)
        pnlMainCard.Controls.Add(pnlHeader)
        pnlMainCard.Dock = DockStyle.Fill
        pnlMainCard.Location = New Point(0, 0)
        pnlMainCard.Name = "pnlMainCard"
        pnlMainCard.Size = New Size(560, 680)
        pnlMainCard.TabIndex = 0
        ' 
        ' pnlBody
        ' 
        pnlBody.AutoScroll = True
        pnlBody.BackColor = Color.White
        pnlBody.Controls.Add(pnlMahasiswaFields)
        pnlBody.Controls.Add(pnlDosenFields)
        pnlBody.Controls.Add(cmbProdi)
        pnlBody.Controls.Add(lblProdi)
        pnlBody.Controls.Add(lblPasswordHint)
        pnlBody.Controls.Add(pnlPasswordBox)
        pnlBody.Controls.Add(lblPassword)
        pnlBody.Controls.Add(pnlEmailBox)
        pnlBody.Controls.Add(lblEmail)
        pnlBody.Controls.Add(pnlGelarFields)
        pnlBody.Controls.Add(pnlNamaBox)
        pnlBody.Controls.Add(lblNama)
        pnlBody.Controls.Add(cmbRole)
        pnlBody.Controls.Add(lblRole)
        pnlBody.Dock = DockStyle.Fill
        pnlBody.Location = New Point(0, 72)
        pnlBody.Name = "pnlBody"
        pnlBody.Padding = New Padding(28, 12, 28, 20)
        pnlBody.Size = New Size(560, 540)
        pnlBody.TabIndex = 1
        ' 
        ' pnlMahasiswaFields
        ' 
        pnlMahasiswaFields.Controls.Add(pnlAngkatanBox)
        pnlMahasiswaFields.Controls.Add(lblAngkatan)
        pnlMahasiswaFields.Controls.Add(pnlNimBox)
        pnlMahasiswaFields.Controls.Add(lblNim)
        pnlMahasiswaFields.Location = New Point(28, 382)
        pnlMahasiswaFields.Name = "pnlMahasiswaFields"
        pnlMahasiswaFields.Size = New Size(488, 76)
        pnlMahasiswaFields.TabIndex = 13
        ' 
        ' pnlAngkatanBox
        ' 
        pnlAngkatanBox.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlAngkatanBox.Controls.Add(txtAngkatan)
        pnlAngkatanBox.Location = New Point(256, 26)
        pnlAngkatanBox.Name = "pnlAngkatanBox"
        pnlAngkatanBox.Size = New Size(232, 38)
        pnlAngkatanBox.TabIndex = 3
        ' 
        ' txtAngkatan
        ' 
        txtAngkatan.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtAngkatan.BorderStyle = BorderStyle.None
        txtAngkatan.Font = New Font("Segoe UI", 9.5F)
        txtAngkatan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtAngkatan.Location = New Point(12, 9)
        txtAngkatan.Name = "txtAngkatan"
        txtAngkatan.PlaceholderText = "Contoh: 2024"
        txtAngkatan.Size = New Size(208, 22)
        txtAngkatan.TabIndex = 0
        ' 
        ' lblAngkatan
        ' 
        lblAngkatan.AutoSize = True
        lblAngkatan.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblAngkatan.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblAngkatan.Location = New Point(256, 8)
        lblAngkatan.Name = "lblAngkatan"
        lblAngkatan.Size = New Size(93, 19)
        lblAngkatan.TabIndex = 2
        lblAngkatan.Text = "ANGKATAN *"
        ' 
        ' pnlNimBox
        ' 
        pnlNimBox.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlNimBox.Controls.Add(txtNim)
        pnlNimBox.Location = New Point(0, 26)
        pnlNimBox.Name = "pnlNimBox"
        pnlNimBox.Size = New Size(240, 38)
        pnlNimBox.TabIndex = 1
        ' 
        ' txtNim
        ' 
        txtNim.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtNim.BorderStyle = BorderStyle.None
        txtNim.Font = New Font("Segoe UI", 9.5F)
        txtNim.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtNim.Location = New Point(12, 9)
        txtNim.Name = "txtNim"
        txtNim.PlaceholderText = "Nomor Induk Mahasiswa"
        txtNim.Size = New Size(216, 22)
        txtNim.TabIndex = 0
        ' 
        ' lblNim
        ' 
        lblNim.AutoSize = True
        lblNim.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblNim.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblNim.Location = New Point(0, 8)
        lblNim.Name = "lblNim"
        lblNim.Size = New Size(252, 19)
        lblNim.TabIndex = 0
        lblNim.Text = "NIM (NOMOR INDUK MAHASISWA) *"
        ' 
        ' pnlGelarFields
        ' 
        pnlGelarFields.Controls.Add(pnlGelarBBox)
        pnlGelarFields.Controls.Add(lblGelarBelakang)
        pnlGelarFields.Controls.Add(pnlGelarDBox)
        pnlGelarFields.Controls.Add(lblGelarDepan)
        pnlGelarFields.Location = New Point(28, 148)
        pnlGelarFields.Name = "pnlGelarFields"
        pnlGelarFields.Size = New Size(488, 62)
        pnlGelarFields.TabIndex = 4
        pnlGelarFields.Visible = False
        ' 
        ' pnlGelarBBox
        ' 
        pnlGelarBBox.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlGelarBBox.Controls.Add(txtGelarBelakang)
        pnlGelarBBox.Location = New Point(256, 20)
        pnlGelarBBox.Name = "pnlGelarBBox"
        pnlGelarBBox.Size = New Size(232, 38)
        pnlGelarBBox.TabIndex = 3
        ' 
        ' txtGelarBelakang
        ' 
        txtGelarBelakang.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtGelarBelakang.BorderStyle = BorderStyle.None
        txtGelarBelakang.Font = New Font("Segoe UI", 9.5F)
        txtGelarBelakang.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtGelarBelakang.Location = New Point(12, 9)
        txtGelarBelakang.Name = "txtGelarBelakang"
        txtGelarBelakang.PlaceholderText = "Contoh: S.Kom., M.T."
        txtGelarBelakang.Size = New Size(208, 22)
        txtGelarBelakang.TabIndex = 0
        ' 
        ' lblGelarBelakang
        ' 
        lblGelarBelakang.AutoSize = True
        lblGelarBelakang.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblGelarBelakang.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblGelarBelakang.Location = New Point(256, 2)
        lblGelarBelakang.Name = "lblGelarBelakang"
        lblGelarBelakang.Size = New Size(208, 19)
        lblGelarBelakang.TabIndex = 2
        lblGelarBelakang.Text = "GELAR BELAKANG (OPSIONAL)"
        ' 
        ' pnlGelarDBox
        ' 
        pnlGelarDBox.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlGelarDBox.Controls.Add(txtGelarDepan)
        pnlGelarDBox.Location = New Point(0, 20)
        pnlGelarDBox.Name = "pnlGelarDBox"
        pnlGelarDBox.Size = New Size(240, 38)
        pnlGelarDBox.TabIndex = 1
        ' 
        ' txtGelarDepan
        ' 
        txtGelarDepan.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtGelarDepan.BorderStyle = BorderStyle.None
        txtGelarDepan.Font = New Font("Segoe UI", 9.5F)
        txtGelarDepan.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtGelarDepan.Location = New Point(12, 9)
        txtGelarDepan.Name = "txtGelarDepan"
        txtGelarDepan.PlaceholderText = "Contoh: Dr. / Ir."
        txtGelarDepan.Size = New Size(216, 22)
        txtGelarDepan.TabIndex = 0
        ' 
        ' lblGelarDepan
        ' 
        lblGelarDepan.AutoSize = True
        lblGelarDepan.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblGelarDepan.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblGelarDepan.Location = New Point(0, 2)
        lblGelarDepan.Name = "lblGelarDepan"
        lblGelarDepan.Size = New Size(182, 19)
        lblGelarDepan.TabIndex = 0
        lblGelarDepan.Text = "GELAR DEPAN (OPSIONAL)"
        ' 
        ' pnlDosenFields
        ' 
        pnlDosenFields.Controls.Add(pnlNidnBox)
        pnlDosenFields.Controls.Add(lblNidn)
        pnlDosenFields.Location = New Point(28, 382)
        pnlDosenFields.Name = "pnlDosenFields"
        pnlDosenFields.Size = New Size(488, 66)
        pnlDosenFields.TabIndex = 12
        pnlDosenFields.Visible = False
        ' 
        ' pnlNidnBox
        ' 
        pnlNidnBox.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlNidnBox.Controls.Add(txtNidn)
        pnlNidnBox.Location = New Point(0, 22)
        pnlNidnBox.Name = "pnlNidnBox"
        pnlNidnBox.Size = New Size(488, 38)
        pnlNidnBox.TabIndex = 1
        ' 
        ' txtNidn
        ' 
        txtNidn.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtNidn.BorderStyle = BorderStyle.None
        txtNidn.Font = New Font("Segoe UI", 9.5F)
        txtNidn.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtNidn.Location = New Point(12, 9)
        txtNidn.Name = "txtNidn"
        txtNidn.PlaceholderText = "10 Digit NIDN Dosen"
        txtNidn.Size = New Size(464, 22)
        txtNidn.TabIndex = 0
        ' 
        ' lblNidn
        ' 
        lblNidn.AutoSize = True
        lblNidn.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblNidn.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblNidn.Location = New Point(0, 4)
        lblNidn.Name = "lblNidn"
        lblNidn.Size = New Size(297, 19)
        lblNidn.TabIndex = 0
        lblNidn.Text = "NIDN (NOMOR INDUK DOSEN NASIONAL) *"
        ' 
        ' cmbProdi
        ' 
        cmbProdi.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        cmbProdi.DropDownStyle = ComboBoxStyle.DropDownList
        cmbProdi.FlatStyle = FlatStyle.Flat
        cmbProdi.Font = New Font("Segoe UI", 9.5F)
        cmbProdi.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        cmbProdi.FormattingEnabled = True
        cmbProdi.Items.AddRange(New Object() {"Teknik Informatika", "Teknik Multimedia dan Jaringan", "Teknik Multimedia Digital", "Rekayasa Keamanan Siber"})
        cmbProdi.Location = New Point(28, 336)
        cmbProdi.Name = "cmbProdi"
        cmbProdi.Size = New Size(488, 29)
        cmbProdi.TabIndex = 11
        ' 
        ' lblProdi
        ' 
        lblProdi.AutoSize = True
        lblProdi.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblProdi.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblProdi.Location = New Point(28, 316)
        lblProdi.Name = "lblProdi"
        lblProdi.Size = New Size(132, 19)
        lblProdi.TabIndex = 10
        lblProdi.Text = "PROGRAM STUDI *"
        ' 
        ' lblPasswordHint
        ' 
        lblPasswordHint.AutoSize = True
        lblPasswordHint.Font = New Font("Segoe UI", 7.5F)
        lblPasswordHint.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblPasswordHint.Location = New Point(28, 290)
        lblPasswordHint.Name = "lblPasswordHint"
        lblPasswordHint.Size = New Size(116, 17)
        lblPasswordHint.TabIndex = 9
        lblPasswordHint.Text = "Minimal 6 karakter"
        ' 
        ' pnlPasswordBox
        ' 
        pnlPasswordBox.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlPasswordBox.Controls.Add(picTogglePassword)
        pnlPasswordBox.Controls.Add(txtPassword)
        pnlPasswordBox.Location = New Point(28, 248)
        pnlPasswordBox.Name = "pnlPasswordBox"
        pnlPasswordBox.Size = New Size(488, 38)
        pnlPasswordBox.TabIndex = 8
        ' 
        ' picTogglePassword
        ' 
        picTogglePassword.Cursor = Cursors.Hand
        picTogglePassword.Location = New Point(452, 9)
        picTogglePassword.Name = "picTogglePassword"
        picTogglePassword.Size = New Size(24, 20)
        picTogglePassword.TabIndex = 1
        picTogglePassword.TabStop = False
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtPassword.BorderStyle = BorderStyle.None
        txtPassword.Font = New Font("Segoe UI", 9.5F)
        txtPassword.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtPassword.Location = New Point(12, 9)
        txtPassword.Name = "txtPassword"
        txtPassword.PlaceholderText = "Masukkan kata sandi baru"
        txtPassword.Size = New Size(434, 22)
        txtPassword.TabIndex = 0
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblPassword.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblPassword.Location = New Point(28, 228)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(98, 19)
        lblPassword.TabIndex = 7
        lblPassword.Text = "KATA SANDI *"
        ' 
        ' pnlEmailBox
        ' 
        pnlEmailBox.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlEmailBox.Controls.Add(txtEmail)
        pnlEmailBox.Location = New Point(28, 174)
        pnlEmailBox.Name = "pnlEmailBox"
        pnlEmailBox.Size = New Size(488, 38)
        pnlEmailBox.TabIndex = 6
        ' 
        ' txtEmail
        ' 
        txtEmail.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtEmail.BorderStyle = BorderStyle.None
        txtEmail.Font = New Font("Segoe UI", 9.5F)
        txtEmail.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtEmail.Location = New Point(12, 9)
        txtEmail.Name = "txtEmail"
        txtEmail.PlaceholderText = "nama@pnj.ac.id"
        txtEmail.Size = New Size(464, 22)
        txtEmail.TabIndex = 0
        ' 
        ' lblEmail
        ' 
        lblEmail.AutoSize = True
        lblEmail.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblEmail.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblEmail.Location = New Point(28, 154)
        lblEmail.Name = "lblEmail"
        lblEmail.Size = New Size(120, 19)
        lblEmail.TabIndex = 5
        lblEmail.Text = "EMAIL KAMPUS *"
        ' 
        ' pnlNamaBox
        ' 
        pnlNamaBox.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlNamaBox.Controls.Add(txtNama)
        pnlNamaBox.Location = New Point(28, 100)
        pnlNamaBox.Name = "pnlNamaBox"
        pnlNamaBox.Size = New Size(488, 38)
        pnlNamaBox.TabIndex = 3
        ' 
        ' txtNama
        ' 
        txtNama.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        txtNama.BorderStyle = BorderStyle.None
        txtNama.Font = New Font("Segoe UI", 9.5F)
        txtNama.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        txtNama.Location = New Point(12, 9)
        txtNama.Name = "txtNama"
        txtNama.PlaceholderText = "Nama lengkap pengguna tanpa gelar"
        txtNama.Size = New Size(464, 22)
        txtNama.TabIndex = 0
        ' 
        ' lblNama
        ' 
        lblNama.AutoSize = True
        lblNama.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblNama.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblNama.Location = New Point(28, 80)
        lblNama.Name = "lblNama"
        lblNama.Size = New Size(126, 19)
        lblNama.TabIndex = 2
        lblNama.Text = "NAMA LENGKAP *"
        ' 
        ' cmbRole
        ' 
        cmbRole.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRole.FlatStyle = FlatStyle.Flat
        cmbRole.Font = New Font("Segoe UI", 9.5F)
        cmbRole.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        cmbRole.FormattingEnabled = True
        cmbRole.Items.AddRange(New Object() {"Mahasiswa", "Dosen"})
        cmbRole.Location = New Point(28, 36)
        cmbRole.Name = "cmbRole"
        cmbRole.Size = New Size(488, 29)
        cmbRole.TabIndex = 1
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Font = New Font("Segoe UI Semibold", 8F, FontStyle.Bold)
        lblRole.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblRole.Location = New Point(28, 16)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(156, 19)
        lblRole.TabIndex = 0
        lblRole.Text = "JENIS AKUN / PERAN *"
        ' 
        ' pnlFooter
        ' 
        pnlFooter.BackColor = Color.FromArgb(CByte(248), CByte(250), CByte(252))
        pnlFooter.Controls.Add(btnSimpan)
        pnlFooter.Controls.Add(btnBatal)
        pnlFooter.Dock = DockStyle.Bottom
        pnlFooter.Location = New Point(0, 612)
        pnlFooter.Name = "pnlFooter"
        pnlFooter.Padding = New Padding(28, 14, 28, 14)
        pnlFooter.Size = New Size(560, 68)
        pnlFooter.TabIndex = 2
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnSimpan.BackColor = Color.FromArgb(CByte(10), CByte(37), CByte(88))
        btnSimpan.Cursor = Cursors.Hand
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnSimpan.ForeColor = Color.White
        btnSimpan.Location = New Point(392, 15)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(140, 38)
        btnSimpan.TabIndex = 1
        btnSimpan.Text = "Simpan Akun"
        btnSimpan.UseVisualStyleBackColor = False
        ' 
        ' btnBatal
        ' 
        btnBatal.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnBatal.BackColor = Color.White
        btnBatal.Cursor = Cursors.Hand
        btnBatal.FlatAppearance.BorderColor = Color.FromArgb(CByte(226), CByte(232), CByte(240))
        btnBatal.FlatStyle = FlatStyle.Flat
        btnBatal.Font = New Font("Segoe UI Semibold", 9F, FontStyle.Bold)
        btnBatal.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        btnBatal.Location = New Point(292, 15)
        btnBatal.Name = "btnBatal"
        btnBatal.Size = New Size(90, 38)
        btnBatal.TabIndex = 0
        btnBatal.Text = "Batal"
        btnBatal.UseVisualStyleBackColor = False
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.White
        pnlHeader.Controls.Add(btnClose)
        pnlHeader.Controls.Add(lblSubtitle)
        pnlHeader.Controls.Add(lblTitle)
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.Name = "pnlHeader"
        pnlHeader.Padding = New Padding(28, 16, 28, 12)
        pnlHeader.Size = New Size(560, 72)
        pnlHeader.TabIndex = 0
        ' 
        ' btnClose
        ' 
        btnClose.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnClose.BackColor = Color.White
        btnClose.Cursor = Cursors.Hand
        btnClose.FlatAppearance.BorderSize = 0
        btnClose.FlatStyle = FlatStyle.Flat
        btnClose.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        btnClose.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        btnClose.Location = New Point(504, 16)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(36, 36)
        btnClose.TabIndex = 2
        btnClose.Text = "✕"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 8.25F)
        lblSubtitle.ForeColor = Color.FromArgb(CByte(100), CByte(116), CByte(139))
        lblSubtitle.Location = New Point(28, 42)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Size = New Size(336, 19)
        lblSubtitle.TabIndex = 1
        lblSubtitle.Text = "Lengkapi data kredensial akun mahasiswa atau dosen"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(CByte(15), CByte(23), CByte(42))
        lblTitle.Location = New Point(26, 16)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(208, 30)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Tambah Akun Baru"
        ' 
        ' AkunModalForm
        ' 
        AutoScaleDimensions = New SizeF(9F, 21F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.White
        ClientSize = New Size(560, 680)
        Controls.Add(pnlMainCard)
        Font = New Font("Segoe UI", 9.5F)
        FormBorderStyle = FormBorderStyle.None
        Name = "AkunModalForm"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "Manajemen Akun"
        pnlMainCard.ResumeLayout(False)
        pnlBody.ResumeLayout(False)
        pnlBody.PerformLayout()
        pnlMahasiswaFields.ResumeLayout(False)
        pnlMahasiswaFields.PerformLayout()
        pnlAngkatanBox.ResumeLayout(False)
        pnlAngkatanBox.PerformLayout()
        pnlNimBox.ResumeLayout(False)
        pnlNimBox.PerformLayout()
        pnlDosenFields.ResumeLayout(False)
        pnlDosenFields.PerformLayout()
        pnlNidnBox.ResumeLayout(False)
        pnlNidnBox.PerformLayout()
        pnlGelarFields.ResumeLayout(False)
        pnlGelarFields.PerformLayout()
        pnlGelarBBox.ResumeLayout(False)
        pnlGelarBBox.PerformLayout()
        pnlGelarDBox.ResumeLayout(False)
        pnlGelarDBox.PerformLayout()
        pnlPasswordBox.ResumeLayout(False)
        pnlPasswordBox.PerformLayout()
        CType(picTogglePassword, ComponentModel.ISupportInitialize).EndInit()
        pnlEmailBox.ResumeLayout(False)
        pnlEmailBox.PerformLayout()
        pnlNamaBox.ResumeLayout(False)
        pnlNamaBox.PerformLayout()
        pnlFooter.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        pnlHeader.PerformLayout()
        ResumeLayout(False)
    End Sub

End Class

