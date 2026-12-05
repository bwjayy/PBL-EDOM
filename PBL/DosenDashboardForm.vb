Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Globalization
Imports System.Linq
Imports System.Threading.Tasks
Imports System.Windows.Forms

Public Class DosenDashboardForm

    Private ReadOnly colorNavy As Color = Color.FromArgb(10, 37, 88)
    Private ReadOnly colorNavyHover As Color = Color.FromArgb(14, 48, 112)
    Private ReadOnly colorBorder As Color = Color.FromArgb(226, 232, 240)
    Private ReadOnly colorMuted As Color = Color.FromArgb(100, 116, 139)
    Private ReadOnly colorDark As Color = Color.FromArgb(15, 23, 42)

    Private ReadOnly colorRed As Color = Color.FromArgb(185, 28, 28)

    Private cboSemester As ComboBox
    Private cboKelas As ComboBox
    Private pnlChart As Panel
    Private chartSummary As DosenCourseSummary
    Private isInitializing As Boolean = True

    Private Async Sub DosenDashboardForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If UserSession.IsLoggedIn Then
            lblSidebarUserName.Text = UserSession.GetNamaLengkapGelar()
            lblSidebarUserRole.Text = "Dosen • NIDN: " & If(String.IsNullOrWhiteSpace(UserSession.NIDN), "-", UserSession.NIDN)
            lblBadgeProdi.Text = "Homebase: " & If(String.IsNullOrWhiteSpace(UserSession.NamaProdi), "Teknik Informatika", UserSession.NamaProdi) & " (" & UserSession.ProdiCode & ")"
        End If

        SetupSemesterFilter()
        ApplyControlRegions()
        SetupStatisticsView()
        AturLayoutResponsif()
        isInitializing = False
        Await LoadDataMatkulDosenAsync()
    End Sub

    Private Sub SetupSemesterFilter()
        cboSemester = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.75!),
            .ForeColor = colorDark,
            .BackColor = Color.FromArgb(248, 250, 252),
            .Size = New Size(176, 28),
            .Cursor = Cursors.Hand,
            .AccessibleName = "Pilih semester rekap evaluasi"
        }
        cboSemester.Items.AddRange(EdomEvaluationRepository.SemesterOptions)
        If cboSemester.Items.Count > 0 Then cboSemester.SelectedIndex = 0
        AddHandler cboSemester.SelectedIndexChanged, AddressOf cboSemester_SelectedIndexChanged
        pnlTableCard.Controls.Add(cboSemester)
        cboSemester.BringToFront()
    End Sub

    Private Sub SetupStatisticsView()
        pnlTableCard.Controls.Clear()
        pnlTableCard.Controls.Add(lblTableTitle)
        pnlTableCard.Controls.Add(lblTableSub)
        pnlAiBanner.BackColor = Color.White
        lblAiTitle.Text = "Hasil Evaluasi Dosen"
        lblAiDesc.Text = "Diagram menampilkan rerata skor EDOM per kelas dari respons mahasiswa yang masuk."
        lblTableTitle.Text = "Statistik EDOM per Kelas"
        lblTableSub.Text = "Rerata jawaban mahasiswa pada skala 1–5."

        cboKelas = New ComboBox With {
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 9.0!),
            .ForeColor = colorDark,
            .BackColor = Color.White,
            .Size = New Size(260, 30),
            .Cursor = Cursors.Hand,
            .AccessibleName = "Pilih mata kuliah dan kelas"
        }
        AddHandler cboKelas.SelectedIndexChanged, AddressOf cboKelas_SelectedIndexChanged
        pnlTableCard.Controls.Add(cboKelas)

        pnlChart = New Panel With {
            .BackColor = Color.White,
            .Location = New Point(20, 100),
            .Size = New Size(856, 330),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        AddHandler pnlChart.Paint, AddressOf pnlChart_Paint
        pnlTableCard.Controls.Add(pnlChart)
        pnlTableCard.Height = 455
        pnlChart.BringToFront()
        cboKelas.BringToFront()
        cboSemester.BringToFront()
        lblTableTitle.BringToFront()
        lblTableSub.BringToFront()
    End Sub

    Private Sub cboKelas_SelectedIndexChanged(sender As Object, e As EventArgs)
        If isInitializing Then Return
        If pnlChart IsNot Nothing Then pnlChart.Invalidate()
    End Sub

    Private Async Sub cboSemester_SelectedIndexChanged(sender As Object, e As EventArgs)
        If isInitializing Then Return
        Await LoadDataMatkulDosenAsync()
    End Sub

    Private Async Sub btnNavDashboard_Click(sender As Object, e As EventArgs) Handles btnNavDashboard.Click
        Await LoadDataMatkulDosenAsync()
    End Sub

    Private Sub ApplyControlRegions()
        btnNavDashboard.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnNavDashboard.Width, btnNavDashboard.Height), 8))
        btnLogout.Region = New Region(GetRoundedPath(New Rectangle(0, 0, btnLogout.Width, btnLogout.Height), 6))
        lblBadgeProdi.Region = New Region(GetRoundedPath(New Rectangle(0, 0, lblBadgeProdi.Width, lblBadgeProdi.Height), 8))
        lblKpi2Badge.Region = New Region(GetRoundedPath(New Rectangle(0, 0, lblKpi2Badge.Width, lblKpi2Badge.Height), 8))
    End Sub

    Private Async Function LoadDataMatkulDosenAsync() As Task
        lblKpi1Value.Text = "Menghitung..."
        lblKpi1Sub.Text = "Memuat data evaluasi dari database"
        lblKpi1Sub.ForeColor = colorMuted
        lblKpi2Badge.Text = "Memuat"
        lblKpi2Sub.Text = "Rerata per kompetensi"
        lblKpi3Value.Text = "-"
        lblKpi3Sub.Text = "Menghitung responden..."
        lblTableSub.Text = "Memuat hasil agregasi evaluasi mahasiswa per kelas..."

        Try
            Dim semester As String = If(cboSemester IsNot Nothing AndAlso cboSemester.SelectedItem IsNot Nothing, cboSemester.SelectedItem.ToString(), "2026/2027 Ganjil")
            Dim courses = EdomEvaluationRepository.GetDosenEvaluations(UserSession.UserId, semester)
            Dim overall = EdomEvaluationRepository.GetDosenOverallSummary(UserSession.UserId, semester)
            Dim evaluatedCourses = courses.Where(Function(c) c.HasCompleteCategories).ToList()
            Dim validPairs = New List(Of KeyValuePair(Of String, DosenCourseSummary))()
            For Each c In courses
                validPairs.Add(New KeyValuePair(Of String, DosenCourseSummary)(c.KodeMk & " - " & c.NamaMk & " (" & c.Kelas & ")", c))
            Next

            cboKelas.BeginUpdate()
            Try
                cboKelas.Items.Clear()
                For Each pair In validPairs
                    cboKelas.Items.Add(pair)
                Next
                cboKelas.DisplayMember = "Key"
                If cboKelas.Items.Count > 0 Then
                    cboKelas.SelectedIndex = Math.Min(cboKelas.SelectedIndex, cboKelas.Items.Count - 1)
                    If cboKelas.SelectedIndex < 0 Then cboKelas.SelectedIndex = 0
                End If
            Finally
                cboKelas.EndUpdate()
            End Try
            chartSummary = If(cboKelas.SelectedItem Is Nothing, Nothing, CType(cboKelas.SelectedItem, KeyValuePair(Of String, DosenCourseSummary)).Value)
            pnlChart.Invalidate()

            If overall.HasCompleteCategories Then
                Dim overallScore = (overall.AvgPedagogik.Value + overall.AvgProfesional.Value + overall.AvgKepribadian.Value + overall.AvgSosial.Value) / 4.0
                lblKpi1Value.Text = overallScore.ToString("F2", CultureInfo.InvariantCulture) & " / 5"
                lblKpi1Sub.Text = "Rerata seluruh mata kuliah dan kelas"
                lblKpi1Sub.ForeColor = colorMuted
                lblKpi2Badge.Text = "4 kompetensi"
                lblKpi2Badge.BackColor = Color.White
                lblKpi2Badge.ForeColor = colorDark
                lblKpi2Sub.Text = "Pedagogik, profesional, kepribadian, sosial"
            Else
                lblKpi1Value.Text = "- / 5"
                lblKpi1Sub.Text = "Belum ada evaluasi mahasiswa masuk"
                lblKpi1Sub.ForeColor = colorMuted
                lblKpi2Badge.Text = "Belum ada data"
                lblKpi2Badge.BackColor = Color.White
                lblKpi2Badge.ForeColor = colorMuted
                lblKpi2Sub.Text = "Skor dihitung otomatis setelah mahasiswa mengisi"
            End If

            lblKpi3Value.Text = overall.RespondenCount.ToString() & " respons"
            lblKpi3Sub.Text = evaluatedCourses.Count.ToString() & " kelas memiliki data"
            lblTableSub.Text = If(courses.Count = 0,
                "Belum ada mata kuliah yang ditugaskan pada semester " & semester & ".",
                "Hasil agregasi evaluasi mahasiswa per kelas semester " & semester & " (Fuzzy Mamdani)")

            pnlContent.Height = Math.Max(630, pnlTableCard.Bottom + 24)
        Catch ex As Exception
            lblKpi1Value.Text = "Error"
            lblKpi1Sub.Text = "Periksa koneksi MySQL dan Python PATH"
            lblKpi1Sub.ForeColor = colorRed
            lblKpi2Badge.Text = "Gagal memuat"
            lblKpi2Badge.BackColor = Color.White
            lblKpi2Badge.ForeColor = colorRed
            lblKpi2Sub.Text = ex.Message
            lblKpi3Value.Text = "-"
            lblKpi3Sub.Text = "Klik menu Rekap Hasil EDOM untuk mencoba lagi"
            lblTableSub.Text = "Gagal memuat evaluasi: " & ex.Message
        End Try
    End Function

    Private Sub pnlChart_Paint(sender As Object, e As PaintEventArgs)
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.Clear(Color.White)
        If chartSummary Is Nothing OrElse Not chartSummary.HasCompleteCategories Then
            Dim message = If(chartSummary Is Nothing, "Belum ada kelas yang ditugaskan.", "Belum ada hasil EDOM untuk kelas ini.")
            Using f As New Font("Segoe UI", 10.0!), b As New SolidBrush(colorMuted)
                g.DrawString(message, f, b, New PointF(12, 18))
            End Using
            Return
        End If

        Dim values As Double() = {
            (chartSummary.AvgPedagogik.Value + chartSummary.AvgProfesional.Value + chartSummary.AvgKepribadian.Value + chartSummary.AvgSosial.Value) / 4.0,
            chartSummary.AvgPedagogik.Value,
            chartSummary.AvgProfesional.Value,
            chartSummary.AvgKepribadian.Value,
            chartSummary.AvgSosial.Value
        }
        Dim names As String() = {"Total", "Pedagogik", "Profesional", "Kepribadian", "Sosial"}
        Dim left = 115.0F, right = Math.Max(left + 100, CSng(pnlChart.ClientSize.Width - 55)), top = 20.0F
        Dim rowH = 55.0F, barH = 20.0F, maxW = right - left
        Using fLabel As New Font("Segoe UI", 9.0!), fValue As New Font("Segoe UI Semibold", 9.0!, FontStyle.Bold),
              labelBrush As New SolidBrush(colorDark), mutedBrush As New SolidBrush(colorMuted),
              barBrush As New SolidBrush(Color.FromArgb(10, 37, 88)), totalBrush As New SolidBrush(Color.FromArgb(71, 85, 105)),
              gridPen As New Pen(colorBorder, 1.0F)
            For tick = 0 To 5
                Dim x = left + maxW * tick / 5.0F
                g.DrawLine(gridPen, x, top - 5, x, top + rowH * 5 - 8)
                g.DrawString(tick.ToString(), fLabel, mutedBrush, x - 4, top + rowH * 5 - 2)
            Next
            For i = 0 To values.Length - 1
                Dim y = top + i * rowH
                g.DrawString(names(i), fLabel, labelBrush, 0, y + 2)
                Dim rect As New RectangleF(left, y, CSng(maxW * Math.Max(0, Math.Min(5, values(i))) / 5.0), barH)
                g.FillRectangle(If(i = 0, totalBrush, barBrush), rect)
                g.DrawString(values(i).ToString("F2", CultureInfo.InvariantCulture), fValue, labelBrush, Math.Min(right - 35, rect.Right + 6), y + 1)
            Next
        End Using
        Using f As New Font("Segoe UI", 8.0!), b As New SolidBrush(colorMuted)
            g.DrawString("Skala rerata jawaban (1–5)    •    " & chartSummary.RespondenCount.ToString() & " respons", f, b, 0, top + rowH * 5 + 17)
        End Using
    End Sub

    ' Event Paint Borders & Card Styling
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
        Dim initials As String = If(UserSession.IsLoggedIn, UserSession.GetInitials(), "DS")
        Using fontAvatar As New Font("Segoe UI Semibold", 9.0!, FontStyle.Bold), brText As New SolidBrush(Color.White)
            e.Graphics.DrawString(initials, fontAvatar, brText, rect, New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center})
        End Using
    End Sub

    Private Sub ModernCard_Paint(sender As Object, e As PaintEventArgs) Handles pnlTableCard.Paint, cardSkor.Paint, cardKategori.Paint, cardResponden.Paint
        Dim pnl = CType(sender, Panel)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Using path As GraphicsPath = GetRoundedPath(rect, 10), br As New SolidBrush(Color.White), penBdr As New Pen(colorBorder, 1.0!)
            e.Graphics.FillPath(br, path)
            e.Graphics.DrawPath(penBdr, path)
        End Using
    End Sub

    ' Responsive Layout
    Private Sub DosenDashboardForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize, pnlScrollBody.Resize
        AturLayoutResponsif()
    End Sub

    Private Sub AturLayoutResponsif()
        If pnlContent Is Nothing OrElse pnlScrollBody Is Nothing Then Return
        Dim w As Integer = Math.Max(860, pnlScrollBody.ClientSize.Width - 64)
        pnlContent.Left = 32
        pnlContent.Width = w

        pnlAiBanner.Width = w
        lblAiDesc.Width = w - 36
        pnlKpiRow.Width = w

        Dim cardW As Integer = (w - 32) \ 3
        cardSkor.Width = cardW
        cardKategori.Width = cardW
        cardKategori.Left = cardW + 16
        cardResponden.Width = cardW
        cardResponden.Left = (cardW * 2) + 32

        pnlTableCard.Width = w
        If pnlChart IsNot Nothing Then pnlChart.Width = w - 40
        If cboKelas IsNot Nothing Then cboKelas.Location = New Point(pnlTableCard.Width - cboKelas.Width - 20, 22)
        If cboSemester IsNot Nothing Then
            cboSemester.Location = New Point(pnlTableCard.Width - cboSemester.Width - 20, 22)
        End If
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim konfirmasi = MessageBox.Show("Apakah Anda yakin ingin keluar dari sistem?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If konfirmasi = DialogResult.Yes Then
            UserSession.Clear()
            Dim login As New LoginForm()
            login.Show()
            Me.Close()
        End If
    End Sub

    Private Sub DosenDashboardForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If Application.OpenForms.OfType(Of LoginForm)().Count = 0 AndAlso
           Application.OpenForms.OfType(Of Form1)().Count = 0 AndAlso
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

End Class
