Imports System.Data
Imports System.Data.Common

Public Class StudyProgramOption
    Public Property Id As Integer
    Public Property Code As String = String.Empty
    Public Property Name As String = String.Empty

    Public Overrides Function ToString() As String
        Return Name
    End Function
End Class

Public Class CourseOfferingItem
    Public Property OfferingId As Integer
    Public Property StudyProgramId As Integer
    Public Property ProdiCode As String = String.Empty
    Public Property ProdiName As String = String.Empty
    Public Property KodeMk As String = String.Empty
    Public Property NamaMk As String = String.Empty
    Public Property Kelas As String = String.Empty
    Public Property Sks As Integer = 3
    Public Property Semester As String = String.Empty
    Public Property DosenId As Long
    Public Property DosenNama As String = String.Empty
    Public Property SudahTerisi As Boolean

    Public ReadOnly Property DisplayMatkul As String
        Get
            Return $"{KodeMk} - {NamaMk} ({Kelas})"
        End Get
    End Property
End Class

Public Class AnswerInput
    Public Property QuestionId As Long
    Public Property KategoriIndex As Integer
    Public Property Nilai As Integer
End Class

Public Class DosenCourseSummary
    Public Property OfferingId As Integer
    Public Property KodeMk As String = String.Empty
    Public Property NamaMk As String = String.Empty
    Public Property Kelas As String = String.Empty
    Public Property Sks As Integer = 3
    Public Property RespondenCount As Integer
    Public Property AvgPedagogik As Double?
    Public Property AvgProfesional As Double?
    Public Property AvgKepribadian As Double?
    Public Property AvgSosial As Double?

    Public ReadOnly Property HasCompleteCategories As Boolean
        Get
            Return RespondenCount > 0 AndAlso
                   AvgPedagogik.HasValue AndAlso
                   AvgProfesional.HasValue AndAlso
                   AvgKepribadian.HasValue AndAlso
                   AvgSosial.HasValue
        End Get
    End Property
End Class

Public Module EdomEvaluationRepository

    Private tablesChecked As Boolean = False

    Public Sub EnsureTablesReady()
        If tablesChecked Then Return

        Dim sqlOfferings As String =
            "CREATE TABLE IF NOT EXISTS course_offerings (" &
            "    id INT AUTO_INCREMENT PRIMARY KEY, " &
            "    study_program_id INT NOT NULL, " &
            "    dosen_id BIGINT NOT NULL, " &
            "    kode_mk VARCHAR(20) NOT NULL, " &
            "    nama_mk VARCHAR(150) NOT NULL, " &
            "    kelas VARCHAR(20) NOT NULL, " &
            "    sks INT NOT NULL DEFAULT 3, " &
            "    semester VARCHAR(30) NOT NULL DEFAULT '2026/2027 Ganjil', " &
            "    CONSTRAINT fk_offerings_program FOREIGN KEY (study_program_id) REFERENCES study_programs(id) ON DELETE CASCADE, " &
            "    CONSTRAINT fk_offerings_dosen FOREIGN KEY (dosen_id) REFERENCES users(id) ON DELETE CASCADE" &
            ") ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;"

        ' Denormalize kategori_index so deleting a question later never orphans or wipes past responses.
        Dim sqlAnswers As String =
            "CREATE TABLE IF NOT EXISTS edom_answers (" &
            "    id BIGINT AUTO_INCREMENT PRIMARY KEY, " &
            "    mahasiswa_id BIGINT NOT NULL, " &
            "    offering_id INT NOT NULL, " &
            "    question_id BIGINT NOT NULL, " &
            "    kategori_index INT NOT NULL, " &
            "    nilai TINYINT NOT NULL, " &
            "    submitted_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP, " &
            "    UNIQUE KEY uq_mhs_offering_question (mahasiswa_id, offering_id, question_id), " &
            "    CONSTRAINT fk_answers_mahasiswa FOREIGN KEY (mahasiswa_id) REFERENCES users(id) ON DELETE CASCADE, " &
            "    CONSTRAINT fk_answers_offering FOREIGN KEY (offering_id) REFERENCES course_offerings(id) ON DELETE CASCADE" &
            ") ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;"

        ModKoneksi.ExecuteNonQuery(sqlOfferings)
        ModKoneksi.ExecuteNonQuery(sqlAnswers)
        Try
            ModKoneksi.ExecuteNonQuery("ALTER TABLE course_offerings MODIFY COLUMN id INT NOT NULL AUTO_INCREMENT")
        Catch
            ' Ignore if column is already AUTO_INCREMENT.
        End Try

        tablesChecked = True
    End Sub

    Public Function ParseKelasList(rawText As String) As List(Of String)
        Dim result As New List(Of String)()
        If String.IsNullOrWhiteSpace(rawText) Then Return result

        Dim parts = rawText.Split(New Char() {","c, ";"c}, StringSplitOptions.RemoveEmptyEntries)
        For Each part In parts
            Dim cleaned = part.Trim().ToUpper()
            If cleaned <> "" AndAlso Not result.Contains(cleaned) Then
                result.Add(cleaned)
            End If
        Next
        Return result
    End Function

    Public Function ValidateAndNormalizeOfferings(dosenId As Long, offerings As List(Of CourseOfferingItem), ByRef cleanList As List(Of CourseOfferingItem), ByRef errorMsg As String) As Boolean
        cleanList = New List(Of CourseOfferingItem)()
        errorMsg = String.Empty

        If dosenId <= 0 Then
            errorMsg = "ID dosen tidak valid."
            Return False
        End If

        Dim seenKeys As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        If offerings Is Nothing Then Return True

        For Each item In offerings
            If item Is Nothing Then Continue For
            Dim kode = If(item.KodeMk, String.Empty).Trim().ToUpper()
            Dim nama = If(item.NamaMk, String.Empty).Trim()
            Dim kelas = If(item.Kelas, String.Empty).Trim().ToUpper()
            Dim semester = If(item.Semester, String.Empty).Trim()
            Dim sks = item.Sks
            Dim prodiId = item.StudyProgramId

            If prodiId <= 0 OrElse String.IsNullOrWhiteSpace(kode) OrElse String.IsNullOrWhiteSpace(nama) OrElse
               String.IsNullOrWhiteSpace(kelas) OrElse String.IsNullOrWhiteSpace(semester) OrElse sks < 1 OrElse sks > 6 Then
                errorMsg = "Setiap baris mata kuliah harus memiliki prodi, kode MK, nama MK, kelas, semester, dan SKS (1 sampai 6)."
                Return False
            End If
            If kode.Length > 20 Then
                errorMsg = "Kode MK maksimal 20 karakter (" & kode & ")."
                Return False
            End If
            If nama.Length > 150 Then
                errorMsg = "Nama mata kuliah maksimal 150 karakter."
                Return False
            End If
            If kelas.Length > 20 Then
                errorMsg = "Nama kelas maksimal 20 karakter (" & kelas & ")."
                Return False
            End If
            If semester.Length > 30 Then
                errorMsg = "Nama semester maksimal 30 karakter."
                Return False
            End If

            Dim dedupKey = $"{prodiId}|{kode}|{kelas}|{semester}"
            If seenKeys.Contains(dedupKey) Then Continue For
            seenKeys.Add(dedupKey)

            cleanList.Add(New CourseOfferingItem With {
                .OfferingId = item.OfferingId,
                .StudyProgramId = prodiId,
                .KodeMk = kode,
                .NamaMk = nama,
                .Kelas = kelas,
                .Sks = sks,
                .Semester = semester,
                .DosenId = dosenId
            })
        Next

        Return True
    End Function

    Public Const ActiveSemester As String = "2026/2027 Ganjil"

    Public ReadOnly SemesterOptions As String() = {
        ActiveSemester,
        "2025/2026 Genap",
        "2025/2026 Ganjil"
    }

    Public Function GetStudyPrograms() As List(Of StudyProgramOption)
        Dim list As New List(Of StudyProgramOption)()
        Try
            Dim dt As DataTable = ModKoneksi.ExecuteQuery("SELECT id, code, name FROM study_programs ORDER BY id ASC")
            If dt IsNot Nothing AndAlso dt.Rows.Count > 0 Then
                For Each r As DataRow In dt.Rows
                    list.Add(New StudyProgramOption With {
                        .Id = Convert.ToInt32(r("id")),
                        .Code = r("code").ToString().Trim(),
                        .Name = r("name").ToString().Trim()
                    })
                Next
                Return list
            End If
        Catch ex As Exception
            Diagnostics.Debug.WriteLine("GetStudyPrograms fallback: " & ex.Message)
        End Try

        Return New List(Of StudyProgramOption) From {
            New StudyProgramOption With {.Id = 1, .Code = "TI", .Name = "Teknik Informatika"},
            New StudyProgramOption With {.Id = 2, .Code = "TMJ", .Name = "Teknik Multimedia dan Jaringan"},
            New StudyProgramOption With {.Id = 3, .Code = "TMD", .Name = "Teknik Multimedia Digital"},
            New StudyProgramOption With {.Id = 4, .Code = "RKS", .Name = "Rekayasa Keamanan Siber"}
        }
    End Function

    Public Function GetOfferingsByDosen(dosenId As Long) As List(Of CourseOfferingItem)
        EnsureTablesReady()

        Dim sql As String =
            "SELECT co.id, co.study_program_id, COALESCE(sp.code, '') AS prodi_code, COALESCE(sp.name, 'Umum') AS prodi_name, " &
            "       co.kode_mk, co.nama_mk, co.kelas, co.sks, co.semester, co.dosen_id " &
            "FROM course_offerings co " &
            "LEFT JOIN study_programs sp ON sp.id = co.study_program_id " &
            "WHERE co.dosen_id = @dosenId " &
            "ORDER BY co.semester DESC, co.kode_mk ASC, co.kelas ASC, co.id ASC"

        Dim p As New Dictionary(Of String, Object) From {{"dosenId", dosenId}}
        Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql, p)
        Dim list As New List(Of CourseOfferingItem)()

        For Each r As DataRow In dt.Rows
            list.Add(New CourseOfferingItem With {
                .OfferingId = Convert.ToInt32(r("id")),
                .StudyProgramId = Convert.ToInt32(r("study_program_id")),
                .ProdiCode = r("prodi_code").ToString().Trim(),
                .ProdiName = r("prodi_name").ToString().Trim(),
                .KodeMk = r("kode_mk").ToString().Trim(),
                .NamaMk = r("nama_mk").ToString().Trim(),
                .Kelas = r("kelas").ToString().Trim(),
                .Sks = Convert.ToInt32(r("sks")),
                .Semester = r("semester").ToString().Trim(),
                .DosenId = Convert.ToInt64(r("dosen_id"))
            })
        Next

        Return list
    End Function

    Public Function CountAnswersForOffering(offeringId As Integer) As Integer
        If offeringId <= 0 Then Return 0
        EnsureTablesReady()
        Dim p As New Dictionary(Of String, Object) From {{"offeringId", offeringId}}
        Dim cnt = ModKoneksi.ExecuteScalar("SELECT COUNT(*) FROM edom_answers WHERE offering_id = @offeringId", p)
        Return If(cnt Is Nothing OrElse IsDBNull(cnt), 0, Convert.ToInt32(cnt))
    End Function

    Public Function GetOfferingSummaryByDosen(Optional semester As String = ActiveSemester) As Dictionary(Of Long, String)
        Dim result As New Dictionary(Of Long, String)()
        Try
            EnsureTablesReady()
            Dim sql As String =
                "SELECT dosen_id, COUNT(DISTINCT kode_mk) AS mk_count, COUNT(*) AS kelas_count " &
                "FROM course_offerings WHERE semester = @semester GROUP BY dosen_id"
            Dim p As New Dictionary(Of String, Object) From {{"semester", semester}}
            Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql, p)
            For Each r As DataRow In dt.Rows
                Dim dosenId = Convert.ToInt64(r("dosen_id"))
                Dim mkCount = Convert.ToInt32(r("mk_count"))
                Dim kelasCount = Convert.ToInt32(r("kelas_count"))
                result(dosenId) = $"{mkCount} MK ({kelasCount} Kelas)"
            Next
        Catch ex As Exception
            Diagnostics.Debug.WriteLine("GetOfferingSummaryByDosen: " & ex.Message)
        End Try
        Return result
    End Function

    Public Function GetTotalOfferingsCount(Optional semester As String = ActiveSemester) As Integer
        EnsureTablesReady()
        Dim p As New Dictionary(Of String, Object) From {{"semester", semester}}
        Dim cnt = ModKoneksi.ExecuteScalar(
            "SELECT COUNT(*) FROM course_offerings co " &
            "INNER JOIN users u ON u.id = co.dosen_id " &
            "WHERE co.semester = @semester AND COALESCE(u.is_deleted, 0) = 0", p)
        Return If(cnt Is Nothing OrElse IsDBNull(cnt), 0, Convert.ToInt32(cnt))
    End Function

    Public Function SaveDosenOfferings(dosenId As Long, offerings As List(Of CourseOfferingItem), ByRef errorMsg As String) As Boolean
        Dim cleanList As List(Of CourseOfferingItem) = Nothing
        If Not ValidateAndNormalizeOfferings(dosenId, offerings, cleanList, errorMsg) Then
            Return False
        End If

        Try
            EnsureTablesReady()

            ' Update existing rows in place so edom_answers foreign keys are not wiped by ON DELETE CASCADE.
            Using conn As DbConnection = ModKoneksi.OpenConnection()
                Using tx As DbTransaction = conn.BeginTransaction()
                    Try
                        Dim existingIds As New HashSet(Of Integer)()
                        Using cmdGet As DbCommand = ModKoneksi.CreateCommand(
                            "SELECT id FROM course_offerings WHERE dosen_id = @dosenId",
                            conn,
                            New Dictionary(Of String, Object) From {{"dosenId", dosenId}})
                            cmdGet.Transaction = tx
                            Using rdr = cmdGet.ExecuteReader()
                                While rdr.Read()
                                    existingIds.Add(Convert.ToInt32(rdr("id")))
                                End While
                            End Using
                        End Using

                        Dim keptIds As New HashSet(Of Integer)()
                        For Each item In cleanList
                            If item.OfferingId > 0 AndAlso existingIds.Contains(item.OfferingId) Then
                                keptIds.Add(item.OfferingId)
                            End If
                        Next

                        For Each oldId In existingIds
                            If Not keptIds.Contains(oldId) Then
                                Using cmdDel As DbCommand = ModKoneksi.CreateCommand(
                                    "DELETE FROM course_offerings WHERE id = @id AND dosen_id = @dosenId",
                                    conn,
                                    New Dictionary(Of String, Object) From {{"id", oldId}, {"dosenId", dosenId}})
                                    cmdDel.Transaction = tx
                                    cmdDel.ExecuteNonQuery()
                                End Using
                            End If
                        Next

                        For Each item In cleanList
                            If item.OfferingId > 0 AndAlso existingIds.Contains(item.OfferingId) Then
                                Dim pUpd As New Dictionary(Of String, Object) From {
                                    {"id", item.OfferingId},
                                    {"dosenId", dosenId},
                                    {"prodiId", item.StudyProgramId},
                                    {"kode", item.KodeMk},
                                    {"nama", item.NamaMk},
                                    {"kelas", item.Kelas},
                                    {"sks", item.Sks},
                                    {"semester", item.Semester}
                                }
                                Using cmdUpd As DbCommand = ModKoneksi.CreateCommand(
                                    "UPDATE course_offerings SET study_program_id = @prodiId, kode_mk = @kode, nama_mk = @nama, " &
                                    "kelas = @kelas, sks = @sks, semester = @semester WHERE id = @id AND dosen_id = @dosenId",
                                    conn, pUpd)
                                    cmdUpd.Transaction = tx
                                    cmdUpd.ExecuteNonQuery()
                                End Using
                            Else
                                Dim pIns As New Dictionary(Of String, Object) From {
                                    {"prodiId", item.StudyProgramId},
                                    {"dosenId", dosenId},
                                    {"kode", item.KodeMk},
                                    {"nama", item.NamaMk},
                                    {"kelas", item.Kelas},
                                    {"sks", item.Sks},
                                    {"semester", item.Semester}
                                }
                                Using cmdIns As DbCommand = ModKoneksi.CreateCommand(
                                    "INSERT INTO course_offerings (study_program_id, dosen_id, kode_mk, nama_mk, kelas, sks, semester) " &
                                    "VALUES (@prodiId, @dosenId, @kode, @nama, @kelas, @sks, @semester)",
                                    conn, pIns)
                                    cmdIns.Transaction = tx
                                    cmdIns.ExecuteNonQuery()
                                End Using
                            End If
                        Next

                        tx.Commit()
                        Return True
                    Catch
                        tx.Rollback()
                        Throw
                    End Try
                End Using
            End Using
        Catch ex As Exception
            errorMsg = ex.Message
            Return False
        End Try
    End Function

    Public Function GetOfferingsForMahasiswa(mahasiswaId As Long, studyProgramId As Integer, semester As String, Optional kelas As String = "") As List(Of CourseOfferingItem)
        EnsureTablesReady()

        Dim kelasFilter As String = If(kelas, String.Empty).Trim().ToUpper()
        Dim sql As String =
            "SELECT co.id, co.study_program_id, co.kode_mk, co.nama_mk, co.kelas, co.sks, co.semester, co.dosen_id, " &
            "       u.name AS dosen_name, dp.gelar_depan, dp.gelar_belakang, " &
            "       EXISTS(SELECT 1 FROM edom_answers a WHERE a.mahasiswa_id = @mhsId AND a.offering_id = co.id) AS sudah_terisi " &
            "FROM course_offerings co " &
            "INNER JOIN users u ON u.id = co.dosen_id " &
            "LEFT JOIN dosen_profiles dp ON dp.user_id = u.id " &
            "WHERE co.study_program_id = @prodiId AND co.semester = @semester " &
            "  AND COALESCE(u.is_deleted, 0) = 0 " &
            "  AND (@kelas = '' OR UPPER(co.kelas) = @kelas) " &
            "ORDER BY u.name ASC, co.kode_mk ASC, co.kelas ASC"

        Dim p As New Dictionary(Of String, Object) From {
            {"mhsId", mahasiswaId},
            {"prodiId", studyProgramId},
            {"semester", semester},
            {"kelas", kelasFilter}
        }

        Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql, p)
        Dim list As New List(Of CourseOfferingItem)()
        For Each r As DataRow In dt.Rows
            Dim nama As String = r("dosen_name").ToString().Trim()
            Dim gelarD As String = If(IsDBNull(r("gelar_depan")), "", r("gelar_depan").ToString().Trim())
            Dim gelarB As String = If(IsDBNull(r("gelar_belakang")), "", r("gelar_belakang").ToString().Trim())
            If Not String.IsNullOrEmpty(gelarD) Then nama = gelarD & " " & nama
            If Not String.IsNullOrEmpty(gelarB) Then nama = nama & ", " & gelarB

            list.Add(New CourseOfferingItem With {
                .OfferingId = Convert.ToInt32(r("id")),
                .StudyProgramId = Convert.ToInt32(r("study_program_id")),
                .KodeMk = r("kode_mk").ToString(),
                .NamaMk = r("nama_mk").ToString(),
                .Kelas = r("kelas").ToString(),
                .Sks = Convert.ToInt32(r("sks")),
                .Semester = r("semester").ToString(),
                .DosenId = Convert.ToInt64(r("dosen_id")),
                .DosenNama = nama,
                .SudahTerisi = (Convert.ToInt32(r("sudah_terisi")) = 1)
            })
        Next
        Return list
    End Function

    Public Function HasSubmitted(mahasiswaId As Long, offeringId As Integer) As Boolean
        EnsureTablesReady()
        Dim p As New Dictionary(Of String, Object) From {
            {"mhsId", mahasiswaId},
            {"offeringId", offeringId}
        }
        Dim cnt = ModKoneksi.ExecuteScalar(
            "SELECT COUNT(*) FROM edom_answers WHERE mahasiswa_id = @mhsId AND offering_id = @offeringId", p)
        Return cnt IsNot Nothing AndAlso Convert.ToInt32(cnt) > 0
    End Function

    Public Sub SaveAnswers(mahasiswaId As Long, offeringId As Integer, answers As List(Of AnswerInput))
        EnsureTablesReady()

        If mahasiswaId <= 0 Then Throw New InvalidOperationException("Sesi mahasiswa tidak valid.")
        If offeringId <= 0 Then Throw New InvalidOperationException("Mata kuliah tidak valid.")
        If answers Is Nothing OrElse answers.Count = 0 Then Throw New InvalidOperationException("Daftar jawaban kosong.")

        For Each ans In answers
            If ans.Nilai < 1 OrElse ans.Nilai > 5 Then
                Throw New ArgumentOutOfRangeException("nilai", "Setiap jawaban harus bernilai 1 sampai 5.")
            End If
            If ans.KategoriIndex < 1 OrElse ans.KategoriIndex > 4 Then
                Throw New ArgumentOutOfRangeException("kategori_index", "Kategori soal harus berada pada rentang 1 sampai 4.")
            End If
        Next

        If HasSubmitted(mahasiswaId, offeringId) Then
            Throw New InvalidOperationException("Kuisioner untuk mata kuliah ini sudah pernah Anda kirim.")
        End If

        ' Wrap all question inserts in one transaction so partial submissions cannot occur.
        Using conn As DbConnection = ModKoneksi.OpenConnection()
            Using tx As DbTransaction = conn.BeginTransaction()
                Try
                    Dim sql As String =
                        "INSERT INTO edom_answers (mahasiswa_id, offering_id, question_id, kategori_index, nilai) " &
                        "VALUES (@mhsId, @offeringId, @qId, @katIdx, @nilai)"

                    For Each ans In answers
                        Dim p As New Dictionary(Of String, Object) From {
                            {"mhsId", mahasiswaId},
                            {"offeringId", offeringId},
                            {"qId", ans.QuestionId},
                            {"katIdx", ans.KategoriIndex},
                            {"nilai", ans.Nilai}
                        }
                        Using cmd As DbCommand = ModKoneksi.CreateCommand(sql, conn, p)
                            cmd.Transaction = tx
                            cmd.ExecuteNonQuery()
                        End Using
                    Next

                    tx.Commit()
                Catch
                    tx.Rollback()
                    Throw
                End Try
            End Using
        End Using
    End Sub

    Public Function GetDosenEvaluations(dosenId As Long, Optional semester As String = ActiveSemester) As List(Of DosenCourseSummary)
        EnsureTablesReady()

        Dim sql As String =
            "SELECT co.id, co.kode_mk, co.nama_mk, co.kelas, co.sks, " &
            "       COUNT(DISTINCT a.mahasiswa_id) AS responden_count, " &
            "       AVG(CASE WHEN a.kategori_index = 1 THEN a.nilai END) AS avg_ped, " &
            "       AVG(CASE WHEN a.kategori_index = 2 THEN a.nilai END) AS avg_pro, " &
            "       AVG(CASE WHEN a.kategori_index = 3 THEN a.nilai END) AS avg_kep, " &
            "       AVG(CASE WHEN a.kategori_index = 4 THEN a.nilai END) AS avg_sos " &
            "FROM course_offerings co " &
            "LEFT JOIN edom_answers a ON a.offering_id = co.id " &
            "WHERE co.dosen_id = @dosenId AND co.semester = @semester " &
            "GROUP BY co.id, co.kode_mk, co.nama_mk, co.kelas, co.sks " &
            "ORDER BY co.id ASC"

        Dim p As New Dictionary(Of String, Object) From {
            {"dosenId", dosenId},
            {"semester", semester}
        }

        Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql, p)
        Dim list As New List(Of DosenCourseSummary)()
        For Each r As DataRow In dt.Rows
            list.Add(New DosenCourseSummary With {
                .OfferingId = Convert.ToInt32(r("id")),
                .KodeMk = r("kode_mk").ToString(),
                .NamaMk = r("nama_mk").ToString(),
                .Kelas = r("kelas").ToString(),
                .Sks = Convert.ToInt32(r("sks")),
                .RespondenCount = Convert.ToInt32(r("responden_count")),
                .AvgPedagogik = ToNullableDouble(r("avg_ped")),
                .AvgProfesional = ToNullableDouble(r("avg_pro")),
                .AvgKepribadian = ToNullableDouble(r("avg_kep")),
                .AvgSosial = ToNullableDouble(r("avg_sos"))
            })
        Next
        Return list
    End Function

    Public Function GetDosenOverallSummary(dosenId As Long, Optional semester As String = ActiveSemester) As DosenCourseSummary
        EnsureTablesReady()

        Dim sql As String =
            "SELECT COUNT(DISTINCT CONCAT(a.mahasiswa_id, '-', a.offering_id)) AS total_evaluasi, " &
            "       AVG(CASE WHEN a.kategori_index = 1 THEN a.nilai END) AS avg_ped, " &
            "       AVG(CASE WHEN a.kategori_index = 2 THEN a.nilai END) AS avg_pro, " &
            "       AVG(CASE WHEN a.kategori_index = 3 THEN a.nilai END) AS avg_kep, " &
            "       AVG(CASE WHEN a.kategori_index = 4 THEN a.nilai END) AS avg_sos " &
            "FROM course_offerings co " &
            "INNER JOIN edom_answers a ON a.offering_id = co.id " &
            "WHERE co.dosen_id = @dosenId AND co.semester = @semester"

        Dim p As New Dictionary(Of String, Object) From {
            {"dosenId", dosenId},
            {"semester", semester}
        }

        Dim dt As DataTable = ModKoneksi.ExecuteQuery(sql, p)
        If dt.Rows.Count = 0 Then Return New DosenCourseSummary()

        Dim r = dt.Rows(0)
        Return New DosenCourseSummary With {
            .RespondenCount = Convert.ToInt32(r("total_evaluasi")),
            .AvgPedagogik = ToNullableDouble(r("avg_ped")),
            .AvgProfesional = ToNullableDouble(r("avg_pro")),
            .AvgKepribadian = ToNullableDouble(r("avg_kep")),
            .AvgSosial = ToNullableDouble(r("avg_sos"))
        }
    End Function

    Private Function ToNullableDouble(val As Object) As Double?
        If val Is Nothing OrElse IsDBNull(val) Then Return Nothing
        Return Convert.ToDouble(val)
    End Function

End Module
