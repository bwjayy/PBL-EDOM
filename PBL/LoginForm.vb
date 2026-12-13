Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Linq
Imports System.Windows.Forms

Public Class LoginForm

    Private ReadOnly colorNavy As Color = Color.FromArgb(10, 37, 88)
    Private ReadOnly colorNavyHover As Color = Color.FromArgb(14, 48, 112)
    Private ReadOnly colorInk As Color = Color.FromArgb(15, 23, 42)
    Private ReadOnly colorMuted As Color = Color.FromArgb(71, 85, 105)
    Private ReadOnly colorBorder As Color = Color.FromArgb(226, 232, 240)
    Private ReadOnly colorDemoBorder As Color = Color.FromArgb(128, 144, 166)
    Private ReadOnly colorDemoHoverBg As Color = Color.FromArgb(241, 245, 249)
    Private ReadOnly colorDemoPressedBg As Color = Color.FromArgb(226, 232, 240)

    ' shortcut: seeded demo accounts from database_edom.sql, gate behind a dev flag before production
    Private Const DemoMahasiswaEmail As String = "rahmat.ti@pnj.ac.id"
    Private Const DemoMahasiswaPassword As String = "mhs123"
    Private Const DemoDosenEmail As String = "bambang.warsuta@pnj.ac.id"
    Private Const DemoDosenPassword As String = "dosen123"
    Private Const DemoAdminEmail As String = "admin@pnj.ac.id"
    Private Const DemoAdminPassword As String = "admin123"

    Private emailFocused As Boolean = False
    Private passwordFocused As Boolean = False
    Private hoveredDemoButton As Button = Nothing
    Private pressedDemoButton As Button = Nothing

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        AkunRepository.EnsureInitialized()
        demoToolTip.SetToolTip(btnDemoMahasiswa, "Masuk demo sebagai Mahasiswa (" & DemoMahasiswaEmail & ")")
        demoToolTip.SetToolTip(btnDemoDosen, "Masuk demo sebagai Dosen (" & DemoDosenEmail & ")")
        demoToolTip.SetToolTip(btnDemoAdmin, "Masuk demo sebagai Admin (" & DemoAdminEmail & ")")
        LayoutInputControls()
        LayoutDemoBar()
        ApplyCardRegion()
        ApplyInputRegions()
        UpdateMinimumFormSize()
        CenterCard()
    End Sub

    Private Sub UpdateMinimumFormSize()
        If pnlCard Is Nothing OrElse pnlDemoBar Is Nothing Then Return
        Dim frameW As Integer = Me.Width - Me.ClientSize.Width
        Dim frameH As Integer = Me.Height - Me.ClientSize.Height
        Dim minClientW As Integer = Math.Max(pnlCard.Width, pnlDemoBar.Width) + 48
        Dim minClientH As Integer = pnlCard.Height + 18 + pnlDemoBar.Height + 40
        Me.MinimumSize = New Size(minClientW + frameW, minClientH + frameH)
    End Sub

    Private Sub LoginForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        If Me.WindowState = FormWindowState.Minimized Then Return
        LayoutInputControls()
        LayoutDemoBar()
        ApplyCardRegion()
        CenterCard()
        Me.Invalidate()
        If pnlCard IsNot Nothing Then pnlCard.Invalidate(True)
        If pnlDemoBar IsNot Nothing Then pnlDemoBar.Invalidate(True)
    End Sub

    Private Sub CenterCard()
        If pnlCard Is Nothing Then Return
        Dim demoGap As Integer = 18
        Dim totalHeight As Integer = pnlCard.Height + If(pnlDemoBar IsNot Nothing, demoGap + pnlDemoBar.Height, 0)
        pnlCard.Left = Math.Max(16, (Me.ClientSize.Width - pnlCard.Width) \ 2)
        pnlCard.Top = Math.Max(20, (Me.ClientSize.Height - totalHeight) \ 2)
        If pnlDemoBar IsNot Nothing Then
            pnlDemoBar.Left = Math.Max(16, (Me.ClientSize.Width - pnlDemoBar.Width) \ 2)
            pnlDemoBar.Top = pnlCard.Bottom + demoGap
        End If
    End Sub

    Private Sub LayoutDemoBar()
        If pnlDemoBar Is Nothing OrElse lblDemo Is Nothing Then Return
        Dim buttons() As Button = {btnDemoMahasiswa, btnDemoDosen, btnDemoAdmin}
        Dim btnHeight As Integer = Math.Max(34, lblDemo.Height + 16)
        Dim iconSize As Integer = Math.Max(14, CInt(Math.Round(btnHeight * 0.42F)))
        Dim padX As Integer = 13
        Dim iconGap As Integer = 6
        Dim x As Integer = lblDemo.Width + 10

        lblDemo.Location = New Point(0, (btnHeight - lblDemo.Height) \ 2)
        For Each btn In buttons
            Dim textW As Integer = TextRenderer.MeasureText(btn.Text, btn.Font, Size.Empty, TextFormatFlags.NoPadding).Width
            Dim btnWidth As Integer = (padX * 2) + iconSize + iconGap + textW
            btn.SetBounds(x, 0, btnWidth, btnHeight)
            x += btnWidth + 8
        Next
        pnlDemoBar.Size = New Size(Math.Max(0, x - 8), btnHeight)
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

    Private Sub btnDemoMahasiswa_Click(sender As Object, e As EventArgs) Handles btnDemoMahasiswa.Click
        StartDemoLogin(DemoMahasiswaEmail, DemoMahasiswaPassword)
    End Sub

    Private Sub btnDemoDosen_Click(sender As Object, e As EventArgs) Handles btnDemoDosen.Click
        StartDemoLogin(DemoDosenEmail, DemoDosenPassword)
    End Sub

    Private Sub btnDemoAdmin_Click(sender As Object, e As EventArgs) Handles btnDemoAdmin.Click
        StartDemoLogin(DemoAdminEmail, DemoAdminPassword)
    End Sub

    Private Sub StartDemoLogin(email As String, password As String)
        If Not btnLogin.Enabled Then Return
        txtEmail.Text = email
        txtPassword.Text = password
        btnLogin.PerformClick()
    End Sub

    Private Sub SetLoginControlsEnabled(enabled As Boolean)
        btnLogin.Enabled = enabled
        btnDemoMahasiswa.Enabled = enabled
        btnDemoDosen.Enabled = enabled
        btnDemoAdmin.Enabled = enabled
    End Sub

    Private Sub DemoButton_MouseEnter(sender As Object, e As EventArgs) Handles btnDemoMahasiswa.MouseEnter, btnDemoDosen.MouseEnter, btnDemoAdmin.MouseEnter
        hoveredDemoButton = DirectCast(sender, Button)
        hoveredDemoButton.Invalidate()
    End Sub

    Private Sub DemoButton_MouseLeave(sender As Object, e As EventArgs) Handles btnDemoMahasiswa.MouseLeave, btnDemoDosen.MouseLeave, btnDemoAdmin.MouseLeave
        Dim btn = DirectCast(sender, Button)
        If hoveredDemoButton Is btn Then hoveredDemoButton = Nothing
        If pressedDemoButton Is btn Then pressedDemoButton = Nothing
        btn.Invalidate()
    End Sub

    Private Sub DemoButton_MouseDown(sender As Object, e As MouseEventArgs) Handles btnDemoMahasiswa.MouseDown, btnDemoDosen.MouseDown, btnDemoAdmin.MouseDown
        If e.Button <> MouseButtons.Left Then Return
        pressedDemoButton = DirectCast(sender, Button)
        pressedDemoButton.Invalidate()
    End Sub

    Private Sub DemoButton_MouseUp(sender As Object, e As MouseEventArgs) Handles btnDemoMahasiswa.MouseUp, btnDemoDosen.MouseUp, btnDemoAdmin.MouseUp
        Dim btn = DirectCast(sender, Button)
        If pressedDemoButton Is btn Then pressedDemoButton = Nothing
        btn.Invalidate()
    End Sub

    Private Sub DemoButton_StateChanged(sender As Object, e As EventArgs) Handles btnDemoMahasiswa.GotFocus, btnDemoDosen.GotFocus, btnDemoAdmin.GotFocus,
                                                                                 btnDemoMahasiswa.LostFocus, btnDemoDosen.LostFocus, btnDemoAdmin.LostFocus,
                                                                                 btnDemoMahasiswa.EnabledChanged, btnDemoDosen.EnabledChanged, btnDemoAdmin.EnabledChanged
        DirectCast(sender, Button).Invalidate()
    End Sub

    Private Sub DemoButton_Paint(sender As Object, e As PaintEventArgs) Handles btnDemoMahasiswa.Paint, btnDemoDosen.Paint, btnDemoAdmin.Paint
        Dim btn = DirectCast(sender, Button)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(pnlDemoBar.BackColor)

        Dim isHover As Boolean = (hoveredDemoButton Is btn)
        Dim isPressed As Boolean = (pressedDemoButton Is btn)
        Dim bgColor As Color
        Dim borderColor As Color
        Dim borderWidth As Single
        Dim iconColor As Color
        Dim textColor As Color

        If Not btn.Enabled Then
            bgColor = colorDemoPressedBg
            borderColor = colorDemoBorder
            borderWidth = 1.0F
            iconColor = colorMuted
            textColor = colorMuted
        ElseIf isPressed Then
            bgColor = colorDemoPressedBg
            borderColor = colorNavy
            borderWidth = 1.5F
            iconColor = colorNavy
            textColor = colorNavy
        ElseIf btn.Focused Then
            bgColor = If(isHover, colorDemoHoverBg, Color.White)
            borderColor = colorNavy
            borderWidth = 2.0F
            iconColor = colorNavy
            textColor = colorInk
        ElseIf isHover Then
            bgColor = colorDemoHoverBg
            borderColor = colorNavy
            borderWidth = 1.25F
            iconColor = colorNavy
            textColor = colorInk
        Else
            bgColor = Color.White
            borderColor = colorDemoBorder
            borderWidth = 1.0F
            iconColor = colorInk
            textColor = colorInk
        End If

        Dim pillRect As New RectangleF(1.0F, 1.0F, btn.Width - 2.5F, btn.Height - 2.5F)
        Using path As GraphicsPath = GetRoundedPathF(pillRect, pillRect.Height / 2.0F),
              brBg As New SolidBrush(bgColor),
              penBdr As New Pen(borderColor, borderWidth)
            g.FillPath(brBg, path)
            g.DrawPath(penBdr, path)
        End Using

        Dim iconSize As Integer = Math.Max(14, CInt(Math.Round(btn.Height * 0.42F)))
        Dim iconGap As Integer = 6
        Dim textSize As Size = TextRenderer.MeasureText(btn.Text, btn.Font, Size.Empty, TextFormatFlags.NoPadding)
        Dim startX As Integer = (btn.Width - (iconSize + iconGap + textSize.Width)) \ 2
        Dim iconRect As New RectangleF(startX, (btn.Height - iconSize) / 2.0F, iconSize, iconSize)

        DrawDemoRoleIcon(g, btn, iconRect, iconColor, bgColor)

        Dim textRect As New Rectangle(startX + iconSize + iconGap, 0, textSize.Width + 4, btn.Height)
        TextRenderer.DrawText(g, btn.Text, btn.Font, textRect, textColor, TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.NoPadding)
    End Sub

    Private Sub DrawDemoRoleIcon(g As Graphics, btn As Button, bounds As RectangleF, fg As Color, cutout As Color)
        Dim state = g.Save()
        g.TranslateTransform(bounds.X, bounds.Y)
        g.ScaleTransform(bounds.Width / 16.0F, bounds.Height / 16.0F)

        Using brFg As New SolidBrush(fg),
              penFg As New Pen(fg, 1.3F) With {.StartCap = LineCap.Round, .EndCap = LineCap.Round, .LineJoin = LineJoin.Round},
              penCut As New Pen(cutout, 1.35F) With {.StartCap = LineCap.Round, .EndCap = LineCap.Round, .LineJoin = LineJoin.Round}
            If btn Is btnDemoMahasiswa Then
                Dim capTop() As PointF = {New PointF(8.0F, 2.2F), New PointF(15.0F, 5.8F), New PointF(8.0F, 9.4F), New PointF(1.0F, 5.8F)}
                g.FillPolygon(brFg, capTop)
                Dim capBase() As PointF = {New PointF(4.0F, 8.2F), New PointF(8.0F, 10.3F), New PointF(12.0F, 8.2F), New PointF(12.0F, 11.4F), New PointF(8.0F, 13.2F), New PointF(4.0F, 11.4F)}
                g.FillPolygon(brFg, capBase)
                g.DrawLine(penFg, 13.8F, 6.6F, 13.8F, 11.4F)
            ElseIf btn Is btnDemoDosen Then
                Using docPath As GraphicsPath = GetRoundedPathF(New RectangleF(3.0F, 1.5F, 10.0F, 13.0F), 1.6F)
                    g.FillPath(brFg, docPath)
                End Using
                g.DrawLine(penCut, 5.4F, 5.3F, 10.6F, 5.3F)
                g.DrawLine(penCut, 5.4F, 8.0F, 10.6F, 8.0F)
                g.DrawLine(penCut, 5.4F, 10.7F, 8.8F, 10.7F)
            Else
                Dim shield() As PointF = {New PointF(8.0F, 1.5F), New PointF(13.6F, 3.6F), New PointF(13.6F, 7.6F), New PointF(11.6F, 11.7F), New PointF(8.0F, 14.4F), New PointF(4.4F, 11.7F), New PointF(2.4F, 7.6F), New PointF(2.4F, 3.6F)}
                g.FillPolygon(brFg, shield)
                Dim check() As PointF = {New PointF(5.5F, 8.0F), New PointF(7.3F, 9.8F), New PointF(10.8F, 5.9F)}
                g.DrawLines(penCut, check)
            End If
        End Using

        g.Restore(state)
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
            MessageBox.Show("Silakan masukkan email kampus, NIDN, atau NIM Anda.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEmail.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(inputPassword) Then
            MessageBox.Show("Silakan masukkan kata sandi Anda.", "Validasi Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return
        End If

        SetLoginControlsEnabled(False)
        btnLogin.Text = "Memproses..."
        Me.Cursor = Cursors.WaitCursor

        Try
            Dim params As New Dictionary(Of String, Object) From {
                {"email", inputEmail}
            }
            Dim sql As String =
                "SELECT u.*, sp.code AS prodi_code, sp.name AS prodi_name " &
                "FROM users u " &
                "LEFT JOIN study_programs sp ON u.study_program_id = sp.id " &
                "LEFT JOIN dosen_profiles dp ON dp.user_id = u.id " &
                "LEFT JOIN mahasiswa_profiles mp ON mp.user_id = u.id " &
                "WHERE u.email = @email " &
                "   OR u.name = @email " &
                "   OR (dp.nidn IS NOT NULL AND dp.nidn <> '' AND dp.nidn <> '-' AND dp.nidn = @email) " &
                "   OR (mp.nim IS NOT NULL AND mp.nim <> '' AND mp.nim = @email) " &
                "LIMIT 1"

            Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql, params)

            If dt Is Nothing OrElse dt.Rows.Count = 0 Then
                MessageBox.Show("Akun tidak ditemukan. Periksa kembali email, NIDN, atau NIM yang Anda masukkan.", "Gagal Masuk", MessageBoxButtons.OK, MessageBoxIcon.Error)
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
                Catch exDosen As Exception
                    Diagnostics.Debug.WriteLine("Load dosen profile: " & exDosen.Message)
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
                Catch exMhs As Exception
                    Diagnostics.Debug.WriteLine("Load mahasiswa profile: " & exMhs.Message)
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
            Dim pesan As String = "Terjadi kendala saat menghubungkan ke database server:" & vbCrLf & vbCrLf &
                                  ex.Message & vbCrLf & vbCrLf &
                                  "Tips Penanganan:" & vbCrLf &
                                  "1. Pastikan database server (MySQL XAMPP lokal atau server remote di file '.env') aktif dan dapat dijangkau." & vbCrLf &
                                  "2. Pastikan database 'edom_pbl' dan tabel-tabelnya sudah dibuat." & vbCrLf &
                                  "3. Cek pengaturan host, port, user, password, dan SSL pada file '.env' atau 'ModKoneksi.vb'."
            MessageBox.Show(pesan, "Gagal Koneksi Database", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            SetLoginControlsEnabled(True)
            btnLogin.Text = "Masuk"
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub LoginForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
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
