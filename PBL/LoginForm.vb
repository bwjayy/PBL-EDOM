Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Linq
Imports System.Windows.Forms

Public Class LoginForm

    Private ReadOnly colorNavy As Color = Color.FromArgb(10, 37, 88)
    Private ReadOnly colorNavyHover As Color = Color.FromArgb(14, 48, 112)
    Private ReadOnly colorMuted As Color = Color.FromArgb(148, 163, 184)
    Private ReadOnly colorBorder As Color = Color.FromArgb(226, 232, 240)

    Private emailFocused As Boolean = False
    Private passwordFocused As Boolean = False

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        AkunRepository.EnsureInitialized()
        LayoutInputControls()
        ApplyCardRegion()
        ApplyInputRegions()
        CenterCard()
    End Sub

    Private Sub LoginForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If Me.WindowState = FormWindowState.Minimized Then Return
        LayoutInputControls()
        ApplyCardRegion()
        CenterCard()
        Me.Invalidate()
        If pnlCard IsNot Nothing Then pnlCard.Invalidate(True)
    End Sub

    Private Sub CenterCard()
        If pnlCard Is Nothing Then Return
        pnlCard.Left = Math.Max(16, (Me.ClientSize.Width - pnlCard.Width) \ 2)
        pnlCard.Top = Math.Max(20, (Me.ClientSize.Height - pnlCard.Height) \ 2)
    End Sub

    Private Sub LayoutInputControls()
        If pnlEmailInput Is Nothing OrElse pnlPasswordInput Is Nothing Then Return
        Dim iconSize As Integer = Math.Max(18, Math.Min(24, CInt(Math.Round(pnlEmailInput.ClientSize.Height * 0.48F))))
        Dim padX As Integer = CInt(Math.Round(pnlEmailInput.ClientSize.Height * 0.24F))

        picMailIcon.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        picMailIcon.Size = New Size(iconSize, iconSize)
        picMailIcon.Left = padX
        picMailIcon.Top = (pnlEmailInput.ClientSize.Height - picMailIcon.Height) \ 2

        txtEmail.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        txtEmail.Left = picMailIcon.Right + 8
        txtEmail.Width = Math.Max(100, pnlEmailInput.ClientSize.Width - txtEmail.Left - 10)
        txtEmail.Top = (pnlEmailInput.ClientSize.Height - txtEmail.Height) \ 2

        picLockIcon.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        picLockIcon.Size = New Size(iconSize, iconSize)
        picLockIcon.Left = padX
        picLockIcon.Top = (pnlPasswordInput.ClientSize.Height - picLockIcon.Height) \ 2

        picTogglePassword.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        picTogglePassword.Size = New Size(iconSize, iconSize)
        picTogglePassword.Left = pnlPasswordInput.ClientSize.Width - picTogglePassword.Width - padX
        picTogglePassword.Top = (pnlPasswordInput.ClientSize.Height - picTogglePassword.Height) \ 2

        txtPassword.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        txtPassword.Left = picLockIcon.Right + 8
        txtPassword.Width = Math.Max(100, picTogglePassword.Left - txtPassword.Left - 8)
        txtPassword.Top = (pnlPasswordInput.ClientSize.Height - txtPassword.Height) \ 2
    End Sub

    Private Sub ApplyCardRegion()
        If pnlCard Is Nothing OrElse btnLogin Is Nothing Then Return
        pnlCard.Region = New Region(GetRoundedPath(New Rectangle(0, 0, pnlCard.Width, pnlCard.Height), 14))
        btnLogin.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnLogin.Width, btnLogin.Height), 8))
    End Sub

    Private Sub ApplyInputRegions()
        Dim inputBg As Color = Color.FromArgb(241, 245, 249)
        pnlEmailInput.BackColor = Color.White
        pnlEmailInput.Region = Nothing
        pnlPasswordInput.BackColor = Color.White
        pnlPasswordInput.Region = Nothing
        picMailIcon.BackColor = inputBg
        picLockIcon.BackColor = inputBg
        picTogglePassword.BackColor = inputBg
        txtEmail.BackColor = inputBg
        txtPassword.BackColor = inputBg
    End Sub

    ' Soft ambient shadow under floating card
    Private Sub LoginForm_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        If pnlCard Is Nothing Then Return
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim shadowRect As New Rectangle(pnlCard.Left - 4, pnlCard.Top - 2, pnlCard.Width + 8, pnlCard.Height + 10)
        Using shadowPath As GraphicsPath = GetRoundedPath(shadowRect, 18),
              shadowBrush As New SolidBrush(Color.FromArgb(16, 0, 0, 0))
            e.Graphics.FillPath(shadowBrush, shadowPath)
        End Using
    End Sub

    Private Sub pnlCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlCard.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnlCard.Width - 1, pnlCard.Height - 1)
        Using path As GraphicsPath = GetRoundedPath(rect, 14), penBdr As New Pen(colorBorder, 1.0!)
            e.Graphics.DrawPath(penBdr, path)
        End Using
    End Sub

    Private Sub pnlEmailInput_Paint(sender As Object, e As PaintEventArgs) Handles pnlEmailInput.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnlEmailInput.Width - 1, pnlEmailInput.Height - 1)
        Dim bdrColor As Color = If(emailFocused, colorNavy, colorBorder)
        Using path As GraphicsPath = GetRoundedPath(rect, 8),
              brBg As New SolidBrush(Color.FromArgb(241, 245, 249)),
              penBdr As New Pen(bdrColor, If(emailFocused, 1.5!, 1.0!))
            e.Graphics.FillPath(brBg, path)
            e.Graphics.DrawPath(penBdr, path)
        End Using
    End Sub

    Private Sub pnlPasswordInput_Paint(sender As Object, e As PaintEventArgs) Handles pnlPasswordInput.Paint
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnlPasswordInput.Width - 1, pnlPasswordInput.Height - 1)
        Dim bdrColor As Color = If(passwordFocused, colorNavy, colorBorder)
        Using path As GraphicsPath = GetRoundedPath(rect, 8),
              brBg As New SolidBrush(Color.FromArgb(241, 245, 249)),
              penBdr As New Pen(bdrColor, If(passwordFocused, 1.5!, 1.0!))
            e.Graphics.FillPath(brBg, path)
            e.Graphics.DrawPath(penBdr, path)
        End Using
    End Sub

    Private Sub SetupIconCanvas(g As Graphics, targetSize As Size)
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim side As Single = Math.Max(12.0F, CSng(Math.Min(targetSize.Width, targetSize.Height)))
        Dim ox As Single = (targetSize.Width - side) / 2.0F
        Dim oy As Single = (targetSize.Height - side) / 2.0F
        g.TranslateTransform(ox, oy)
        g.ScaleTransform(side / 20.0F, side / 20.0F)
    End Sub

    ' Outline envelope vector
    Private Sub picMailIcon_Paint(sender As Object, e As PaintEventArgs) Handles picMailIcon.Paint
        SetupIconCanvas(e.Graphics, picMailIcon.ClientSize)
        Dim c As Color = If(emailFocused, colorNavy, colorMuted)
        Using pen As New Pen(c, 1.5!)
            pen.LineJoin = LineJoin.Round
            pen.StartCap = LineCap.Round
            pen.EndCap = LineCap.Round
            Dim r As New RectangleF(2.0F, 4.0F, 16.0F, 12.0F)
            Using path As GraphicsPath = GetRoundedPathF(r, 2.0F)
                e.Graphics.DrawPath(pen, path)
            End Using
            Dim flapPts() As PointF = {New PointF(2.5F, 5.0F), New PointF(10.0F, 10.5F), New PointF(17.5F, 5.0F)}
            e.Graphics.DrawLines(pen, flapPts)
        End Using
    End Sub

    ' Outline padlock vector
    Private Sub picLockIcon_Paint(sender As Object, e As PaintEventArgs) Handles picLockIcon.Paint
        SetupIconCanvas(e.Graphics, picLockIcon.ClientSize)
        Dim c As Color = If(passwordFocused, colorNavy, colorMuted)
        Using pen As New Pen(c, 1.5!)
            pen.LineJoin = LineJoin.Round
            pen.StartCap = LineCap.Round
            pen.EndCap = LineCap.Round
            e.Graphics.DrawArc(pen, 6.0F, 2.5F, 8.0F, 7.0F, 180.0F, 180.0F)
            e.Graphics.DrawLine(pen, 6.0F, 6.0F, 6.0F, 8.5F)
            e.Graphics.DrawLine(pen, 14.0F, 6.0F, 14.0F, 8.5F)
            Dim r As New RectangleF(3.5F, 8.5F, 13.0F, 9.0F)
            Using path As GraphicsPath = GetRoundedPathF(r, 2.0F)
                e.Graphics.DrawPath(pen, path)
            End Using
            Using br As New SolidBrush(c)
                e.Graphics.FillEllipse(br, 8.75F, 11.75F, 2.5F, 2.5F)
            End Using
        End Using
    End Sub

    ' Toggle eye vector with slash when password is masked
    Private Sub picTogglePassword_Paint(sender As Object, e As PaintEventArgs) Handles picTogglePassword.Paint
        SetupIconCanvas(e.Graphics, picTogglePassword.ClientSize)
        Using pen As New Pen(colorMuted, 1.5!)
            pen.LineJoin = LineJoin.Round
            pen.StartCap = LineCap.Round
            pen.EndCap = LineCap.Round
            Dim ptsTop() As PointF = {New PointF(2.0F, 10.0F), New PointF(10.0F, 4.5F), New PointF(18.0F, 10.0F)}
            Dim ptsBtm() As PointF = {New PointF(2.0F, 10.0F), New PointF(10.0F, 15.5F), New PointF(18.0F, 10.0F)}
            e.Graphics.DrawCurve(pen, ptsTop)
            e.Graphics.DrawCurve(pen, ptsBtm)
            Using br As New SolidBrush(colorMuted)
                e.Graphics.FillEllipse(br, 8.0F, 8.0F, 4.0F, 4.0F)
            End Using
            If txtPassword.UseSystemPasswordChar Then
                e.Graphics.DrawLine(pen, 3.5F, 3.5F, 16.5F, 16.5F)
            End If
        End Using
    End Sub

    Private Sub picTogglePassword_Click(sender As Object, e As EventArgs) Handles picTogglePassword.Click
        txtPassword.UseSystemPasswordChar = Not txtPassword.UseSystemPasswordChar
        picTogglePassword.Invalidate()
    End Sub

    Private Sub txtEmail_Enter(sender As Object, e As EventArgs) Handles txtEmail.Enter
        emailFocused = True
        pnlEmailInput.Invalidate()
        picMailIcon.Invalidate()
    End Sub

    Private Sub txtEmail_Leave(sender As Object, e As EventArgs) Handles txtEmail.Leave
        emailFocused = False
        pnlEmailInput.Invalidate()
        picMailIcon.Invalidate()
    End Sub

    Private Sub txtPassword_Enter(sender As Object, e As EventArgs) Handles txtPassword.Enter
        passwordFocused = True
        pnlPasswordInput.Invalidate()
        picLockIcon.Invalidate()
    End Sub

    Private Sub txtPassword_Leave(sender As Object, e As EventArgs) Handles txtPassword.Leave
        passwordFocused = False
        pnlPasswordInput.Invalidate()
        picLockIcon.Invalidate()
    End Sub

    Private Sub FocusEmail(sender As Object, e As EventArgs) Handles pnlEmailInput.Click, picMailIcon.Click
        txtEmail.Focus()
    End Sub

    Private Sub FocusPassword(sender As Object, e As EventArgs) Handles pnlPasswordInput.Click, picLockIcon.Click
        txtPassword.Focus()
    End Sub

    Private Sub btnLogin_MouseEnter(sender As Object, e As EventArgs) Handles btnLogin.MouseEnter
        btnLogin.BackColor = colorNavyHover
    End Sub

    Private Sub btnLogin_MouseLeave(sender As Object, e As EventArgs) Handles btnLogin.MouseLeave
        btnLogin.BackColor = colorNavy
    End Sub

    Private Sub Inputs_KeyDown(sender As Object, e As KeyEventArgs) Handles txtEmail.KeyDown, txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnLogin.PerformClick()
        End If
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim inputEmail As String = txtEmail.Text.Trim()
        Dim inputPassword As String = txtPassword.Text

        If String.IsNullOrWhiteSpace(inputEmail) Then
            MessageBox.Show("Silakan masukkan email kampus atau username Anda.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(inputPassword) Then
            MessageBox.Show("Silakan masukkan kata sandi Anda.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return
        End If

        btnLogin.Enabled = False
        btnLogin.Text = "Memproses..."
        Me.Cursor = Cursors.WaitCursor

        Try
            Dim params As New Dictionary(Of String, Object) From {
                {"email", inputEmail}
            }
            Dim sql As String =
                "SELECT u.*, " &
                "       sp.code AS prodi_code, sp.name AS prodi_name " &
                "FROM users u " &
                "LEFT JOIN study_programs sp ON u.study_program_id = sp.id " &
                "WHERE u.email = @email OR u.name = @email"

            Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql, params)

            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                MessageBox.Show("Akun tidak ditemukan. Periksa kembali email atau username yang Anda masukkan.", "Gagal Masuk", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtEmail.Focus()
                Return
            End If

            Dim userRow As DataRow = dt.Rows(0)
            Dim storedHash As String = If(IsDBNull(userRow("password_hash")), "", userRow("password_hash").ToString())

            If Not ModKoneksi.VerifyPassword(inputPassword, storedHash) Then
                MessageBox.Show("Kata sandi yang Anda masukkan salah.", "Gagal Masuk", MessageBoxButtons.OK, MessageBoxIcon.Error)
                txtPassword.SelectAll()
                txtPassword.Focus()
                Return
            End If

            ' Cek apakah akun dinonaktifkan (Soft Delete)
            If dt.Columns.Contains("is_deleted") AndAlso Not IsDBNull(userRow("is_deleted")) AndAlso Convert.ToInt32(userRow("is_deleted")) = 1 Then
                MessageBox.Show("Akun Anda telah dinonaktifkan oleh administrator. Silakan hubungi bagian administrasi.", "Akun Nonaktif", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Clear()
                Return
            End If

            UserSession.Clear()
            UserSession.UserId = Convert.ToInt64(userRow("id"))
            UserSession.Nama = userRow("name").ToString()
            UserSession.Email = userRow("email").ToString()
            UserSession.Role = userRow("role").ToString().Trim().ToLower()
            UserSession.StudyProgramId = If(IsDBNull(userRow("study_program_id")), 0, Convert.ToInt32(userRow("study_program_id")))
            If UserSession.Role = "admin" OrElse UserSession.Role = "superadmin" Then
                UserSession.NamaProdi = "Seluruh Jurusan"
                UserSession.ProdiCode = "ALL"
            Else
                UserSession.NamaProdi = If(IsDBNull(userRow("prodi_name")), "Teknik Informatika", userRow("prodi_name").ToString())
                UserSession.ProdiCode = If(IsDBNull(userRow("prodi_code")), "TI", userRow("prodi_code").ToString())
            End If

            If UserSession.Role = "dosen" Then
                Try
                    Dim pDosen As New Dictionary(Of String, Object) From {{"userId", UserSession.UserId}}
                    Dim dtDosen As DataTable = ModKoneksi.ExecuteQuery("SELECT nidn, gelar_depan, gelar_belakang FROM dosen_profiles WHERE user_id = @userId", pDosen)
                    If dtDosen IsNot Nothing AndAlso dtDosen.Rows.Count > 0 Then
                        Dim rD = dtDosen.Rows(0)
                        UserSession.NIDN = If(IsDBNull(rD("nidn")), "", rD("nidn").ToString())
                        UserSession.GelarDepan = If(IsDBNull(rD("gelar_depan")), "", rD("gelar_depan").ToString())
                        UserSession.GelarBelakang = If(IsDBNull(rD("gelar_belakang")), "", rD("gelar_belakang").ToString())
                    End If
                Catch
                End Try
            ElseIf UserSession.Role = "mahasiswa" Then
                Try
                    Dim pMhs As New Dictionary(Of String, Object) From {{"userId", UserSession.UserId}}
                    Dim dtMhs As DataTable = ModKoneksi.ExecuteQuery("SELECT nim, angkatan, kelas FROM mahasiswa_profiles WHERE user_id = @userId", pMhs)
                    If dtMhs IsNot Nothing AndAlso dtMhs.Rows.Count > 0 Then
                        Dim rM = dtMhs.Rows(0)
                        UserSession.NIM = If(IsDBNull(rM("nim")), "", rM("nim").ToString())
                        UserSession.Angkatan = If(IsDBNull(rM("angkatan")), 0, Convert.ToInt32(rM("angkatan")))
                        If dtMhs.Columns.Contains("kelas") AndAlso Not IsDBNull(rM("kelas")) Then
                            UserSession.Kelas = rM("kelas").ToString().Trim()
                        End If
                    End If
                Catch
                End Try
            End If

            Select Case UserSession.Role
                Case "mahasiswa"
                    Dim dashboardMahasiswa As New Form1()
                    dashboardMahasiswa.Show()

                Case "dosen"
                    Dim dashboardDosen As New DosenDashboardForm()
                    dashboardDosen.Show()

                Case "admin", "superadmin"
                    Dim dashboardAdmin As New AdminDashboardForm()
                    dashboardAdmin.Show()

                Case Else
                    MessageBox.Show("Peran pengguna '" & UserSession.Role & "' tidak dikenali oleh sistem.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Return
            End Select

            txtPassword.Clear()
            Me.Hide()

        Catch ex As Exception
            ' Fallback ke repository in-memory jika database server sedang offline
            Dim fallbackUser = AkunRepository.AuthenticateOffline(inputEmail, inputPassword)
            If fallbackUser IsNot Nothing Then
                If fallbackUser.IsDeleted Then
                    MessageBox.Show("Akun Anda telah dinonaktifkan oleh administrator. Silakan hubungi bagian administrasi.", "Akun Nonaktif", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtPassword.Clear()
                    Return
                End If

                UserSession.Clear()
                UserSession.UserId = fallbackUser.Id
                UserSession.Nama = fallbackUser.Nama
                UserSession.Email = fallbackUser.Email
                UserSession.Role = fallbackUser.Role.ToLower()
                UserSession.StudyProgramId = fallbackUser.ProdiId
                UserSession.NamaProdi = fallbackUser.Prodi
                UserSession.ProdiCode = If(fallbackUser.ProdiId = 1, "TI", If(fallbackUser.ProdiId = 2, "TMJ", If(fallbackUser.ProdiId = 3, "TMD", "RKS")))
                UserSession.NIDN = fallbackUser.Nidn
                UserSession.GelarDepan = fallbackUser.GelarDepan
                UserSession.GelarBelakang = fallbackUser.GelarBelakang
                UserSession.NIM = fallbackUser.Nim
                UserSession.Angkatan = fallbackUser.Angkatan
                UserSession.Kelas = fallbackUser.Kelas

                If UserSession.Role = "admin" OrElse UserSession.Role = "superadmin" Then
                    UserSession.NamaProdi = "Seluruh Jurusan"
                    UserSession.ProdiCode = "ALL"
                    Dim dashboardAdmin As New AdminDashboardForm()
                    dashboardAdmin.Show()
                ElseIf UserSession.Role = "dosen" Then
                    Dim dashboardDosen As New DosenDashboardForm()
                    dashboardDosen.Show()
                Else
                    Dim dashboardMahasiswa As New Form1()
                    dashboardMahasiswa.Show()
                End If

                txtPassword.Clear()
                Me.Hide()
                Return
            End If

            Dim pesan As String = "Terjadi kendala saat menghubungkan ke database server:" & vbCrLf & vbCrLf &
                                  ex.Message & vbCrLf & vbCrLf &
                                  "Tips Penanganan:" & vbCrLf &
                                  "1. Pastikan database server (LocalDB atau MySQL XAMPP) sudah berjalan." & vbCrLf &
                                  "2. Pastikan database 'edom_pbl' dan tabel-tabelnya sudah dibuat." & vbCrLf &
                                  "3. Cek pengaturan host, port, user, dan password pada file 'ModKoneksi.vb'."
            MessageBox.Show(pesan, "Gagal Koneksi Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnLogin.Enabled = True
            btnLogin.Text = "Masuk"
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub LoginForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Application.OpenForms.OfType(Of Form1)().Count = 0 AndAlso
           Application.OpenForms.OfType(Of DosenDashboardForm)().Count = 0 AndAlso
           Application.OpenForms.OfType(Of AdminDashboardForm)().Count = 0 Then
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

    Private Function GetRoundedPathF(rect As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Single = radius * 2.0F
        If d > rect.Width Then d = rect.Width
        If d > rect.Height Then d = rect.Height
        path.AddArc(rect.X, rect.Y, d, d, 180.0F, 90.0F)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270.0F, 90.0F)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0.0F, 90.0F)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90.0F, 90.0F)
        path.CloseFigure()
        Return path
    End Function

End Class
