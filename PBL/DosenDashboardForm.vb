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

    Private ReadOnly colorGreen As Color = Color.FromArgb(4, 120, 87)
    Private ReadOnly colorGreenBg As Color = Color.FromArgb(236, 253, 245)
    Private ReadOnly colorAmber As Color = Color.FromArgb(146, 64, 14)
    Private ReadOnly colorAmberBg As Color = Color.FromArgb(254, 243, 199)
    Private ReadOnly colorRed As Color = Color.FromArgb(185, 28, 28)
    Private ReadOnly colorRedBg As Color = Color.FromArgb(254, 226, 226)
    Private ReadOnly colorSlate As Color = Color.FromArgb(71, 85, 105)
    Private ReadOnly colorSlateBg As Color = Color.FromArgb(241, 245, 249)
    Private ReadOnly colorBlue As Color = Color.FromArgb(37, 99, 235)
    Private ReadOnly colorBlueBg As Color = Color.FromArgb(239, 246, 255)

    Private cboSemester As ComboBox
    Private cboKelas As ComboBox
    Private pnlChartCard As Panel
    Private lblChartTitle As Label
    Private lblChartSub As Label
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
        SetupDataGridView()
        SetupStatisticsCard()
        AturLayoutResponsif()
        isInitializing = False
        Await LoadDataMatkulDosenAsync()
    End Sub

    Private Sub SetupSemesterFilter()
        cboSemester = New ComboBox With {
            .Name = "cboSemester",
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

    Private Sub SetupStatisticsCard()
        pnlChartCard = New Panel With {
            .Name = "pnlChartCard",
            .BackColor = Color.White,
            .Location = New Point(0, pnlTableCard.Bottom + 20),
            .Size = New Size(pnlContent.Width, 398)
        }
        AddHandler pnlChartCard.Paint, AddressOf ModernCard_Paint

        lblChartTitle = New Label With {
            .Name = "lblChartTitle",
            .AutoSize = True,
            .Location = New Point(20, 20),
            .Font = New Font("Segoe UI", 11.25!, FontStyle.Bold),
            .ForeColor = colorDark,
            .Text = "Statistik EDOM per Kelas"
        }
        lblChartSub = New Label With {
            .Name = "lblChartSub",
            .AutoSize = True,
            .Location = New Point(20, 44),
            .Font = New Font("Segoe UI", 8.25!),
            .ForeColor = colorMuted,
            .Text = "Rerata skor kompetensi skala 1-5 (anonim per kelas)"
        }
        cboKelas = New ComboBox With {
            .Name = "cboKelas",
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .FlatStyle = FlatStyle.Flat,
            .Font = New Font("Segoe UI", 8.75!),
            .ForeColor = colorDark,
            .BackColor = Color.FromArgb(248, 250, 252),
            .Size = New Size(280, 28),
            .Cursor = Cursors.Hand,
            .AccessibleName = "Pilih mata kuliah dan kelas"
        }
        AddHandler cboKelas.SelectedIndexChanged, AddressOf cboKelas_SelectedIndexChanged

        pnlChart = New Panel With {
            .Name = "pnlChart",
            .BackColor = Color.White,
            .Location = New Point(20, 74),
            .Size = New Size(pnlChartCard.Width - 40, 304)
        }
        AddHandler pnlChart.Paint, AddressOf pnlChart_Paint

        pnlChartCard.Controls.Add(pnlChart)
        pnlChartCard.Controls.Add(cboKelas)
        pnlChartCard.Controls.Add(lblChartSub)
        pnlChartCard.Controls.Add(lblChartTitle)
        pnlContent.Controls.Add(pnlChartCard)
    End Sub

    Private Sub cboKelas_SelectedIndexChanged(sender As Object, e As EventArgs)
        If isInitializing Then Return
        UpdateSelectedChartCourse()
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

    Private Sub SetupDataGridView()
        dgvMatkul.Columns.Clear()
        dgvMatkul.AutoGenerateColumns = False
        dgvMatkul.RowHeadersVisible = False
        dgvMatkul.AllowUserToResizeRows = False
        dgvMatkul.AllowUserToResizeColumns = False
        dgvMatkul.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMatkul.MultiSelect = False
        dgvMatkul.BackgroundColor = Color.White
        dgvMatkul.BorderStyle = BorderStyle.None
        dgvMatkul.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgvMatkul.GridColor = Color.FromArgb(241, 245, 249)
        dgvMatkul.RowTemplate.Height = 50
        dgvMatkul.ColumnHeadersHeight = 42

        dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colNo", .HeaderText = "NO", .Width = 50,
            .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}
        })
        dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colKode", .HeaderText = "KODE MK", .Width = 100,
            .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}
        })
        dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colMatkul", .HeaderText = "MATA KULIAH",
            .AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, .FillWeight = 40.0!,
            .DefaultCellStyle = New DataGridViewCellStyle With {.Padding = New Padding(10, 0, 10, 0)}
        })
        dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colKelas", .HeaderText = "KELAS", .Width = 75,
            .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}
        })
        dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colSks", .HeaderText = "SKS", .Width = 60,
            .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}
        })
        dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colResponden", .HeaderText = "RESPONDEN", .Width = 130,
            .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}
        })
        dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colSkorFuzzy", .HeaderText = "SKOR FUZZY", .Width = 110,
            .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}
        })
        dgvMatkul.Columns.Add(New DataGridViewTextBoxColumn With {
            .Name = "colKategoriFuzzy", .HeaderText = "PREDIKAT", .Width = 150,
            .DefaultCellStyle = New DataGridViewCellStyle With {.Alignment = DataGridViewContentAlignment.MiddleCenter}
        })
    End Sub

    Private Async Function LoadDataMatkulDosenAsync() As Task
        dgvMatkul.Rows.Clear()
        lblKpi1Value.Text = "Menghitung..."
        lblKpi1Sub.Text = "Memuat data evaluasi dari database"
        lblKpi1Sub.ForeColor = colorMuted
        ApplyPredikatBadge(lblKpi2Badge, "MEMPROSES")
        lblKpi2Sub.Text = "Menjalankan inferensi Fuzzy Mamdani..."
        lblKpi3Value.Text = "-"
        lblKpi3Sub.Text = "Menghitung responden..."
        lblTableSub.Text = "Memuat hasil agregasi evaluasi mahasiswa per kelas..."

        Try
            Dim semester As String = If(cboSemester IsNot Nothing AndAlso cboSemester.SelectedItem IsNot Nothing, cboSemester.SelectedItem.ToString(), EdomEvaluationRepository.ActiveSemester)
            lblBreadcrumbSub.Text = "Semester " & semester & " • Evaluasi Dosen Jurusan TIK"
            Dim courses = EdomEvaluationRepository.GetDosenEvaluations(UserSession.UserId, semester)
            Dim overall = EdomEvaluationRepository.GetDosenOverallSummary(UserSession.UserId, semester)
            Dim evaluatedCourses As Integer = 0
            Dim no As Integer = 1

            For Each c In courses
                Dim skorText As String = "-"
                Dim predText As String = "BELUM ADA DATA"

                If c.HasCompleteCategories Then
                    Dim fuzzy = Await FuzzyService.HitungAsync(
                        c.AvgPedagogik.Value,
                        c.AvgProfesional.Value,
                        c.AvgKepribadian.Value,
                        c.AvgSosial.Value)
                    skorText = fuzzy.Skor.ToString("F2", CultureInfo.InvariantCulture)
                    predText = fuzzy.Predikat.ToUpper()
                    evaluatedCourses += 1
                End If

                dgvMatkul.Rows.Add(
                    no,
                    c.KodeMk,
                    c.NamaMk,
                    c.Kelas,
                    c.Sks.ToString() & " SKS",
                    c.RespondenCount.ToString() & " Mahasiswa",
                    skorText,
                    predText
                )
                no += 1
            Next

            If overall.HasCompleteCategories Then
                Dim overallFuzzy = Await FuzzyService.HitungAsync(
                    overall.AvgPedagogik.Value,
                    overall.AvgProfesional.Value,
                    overall.AvgKepribadian.Value,
                    overall.AvgSosial.Value)

                lblKpi1Value.Text = overallFuzzy.Skor.ToString("F2", CultureInfo.InvariantCulture) & " / 100"
                lblKpi1Sub.Text = String.Format(
                    CultureInfo.InvariantCulture,
                    "Ped {0:F2} • Pro {1:F2} • Kep {2:F2} • Sos {3:F2}",
                    overall.AvgPedagogik.Value,
                    overall.AvgProfesional.Value,
                    overall.AvgKepribadian.Value,
                    overall.AvgSosial.Value)
                lblKpi1Sub.ForeColor = colorMuted

                ApplyPredikatBadge(lblKpi2Badge, overallFuzzy.Predikat.ToUpper())
                Dim maxMu As Double = Math.Max(overallFuzzy.MuKurang, Math.Max(overallFuzzy.MuCukup, overallFuzzy.MuBaik))
                lblKpi2Sub.Text = String.Format(CultureInfo.InvariantCulture, "Agregasi Fuzzy: μ = {0:F2} ({1})", maxMu, overallFuzzy.Predikat)
            Else
                lblKpi1Value.Text = "- / 100"
                lblKpi1Sub.Text = "Belum ada evaluasi mahasiswa masuk"
                lblKpi1Sub.ForeColor = colorMuted
                ApplyPredikatBadge(lblKpi2Badge, "BELUM ADA DATA")
                lblKpi2Sub.Text = "Skor dihitung otomatis setelah mahasiswa mengisi"
            End If

            lblKpi3Value.Text = overall.RespondenCount.ToString() & " Evaluasi"
            lblKpi3Sub.Text = evaluatedCourses.ToString() & " dari " & courses.Count.ToString() & " mata kuliah terisi"
            lblTableSub.Text = If(courses.Count = 0,
                "Belum ada mata kuliah yang ditugaskan pada semester " & semester & ".",
                "Hasil agregasi evaluasi mahasiswa per kelas semester " & semester & " (Fuzzy Mamdani)")

            PopulateKelasSelector(courses)

            Dim minHeight As Integer = dgvMatkul.ColumnHeadersHeight + 54
            dgvMatkul.Height = Math.Max(minHeight, dgvMatkul.ColumnHeadersHeight + (dgvMatkul.Rows.Count * dgvMatkul.RowTemplate.Height) + 4)
            pnlTableCard.Height = dgvMatkul.Top + dgvMatkul.Height + 24
            If pnlChartCard IsNot Nothing Then
                pnlChartCard.Top = pnlTableCard.Bottom + 20
                pnlContent.Height = Math.Max(630, pnlChartCard.Bottom + 24)
            Else
                pnlContent.Height = Math.Max(630, pnlTableCard.Bottom + 24)
            End If
        Catch ex As Exception
            If cboKelas IsNot Nothing Then cboKelas.Items.Clear()
            UpdateSelectedChartCourse()
            lblKpi1Value.Text = "Error"
            lblKpi1Sub.Text = "Periksa koneksi MySQL dan Python PATH"
            lblKpi1Sub.ForeColor = colorRed
            ApplyPredikatBadge(lblKpi2Badge, "GAGAL HITUNG")
            lblKpi2Sub.Text = ex.Message
            lblKpi3Value.Text = "-"
            lblKpi3Sub.Text = "Klik menu Rekap Hasil EDOM untuk mencoba lagi"
            lblTableSub.Text = "Gagal memuat evaluasi: " & ex.Message
        End Try
    End Function

    Private Sub PopulateKelasSelector(courses As List(Of DosenCourseSummary))
        If cboKelas Is Nothing Then Return
        Dim prevOfferingId As Integer = If(TypeOf cboKelas.SelectedItem Is KeyValuePair(Of String, DosenCourseSummary),
                                           CType(cboKelas.SelectedItem, KeyValuePair(Of String, DosenCourseSummary)).Value.OfferingId,
                                           -1)
        isInitializing = True
        cboKelas.BeginUpdate()
        Try
            cboKelas.Items.Clear()
            Dim selectedIdx As Integer = -1
            Dim firstCompleteIdx As Integer = -1
            For i As Integer = 0 To courses.Count - 1
                Dim c = courses(i)
                cboKelas.Items.Add(New KeyValuePair(Of String, DosenCourseSummary)($"{c.KodeMk} - {c.NamaMk} ({c.Kelas})", c))
                If firstCompleteIdx < 0 AndAlso c.HasCompleteCategories Then firstCompleteIdx = i
                If prevOfferingId > 0 AndAlso c.OfferingId = prevOfferingId Then selectedIdx = i
            Next
            cboKelas.DisplayMember = "Key"
            If cboKelas.Items.Count > 0 Then
                cboKelas.SelectedIndex = If(selectedIdx >= 0, selectedIdx, If(firstCompleteIdx >= 0, firstCompleteIdx, 0))
            End If
        Finally
            cboKelas.EndUpdate()
            isInitializing = False
        End Try
        UpdateSelectedChartCourse()
    End Sub

    Private Sub UpdateSelectedChartCourse()
        chartSummary = If(cboKelas IsNot Nothing AndAlso TypeOf cboKelas.SelectedItem Is KeyValuePair(Of String, DosenCourseSummary),
                          CType(cboKelas.SelectedItem, KeyValuePair(Of String, DosenCourseSummary)).Value,
                          Nothing)
        If pnlChart IsNot Nothing Then
            If chartSummary IsNot Nothing AndAlso chartSummary.HasCompleteCategories Then
                Dim avgTotal As Double = (chartSummary.AvgPedagogik.Value + chartSummary.AvgProfesional.Value +
                                          chartSummary.AvgKepribadian.Value + chartSummary.AvgSosial.Value) / 4.0
                pnlChart.AccessibleName = String.Format(
                    CultureInfo.InvariantCulture,
                    "{0} ({1}): Total {2:F2}, Pedagogik {3:F2}, Profesional {4:F2}, Kepribadian {5:F2}, Sosial {6:F2}, {7} responden",
                    chartSummary.KodeMk, chartSummary.Kelas, avgTotal,
                    chartSummary.AvgPedagogik.Value, chartSummary.AvgProfesional.Value,
                    chartSummary.AvgKepribadian.Value, chartSummary.AvgSosial.Value,
                    chartSummary.RespondenCount)
            ElseIf chartSummary IsNot Nothing Then
                pnlChart.AccessibleName = $"{chartSummary.KodeMk} ({chartSummary.Kelas}): Belum ada hasil EDOM untuk kelas ini."
            Else
                pnlChart.AccessibleName = "Belum ada kelas yang ditugaskan."
            End If
            pnlChart.Invalidate()
        End If
    End Sub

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
        Dim left = 115.0F, right = Math.Max(left + 100, CSng(pnlChart.ClientSize.Width - 60)), top = 18.0F
        Dim rowH = 48.0F, barH = 20.0F, maxW = right - left

        Using fLabel As New Font("Segoe UI", 9.0!), fValue As New Font("Segoe UI Semibold", 9.0!, FontStyle.Bold),
              labelBrush As New SolidBrush(colorDark), mutedBrush As New SolidBrush(colorMuted),
              barBrush As New SolidBrush(colorNavy), totalBrush As New SolidBrush(colorSlate),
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
                g.DrawString(values(i).ToString("F2", CultureInfo.InvariantCulture), fValue, labelBrush, rect.Right + 6, y + 1)
            Next
        End Using

        Using f As New Font("Segoe UI", 8.0!), b As New SolidBrush(colorMuted)
            g.DrawString("Skala rerata jawaban (1-5)  •  " & chartSummary.RespondenCount.ToString() & " responden", f, b, 0, top + rowH * 5 + 22)
        End Using
    End Sub

    Private Sub GetPredikatColors(predikat As String, ByRef bgCol As Color, ByRef txtCol As Color)
        Dim key As String = If(predikat, "").Trim().ToUpper()
        If key.Contains("BAIK") Then
            bgCol = colorGreenBg
            txtCol = colorGreen
        ElseIf key.Contains("CUKUP") Then
            bgCol = colorAmberBg
            txtCol = colorAmber
        ElseIf key.Contains("KURANG") OrElse key.Contains("GAGAL") Then
            bgCol = colorRedBg
            txtCol = colorRed
        Else
            bgCol = colorSlateBg
            txtCol = colorSlate
        End If
    End Sub

    Private Sub ApplyPredikatBadge(lbl As Label, text As String)
        Dim bgCol As Color
        Dim txtCol As Color
        GetPredikatColors(text, bgCol, txtCol)
        lbl.Text = text
        lbl.BackColor = bgCol
        lbl.ForeColor = txtCol
    End Sub

    Private Sub dgvMatkul_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles dgvMatkul.CellPainting
        If e.RowIndex < 0 Then Return

        If e.ColumnIndex = 7 AndAlso e.Value IsNot Nothing Then
            e.PaintBackground(e.CellBounds, True)
            Dim text As String = e.Value.ToString()
            Dim bgCol As Color
            Dim txtCol As Color
            GetPredikatColors(text, bgCol, txtCol)

            Dim pillW As Integer = Math.Min(134, e.CellBounds.Width - 12)
            Dim pillRect As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - pillW) \ 2, e.CellBounds.Y + (e.CellBounds.Height - 26) \ 2, pillW, 26)

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
            Using path As GraphicsPath = GetRoundedPath(pillRect, 13), brBg As New SolidBrush(bgCol)
                e.Graphics.FillPath(brBg, path)
            End Using

            Using fontPill As New Font("Segoe UI Semibold", 8.0!, FontStyle.Bold),
                  brText As New SolidBrush(txtCol),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(text, fontPill, brText, pillRect, sf)
            End Using
            e.Handled = True
            Return
        End If

        If e.ColumnIndex = 6 AndAlso e.Value IsNot Nothing Then
            e.PaintBackground(e.CellBounds, True)
            Dim text As String = e.Value.ToString()
            Using fontSkor As New Font("Segoe UI Semibold", 9.0!, FontStyle.Bold),
                  brText As New SolidBrush(colorNavy),
                  sf As New StringFormat With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                e.Graphics.DrawString(text, fontSkor, brText, e.CellBounds, sf)
            End Using
            e.Handled = True
            Return
        End If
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
        e.Graphics.Clear(Color.FromArgb(248, 250, 252))
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1)
        Using path As GraphicsPath = GetRoundedPath(rect, 10), br As New SolidBrush(Color.White), penBdr As New Pen(colorBorder, 1.0!)
            e.Graphics.FillPath(br, path)
            e.Graphics.DrawPath(penBdr, path)
        End Using
    End Sub

    Private Sub pnlAiBanner_Paint(sender As Object, e As PaintEventArgs) Handles pnlAiBanner.Paint
        e.Graphics.Clear(Color.FromArgb(248, 250, 252))
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, pnlAiBanner.Width - 1, pnlAiBanner.Height - 1)
        Using path As GraphicsPath = GetRoundedPath(rect, 10), br As New SolidBrush(Color.White), penBdr As New Pen(colorBorder, 1.0!)
            e.Graphics.FillPath(br, path)
            e.Graphics.DrawPath(penBdr, path)
            e.Graphics.SetClip(path)
            Using brAccent As New SolidBrush(colorNavy)
                e.Graphics.FillRectangle(brAccent, 0, 0, 4, pnlAiBanner.Height)
            End Using
            e.Graphics.ResetClip()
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
        dgvMatkul.Width = w - 40
        If cboSemester IsNot Nothing Then
            cboSemester.Location = New Point(pnlTableCard.Width - cboSemester.Width - 20, 22)
        End If
        If pnlChartCard IsNot Nothing Then
            pnlChartCard.Width = w
            pnlChartCard.Top = pnlTableCard.Bottom + 20
            If pnlChart IsNot Nothing Then
                pnlChart.Width = w - 40
                pnlChart.Invalidate()
            End If
            If cboKelas IsNot Nothing Then
                cboKelas.Location = New Point(pnlChartCard.Width - cboKelas.Width - 20, 22)
            End If
            pnlChartCard.Invalidate()
        End If

        pnlAiBanner.Invalidate()
        cardSkor.Invalidate()
        cardKategori.Invalidate()
        cardResponden.Invalidate()
        pnlTableCard.Invalidate()
        pnlTopbar.Invalidate()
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

    Private Sub DosenDashboardForm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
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
