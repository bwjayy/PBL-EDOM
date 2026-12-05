Public Module EdomSelfCheck

    Public Sub RunAllChecks()
        CheckConfigDefaults()
        CheckParseKelasList()
        CheckOfferingValidation()
        CheckPasswordHash()
    End Sub

    Private Sub CheckConfigDefaults()
        If EdomEvaluationRepository.SemesterOptions.Length = 0 OrElse
           EdomEvaluationRepository.SemesterOptions(0) <> EdomEvaluationRepository.ActiveSemester Then
            Throw New Exception("ActiveSemester tidak sinkron dengan SemesterOptions(0).")
        End If
        If Not ModKoneksi.GetConnectionString().Contains(ModKoneksi.MySqlDatabase) Then
            Throw New Exception("GetConnectionString tidak menyertakan MySqlDatabase.")
        End If
    End Sub

    Private Sub CheckParseKelasList()
        Dim kelas = EdomEvaluationRepository.ParseKelasList("ti-3a, TI-3B; ti-3a , ")
        If kelas.Count <> 2 OrElse kelas(0) <> "TI-3A" OrElse kelas(1) <> "TI-3B" Then
            Throw New Exception("ParseKelasList gagal memecah dan menghapus duplikat kelas.")
        End If
    End Sub

    Private Sub CheckOfferingValidation()
        Dim cleanList As List(Of CourseOfferingItem) = Nothing
        Dim err As String = ""

        Dim tooLong As New List(Of CourseOfferingItem) From {
            New CourseOfferingItem With {
                .StudyProgramId = 1,
                .KodeMk = "TIK301",
                .NamaMk = "Pemrograman Visual",
                .Kelas = "TEKNIK-INFORMATIKA-3C-PANJANG",
                .Sks = 3,
                .Semester = "2026/2027 Ganjil"
            }
        }
        If EdomEvaluationRepository.ValidateAndNormalizeOfferings(2, tooLong, cleanList, err) Then
            Throw New Exception("ValidateAndNormalizeOfferings seharusnya menolak kelas > 20 karakter.")
        End If

        Dim duplicates As New List(Of CourseOfferingItem) From {
            New CourseOfferingItem With {.OfferingId = 5, .StudyProgramId = 1, .KodeMk = "tik301", .NamaMk = "Pemrograman Visual", .Kelas = "ti-3c", .Sks = 3, .Semester = "2026/2027 Ganjil"},
            New CourseOfferingItem With {.OfferingId = 0, .StudyProgramId = 1, .KodeMk = "TIK301", .NamaMk = "Pemrograman Visual", .Kelas = "TI-3C", .Sks = 3, .Semester = "2026/2027 Ganjil"}
        }
        If Not EdomEvaluationRepository.ValidateAndNormalizeOfferings(7, duplicates, cleanList, err) Then
            Throw New Exception("ValidateAndNormalizeOfferings menolak data valid: " & err)
        End If
        If cleanList.Count <> 1 OrElse cleanList(0).OfferingId <> 5 OrElse cleanList(0).KodeMk <> "TIK301" Then
            Throw New Exception("ValidateAndNormalizeOfferings gagal menjaga OfferingId saat deduplikasi.")
        End If
    End Sub

    Private Sub CheckPasswordHash()
        Dim hashed = ModKoneksi.HashSHA256("dosen123")
        If hashed = "dosen123" OrElse hashed.Length <> 64 Then
            Throw New Exception("HashSHA256 tidak menghasilkan hash 64 karakter.")
        End If
        If Not ModKoneksi.VerifyPassword("dosen123", hashed) Then
            Throw New Exception("VerifyPassword gagal memverifikasi hash SHA-256.")
        End If
    End Sub

End Module

