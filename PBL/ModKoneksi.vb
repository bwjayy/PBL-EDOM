Imports System.Data
Imports System.Data.Common
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text
Imports MySql.Data.MySqlClient

Public Module ModKoneksi

    ' Load .env before initializing connection settings so field order stays valid.
    Private ReadOnly DotEnvValues As Dictionary(Of String, String) = LoadDotEnvValues()

    Public MySqlHost As String = GetEnvOrDefault("EDOM_DB_HOST", "127.0.0.1")
    Public MySqlPort As Integer = GetEnvIntOrDefault("EDOM_DB_PORT", 3306)
    Public MySqlDatabase As String = GetEnvOrDefault("EDOM_DB_NAME", "edom_pbl")
    Public MySqlUser As String = GetEnvOrDefault("EDOM_DB_USER", "root")
    Public MySqlPassword As String = GetEnvOrDefault("EDOM_DB_PASS", "", allowEmpty:=True)
    Public MySqlSslModeValue As MySqlSslMode = ParseSslMode(GetEnvOrDefault("EDOM_DB_SSL", ""), MySqlHost)

    Friend Function TryParseEnvLine(line As String, ByRef key As String, ByRef value As String) As Boolean
        key = String.Empty
        value = String.Empty
        If String.IsNullOrWhiteSpace(line) Then Return False

        Dim trimmed As String = line.Trim()
        If trimmed.StartsWith("#"c) Then Return False
        If trimmed.StartsWith("export ", StringComparison.OrdinalIgnoreCase) Then
            trimmed = trimmed.Substring(7).TrimStart()
        End If

        Dim eqIdx As Integer = trimmed.IndexOf("="c)
        If eqIdx <= 0 Then Return False

        key = trimmed.Substring(0, eqIdx).Trim()
        If String.IsNullOrEmpty(key) Then Return False

        Dim rawVal As String = trimmed.Substring(eqIdx + 1).Trim()
        If rawVal.Length >= 2 AndAlso
           ((rawVal.StartsWith(""""c) AndAlso rawVal.EndsWith(""""c)) OrElse
            (rawVal.StartsWith("'"c) AndAlso rawVal.EndsWith("'"c))) Then
            rawVal = rawVal.Substring(1, rawVal.Length - 2)
        End If

        value = rawVal
        Return True
    End Function

    Private Function LoadDotEnvValues() As Dictionary(Of String, String)
        Dim result As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase)
        Dim searchRoots As String() = {AppContext.BaseDirectory, Directory.GetCurrentDirectory()}

        For Each root In searchRoots
            If String.IsNullOrWhiteSpace(root) Then Continue For
            Try
                Dim dir As New DirectoryInfo(root)
                For depth As Integer = 0 To 6
                    If dir Is Nothing Then Exit For
                    Dim envPath As String = Path.Combine(dir.FullName, ".env")
                    If File.Exists(envPath) Then
                        For Each line In File.ReadAllLines(envPath)
                            Dim k As String = Nothing
                            Dim v As String = Nothing
                            If TryParseEnvLine(line, k, v) Then
                                result(k) = v
                            End If
                        Next
                        Return result
                    End If
                    dir = dir.Parent
                Next
            Catch
                ' Ignore inaccessible paths and fall back to process env vars / defaults.
            End Try
        Next

        Return result
    End Function

    Private Function GetEnvOrDefault(name As String, fallback As String, Optional allowEmpty As Boolean = False) As String
        Dim val As String = Environment.GetEnvironmentVariable(name)
        If val IsNot Nothing AndAlso (allowEmpty OrElse Not String.IsNullOrWhiteSpace(val)) Then
            Return If(allowEmpty, val, val.Trim())
        End If

        Dim fileVal As String = Nothing
        If DotEnvValues.TryGetValue(name, fileVal) AndAlso (allowEmpty OrElse Not String.IsNullOrWhiteSpace(fileVal)) Then
            Return If(allowEmpty, fileVal, fileVal.Trim())
        End If

        Return fallback
    End Function

    Private Function GetEnvIntOrDefault(name As String, fallback As Integer) As Integer
        Dim raw As String = GetEnvOrDefault(name, String.Empty)
        Dim parsed As Integer
        If Integer.TryParse(raw, parsed) AndAlso parsed > 0 Then
            Return parsed
        End If
        Return fallback
    End Function

    Friend Function IsLocalHost(host As String) As Boolean
        If String.IsNullOrWhiteSpace(host) Then Return True
        Dim h As String = host.Trim()
        Return h.Equals("127.0.0.1", StringComparison.OrdinalIgnoreCase) OrElse
               h.Equals("localhost", StringComparison.OrdinalIgnoreCase) OrElse
               h.Equals("::1", StringComparison.OrdinalIgnoreCase)
    End Function

    Friend Function ParseSslMode(raw As String, host As String) As MySqlSslMode
        If String.IsNullOrWhiteSpace(raw) Then
            Return If(IsLocalHost(host), MySqlSslMode.Disabled, MySqlSslMode.Required)
        End If

        Select Case raw.Trim().ToLowerInvariant()
            Case "disabled", "none"
                Return MySqlSslMode.Disabled
            Case "preferred"
                Return MySqlSslMode.Preferred
            Case "required"
                Return MySqlSslMode.Required
            Case "verifyca"
                Return MySqlSslMode.VerifyCA
            Case "verifyfull"
                Return MySqlSslMode.VerifyFull
            Case Else
                Return MySqlSslMode.Required
        End Select
    End Function

    Private Const Pbkdf2Prefix As String = "pbkdf2"
    Private Const Pbkdf2Iterations As Integer = 100000
    Private Const Pbkdf2SaltSize As Integer = 16
    Private Const Pbkdf2HashSize As Integer = 32

    Public Function GetConnectionString() As String
        Dim builder As New MySqlConnectionStringBuilder() With {
            .Server = MySqlHost,
            .Port = CUInt(MySqlPort),
            .Database = MySqlDatabase,
            .UserID = MySqlUser,
            .Password = MySqlPassword,
            .SslMode = MySqlSslModeValue,
            .CharacterSet = "utf8mb4",
            .ConnectionTimeout = CUInt(If(IsLocalHost(MySqlHost), 5, 15))
        }
        Return builder.ConnectionString
    End Function

    Public Function GetNewConnection() As DbConnection
        Return New MySqlConnection(GetConnectionString())
    End Function

    ' Fallback between XAMPP ports 3306 and 3307 only when targeting localhost.
    Public Function OpenConnection() As DbConnection
        Try
            Dim conn As DbConnection = GetNewConnection()
            conn.Open()
            Return conn
        Catch ex As Exception
            If Not IsLocalHost(MySqlHost) Then Throw

            Dim altPort As Integer = If(MySqlPort = 3307, 3306, 3307)
            Dim origPort As Integer = MySqlPort
            MySqlPort = altPort
            Try
                Dim connAlt As DbConnection = GetNewConnection()
                connAlt.Open()
                Return connAlt
            Catch
                MySqlPort = origPort
                Throw
            End Try
        End Try
    End Function

    Public Function TestConnection(ByRef errorMessage As String) As Boolean
        Try
            Using conn As DbConnection = OpenConnection()
                errorMessage = String.Empty
                Return True
            End Using
        Catch ex As Exception
            errorMessage = ex.Message
            Return False
        End Try
    End Function

    Public Function CreateCommand(query As String, conn As DbConnection, Optional parameters As Dictionary(Of String, Object) = Nothing) As DbCommand
        Dim cmd As DbCommand = conn.CreateCommand()
        cmd.CommandText = query

        If parameters IsNot Nothing Then
            For Each kvp In parameters
                Dim paramName As String = kvp.Key
                If Not paramName.StartsWith("@") Then paramName = "@" & paramName

                Dim param As DbParameter = cmd.CreateParameter()
                param.ParameterName = paramName
                param.Value = If(kvp.Value, DBNull.Value)
                cmd.Parameters.Add(param)
            Next
        End If

        Return cmd
    End Function

    Public Function ExecuteQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As DataTable
        Dim dt As New DataTable()
        Using conn As DbConnection = OpenConnection()
            Using cmd As DbCommand = CreateCommand(query, conn, parameters)
                Using adapter As New MySqlDataAdapter(CType(cmd, MySqlCommand))
                    adapter.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    Public Function ExecuteNonQuery(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Integer
        Using conn As DbConnection = OpenConnection()
            Using cmd As DbCommand = CreateCommand(query, conn, parameters)
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function ExecuteScalar(query As String, Optional parameters As Dictionary(Of String, Object) = Nothing) As Object
        Using conn As DbConnection = OpenConnection()
            Using cmd As DbCommand = CreateCommand(query, conn, parameters)
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    Public Function HashPassword(password As String) As String
        If String.IsNullOrEmpty(password) Then
            Throw New ArgumentException("Kata sandi tidak boleh kosong.", NameOf(password))
        End If

        Dim salt As Byte() = RandomNumberGenerator.GetBytes(Pbkdf2SaltSize)
        Dim hash As Byte() = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(password),
            salt,
            Pbkdf2Iterations,
            HashAlgorithmName.SHA256,
            Pbkdf2HashSize)

        Return String.Join("$", Pbkdf2Prefix, Pbkdf2Iterations.ToString(), Convert.ToBase64String(salt), Convert.ToBase64String(hash))
    End Function

    Public Function VerifyPassword(inputPassword As String, storedHash As String) As Boolean
        If String.IsNullOrEmpty(inputPassword) OrElse String.IsNullOrEmpty(storedHash) Then
            Return False
        End If

        If storedHash.StartsWith(Pbkdf2Prefix & "$", StringComparison.Ordinal) Then
            Dim parts As String() = storedHash.Split("$"c)
            If parts.Length <> 4 Then Return False

            Dim iterations As Integer
            If Not Integer.TryParse(parts(1), iterations) OrElse iterations <= 0 Then Return False

            Try
                Dim salt As Byte() = Convert.FromBase64String(parts(2))
                Dim expectedHash As Byte() = Convert.FromBase64String(parts(3))
                Dim actualHash As Byte() = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(inputPassword),
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    expectedHash.Length)
                Return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash)
            Catch
                Return False
            End Try
        End If

        ' Accept legacy 64-char SHA-256 hex hashes without allowing plaintext passwords.
        If storedHash.Length = 64 Then
            Dim inputHashBytes As Byte() = Encoding.UTF8.GetBytes(HashSHA256(inputPassword))
            Dim storedHashBytes As Byte() = Encoding.UTF8.GetBytes(storedHash.ToLowerInvariant())
            Return CryptographicOperations.FixedTimeEquals(inputHashBytes, storedHashBytes)
        End If

        Return False
    End Function

    Public Function HashSHA256(text As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(text))
            Dim sb As New StringBuilder()
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

End Module
