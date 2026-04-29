Imports System.Net
Imports System.IO
Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text
Imports System.Data.OleDb
Imports MySql.Data.MySqlClient
Imports System.Security.Permissions
Imports System.Runtime.InteropServices
Imports System.Net.Mail
Imports System.Reflection
Module clsKoneksi
    Public connetionString As String

    Public conn As New OleDbConnection
    Public connNew As New OleDbConnection
    Public ds As New DataSet
    Public cmd As New OleDbCommand
    Public dt As New DataTable
    Public da As New OleDbDataAdapter
    Public dr As OleDbDataReader
    Public query As String

    'Public idMySQL As String = "u583219658_vspro"
    'Public passMySQL As String = "@Kasuari71a"
    'Public serverMySQL As String = "srv1634.hstgr.io"
    'Public databaseMySQL As String = "u583219658_vspro"
    'Public portMySQL As String = "3306"


    Public idMySQL As String = "u583219658_glnew"
    Public passMySQL As String = "@Kasuari71a"
    Public serverMySQL As String = "srv1634.hstgr.io"
    Public databaseMySQL As String = "u583219658_glnew"
    Public portMySQL As String = "3306"
    Public connectionMainMysql As MySqlConnection
    Public connectionMainMysql2 As MySqlConnection


    'Public idMySQL As String = "u583219658_icsnew"
    'Public passMySQL As String = "@Gudang2025"
    'Public serverMySQL As String = "srv1634.hstgr.io"
    'Public databaseMySQL As String = "u583219658_icsnew"
    'Public portMySQL As String = "3306"
    'Public connectionMainMysql As MySqlConnection
    Public cUserName As String = ""
    Public cJabatan As String = ""
    Public cBulan As Integer = 0
    Public cTahun As Integer = 0
    Public IsSaved As Boolean = True

    Public CurrentUsername As String = ""
    Public CurrentGudang As String = ""
    Public generatedPassword As String = ""


    Public Function getConnectionMysql(Optional ByVal pilihan As Integer = 1) As MySqlConnection

        Select Case pilihan
            Case 1
                Return connectionMainMysql
            Case Else
                Return connectionMainMysql
        End Select

    End Function


    Public Sub createNewConnectionMysql()
        Dim connectionString As String =
            "server=" & serverMySQL & ";user=" & idMySQL & ";database=" & databaseMySQL &
            ";port=" & portMySQL & ";password=" & passMySQL & ";Pooling=true;Min Pool Size=0;Max Pool Size=30;"

        Try
            If connectionMainMysql IsNot Nothing Then
                If connectionMainMysql.State = ConnectionState.Open Then
                    connectionMainMysql.Close()
                End If
                connectionMainMysql.Dispose()
            End If

            connectionMainMysql = New MySqlConnection(connectionString)
            connectionMainMysql.Open()

        Catch ex As Exception
            connectionMainMysql.Close()
            ' MessageBox.Show("Gagal koneksi ke database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Public Function selectCommand(ByVal pilihan As Integer, ByVal myQuery As String, Optional ByVal namaKolom As String() = Nothing, Optional ByVal isiKolom As Object() = Nothing, Optional ByVal opt As Integer = 0) As DataSet
        Dim countUlang As Integer = 0
        Dim ds As New DataSet()
        Dim cmd As New MySqlCommand
        Dim dt As New DataTable()
        Try
ulang:
            countUlang += 1
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()
            If opt = 1 Then
                For i As Integer = 0 To namaKolom.Length - 1
                    cmd.Parameters.AddWithValue("@" + namaKolom(i), isiKolom(i))
                Next
            End If
            cmd.CommandText = myQuery
            Console.WriteLine(myQuery)
            Dim dr As MySqlDataReader = cmd.ExecuteReader()
            dt.Load(dr)
            ds.Tables.Add(dt)
            cmd.Connection.Close()

            Return ds

        Catch ex As System.Exception
            ' MessageBox.Show(ex.Message, "warning")
            If countUlang > 3 Then
                MsgBox("Program Terputus Dari Server, Harap hubungi adminstrator", MsgBoxStyle.Critical, "Error")
            Else
                GoTo ulang
            End If

            'lblValid.Text = (ex.Message)
        End Try
        Return New DataSet
    End Function

    Public Function selectReaderDR(ByVal pilihan As Integer,
                               ByVal myQuery As String,
                               Optional ByVal namaKolom As String() = Nothing,
                               Optional ByVal isiKolom As Object() = Nothing,
                               Optional ByVal opt As Integer = 0) As MySqlDataReader

        Dim countUlang As Integer = 0
        Dim cmd As New MySqlCommand()

TryUlang:

        Try
            countUlang += 1

            Dim conn As MySqlConnection = getConnectionMysql(pilihan)
            conn.Close()
            conn.Open()

            cmd.Connection = conn
            cmd.Parameters.Clear()
            cmd.CommandText = myQuery

            If opt = 1 AndAlso namaKolom IsNot Nothing Then
                For i As Integer = 0 To namaKolom.Length - 1
                    cmd.Parameters.AddWithValue("@" & namaKolom(i), isiKolom(i))
                Next
            End If

            Console.WriteLine(myQuery)

            ' CommandBehavior.CloseConnection = koneksi auto close saat reader ditutup
            Dim dr As MySqlDataReader =
                cmd.ExecuteReader(CommandBehavior.CloseConnection)

            Return dr

        Catch ex As Exception
            If countUlang > 3 Then
                MsgBox("Program Terputus Dari Server, Harap hubungi administrator" &
                       vbCrLf & ex.Message,
                       MsgBoxStyle.Critical, "Error")
                Return Nothing
            Else
                GoTo TryUlang
            End If
        End Try

    End Function

    Public Function selectReader(ByVal pilihan As Integer, ByVal myQuery As String, Optional ByVal namaKolom As String() = Nothing, Optional ByVal isiKolom As Object() = Nothing, Optional ByVal opt As Integer = 0) As DataTable

        Dim countUlang As Integer = 0
        Dim dt As New DataTable()
        Dim cmd As New MySqlCommand()

        Try
ulang:
            countUlang += 1

            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()

            cmd.Parameters.Clear()

            If opt = 1 AndAlso namaKolom IsNot Nothing Then
                For i As Integer = 0 To namaKolom.Length - 1
                    cmd.Parameters.AddWithValue("@" & namaKolom(i), isiKolom(i))
                Next
            End If

            cmd.CommandText = myQuery
            Console.WriteLine(myQuery)

            Using dr As MySqlDataReader = cmd.ExecuteReader()
                dt.Load(dr)
            End Using

            cmd.Connection.Close()
            Return dt

        Catch ex As Exception
            If countUlang > 3 Then
                MsgBox("Program Terputus Dari Server, Harap hubungi administrator" &
                       vbCrLf & ex.Message,
                       MsgBoxStyle.Critical, "Error")
            Else
                GoTo ulang
            End If
        End Try

        Return New DataTable()
    End Function
    Public Sub ShowData(ByVal pilihan As Integer, myQuery As String, dgv As Windows.Forms.DataGridView)
        Dim countulang As Integer = 0
        Dim dts As New DataSet()
        Dim dt As New DataTable()
        Dim cmd As New MySqlCommand
        Try

coba:

            countulang += 1
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()
            cmd.CommandText = myQuery
            cmd.Connection.Close()
            Dim dap As MySqlDataAdapter = New MySqlDataAdapter(cmd)
            dap.Fill(dt)
            dts.Tables.Add(dt)
            Dim isiView(0) As Object
            ReDim isiView(dts.Tables(0).Columns.Count - 1)
            dgv.Rows.Clear()

            For i As Integer = 0 To dts.Tables(0).Rows.Count - 1
                For j As Integer = 0 To isiView.Length - 1
                    If dts.Tables(0).Rows(i).Item(j) Is DBNull.Value Then
                        isiView(j) = ""
                    Else
                        isiView(j) = If(IsDBNull(dts.Tables(0).Rows(i).Item(j)), "", dts.Tables(0).Rows(i).Item(j))
                    End If
                Next
                dgv.Rows.Add(isiView)
                dgv.ClearSelection()
            Next
            dgv.ClearSelection()
        Catch ex As Exception
            If countUlang > 3 Then
                MsgBox("Program Terputus Dari Server, Jaringan Bermasalah", MsgBoxStyle.Critical, "Error")
            Else
                GoTo coba
            End If

        End Try



    End Sub

    Public Function scalarCommand(ByVal pilihan As Integer, myQuery As String) As Integer
        Try
            Dim cmd As New MySqlCommand
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()
            cmd.CommandText = myQuery
            Dim result As Object = cmd.ExecuteScalar()
            'Dim conn As MySqlConnection = getConnectionMysql(pilihan)
            'Dim cmd As New MySqlCommand(query, conn)
            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                Return Convert.ToInt32(result)
            Else
                Return 0
            End If

        Catch ex As Exception
            MsgBox("Gagal mengambil data: " & ex.Message, MsgBoxStyle.Critical)
            Return 0
        End Try
    End Function

    Public Function CloseBulanan(Conn As MySqlConnection, vTgl As Date, cPeriodeApa As String) As Boolean
        Dim result As Boolean = False

        Try
            Dim cmd As New MySqlCommand("", Conn)
            cmd.CommandText = "Select Tgl From {cPeriodeApa} Where Aktif=1"
            Dim rd As MySqlDataReader = cmd.ExecuteReader()

            If rd.HasRows Then
                rd.Read()

                If vTgl < Convert.ToDateTime(rd("Tgl")).Date Then

                    result = False
                    MessageBox.Show(
                        "Periode Untuk Tanggal (" & vTgl.ToString("dd-MM-yyyy") & ") Sudah diTutup" & Environment.NewLine &
                        "Perubahan Data Tidak diIzinkan...!!!",
                        "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation
                    )

                Else
                    result = True
                End If

            Else
                result = False
                MessageBox.Show("Periode Stock Belum diAktifkan, Hubungi Administrator...!!!",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End If

            '  GlobalFunction.CloseReader(rd, True)

        Catch ex As Exception
            MessageBox.Show("Error Message (88) : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

        Return result
    End Function
    Public Function tglAwalBulan(dateTime As DateTime) As DateTime
        Return New DateTime(dateTime.Year, dateTime.Month, 1)
    End Function
    Public Function tglAkhirMinggu(dateTime As DateTime) As DateTime
        'Dim firstDayOfTheMonth As New DateTime(dateTime.Year, dateTime.Month, 1)
        'Dim monday As DateTime (dateTime.AddDays((dateTime.DayOfWeek - DayOfWeek.Monday) * -1))
        Dim sunday As DateTime = dateTime.AddDays((DayOfWeek.Saturday - dateTime.DayOfWeek))
        Return sunday
    End Function

    Public Function tglAkhirBulan(dateTime As DateTime) As DateTime
        Dim firstDayOfTheMonth As New DateTime(dateTime.Year, dateTime.Month, 1)
        Return firstDayOfTheMonth.AddMonths(1).AddDays(-1)
    End Function

    Public Function getDataFromXLS(ByVal strFilePath As String) As DataTable
        Dim result As DataTable = Nothing

        Try
            Dim connectionString As String = ""
            connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;" &
                "Data Source=" & strFilePath & ";" &
                "Extended Properties=""Excel 8.0;HDR=YES;"""

            Dim oleDbConnection As New OleDbConnection(connectionString)
            oleDbConnection.Open()

            Dim oleDbCommand As New OleDbCommand("SELECT * FROM [Laporan Kas$]", oleDbConnection)
            Dim oleDbDataAdapter As New OleDbDataAdapter()
            oleDbDataAdapter.SelectCommand = oleDbCommand

            Dim dataTable As New DataTable()
            oleDbDataAdapter.Fill(dataTable)

            oleDbConnection.Close()
            oleDbConnection.Dispose()
            oleDbCommand.Dispose()

            result = dataTable

        Catch ex As Exception
            MessageBox.Show("Error Message (9) : " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Hand)
            result = Nothing
        End Try

        Return result
    End Function

    Public Sub deleteCommand(ByVal pilihan As Integer, ByVal myQuery As String, Optional ByVal namaKolom As String() = Nothing, Optional ByVal isiKolom As Object() = Nothing, Optional ByVal opt As Integer = 0)
        Try
            Dim cmd As New MySqlCommand
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()

            cmd.CommandText = myQuery

            If opt = 1 Then
                For i As Integer = 0 To namaKolom.Length - 1
                    cmd.Parameters.AddWithValue("@" + namaKolom(i), isiKolom(i))
                Next
            End If

            cmd.ExecuteNonQuery()
            Console.WriteLine(myQuery)

            cmd.Connection.Close()
        Catch ex As System.Exception
            MessageBox.Show(ex.Message, "warning")
            'lblValid.Text = (ex.Message)
        End Try
    End Sub

    Public Sub insertCommand2(ByVal pilihan As Integer, ByVal myQuery As String, ByVal namaKolom As String(), ByVal isiKolom As Object())
        Try
            Dim cmd As New MySqlCommand
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()
            Dim query1 As String = ""
            Dim query2 As String = ""
            Dim jlhInsert As Integer = isiKolom.Length / namaKolom.Length
            If jlhInsert = 1 Then
                For i As Integer = 0 To namaKolom.Length - 1
                    If i = 0 Then
                        query1 = query1 + namaKolom(i)
                        query2 = query2 & isiKolom(i)
                    Else
                        query1 = query1 + "," + namaKolom(i)
                        query2 = query2 & "," & isiKolom(i)
                    End If
                Next
                myQuery = myQuery + "(" + query1 + ") Values (" + query2 + ")"
            Else
                Dim cntJlh As Integer = 0
                For i As Integer = 0 To jlhInsert - 1
                    If i = 0 Then
                        query2 = " SELECT "
                    Else
                        query2 = query2 + " UNION ALL Select "
                    End If
                    For j As Integer = 0 To namaKolom.Length - 1
                        If i = 0 Then
                            If j = 0 Then
                                query1 = query1 + namaKolom(j)
                            Else
                                query1 = query1 + "," + namaKolom(j)
                            End If
                        End If
                        If j = 0 Then
                            query2 = query2 & isiKolom(cntJlh)
                        Else
                            query2 = query2 & "," & isiKolom(cntJlh)
                        End If
                        cntJlh += 1
                    Next
                    'query2 = query2 + ")"
                Next
                myQuery = myQuery + "(" + query1 + ") " + query2 + ""

                'Dim cntJlh As Integer = 0
                'For i As Integer = 0 To jlhInsert - 1
                '    For j As Integer = 0 To namaKolom.Length - 1
                '        cmd.Parameters.AddWithValue("@" & namaKolom(j).Replace("[", "").Replace("]", "") & i.ToString, isiKolom(cntJlh))
                '        cntJlh += 1
                '    Next
                '    'Console.WriteLine()
                'Next
            End If
            cmd.CommandText = myQuery
            Console.WriteLine(myQuery)
            cmd.ExecuteNonQuery()

            cmd.Connection.Close()
        Catch ex As System.Exception
            MessageBox.Show(ex.Message, "warning")
            'lblValid.Text = (ex.Message)
        Finally
            Console.WriteLine(myQuery)
        End Try
    End Sub
    Public Sub insertCommand(ByVal pilihan As Integer, ByVal myQuery As String, ByVal namaKolom As String(), ByVal isiKolom As Object())
        Try
            Dim cmd As New MySqlCommand
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()
            Dim query1 As String = ""
            Dim query2 As String = ""
            Dim jlhInsert As Integer = isiKolom.Length / namaKolom.Length
            If jlhInsert = 1 Then
                For i As Integer = 0 To namaKolom.Length - 1
                    If i = 0 Then
                        query1 = query1 + namaKolom(i)
                        query2 = query2 + "@" + namaKolom(i).Replace("[", "").Replace("]", "")
                    Else
                        query1 = query1 + "," + namaKolom(i)
                        query2 = query2 + "," + "@" + namaKolom(i).Replace("[", "").Replace("]", "")
                    End If
                Next
                myQuery = myQuery + "(" + query1 + ") Values (" + query2 + ")"
                For i As Integer = 0 To namaKolom.Length - 1
                    cmd.Parameters.AddWithValue("@" + namaKolom(i).Replace("[", "").Replace("]", ""), isiKolom(i))
                Next
            Else
                For i As Integer = 0 To jlhInsert - 1
                    If i = 0 Then
                        query2 = "("
                    Else
                        query2 = query2 + ",("
                    End If
                    For j As Integer = 0 To namaKolom.Length - 1
                        If i = 0 Then
                            If j = 0 Then
                                query1 = query1 + namaKolom(j)
                            Else
                                query1 = query1 + "," + namaKolom(j)
                            End If
                        End If
                        If j = 0 Then
                            query2 = query2 + "@" + namaKolom(j).Replace("[", "").Replace("]", "") + i.ToString
                        Else
                            query2 = query2 + "," + "@" + namaKolom(j).Replace("[", "").Replace("]", "") + i.ToString
                        End If
                    Next
                    query2 = query2 + ")"
                Next
                myQuery = myQuery + "(" + query1 + ") Values " + query2 + ""
                'Console.WriteLine(myQuery)
                Dim cntJlh As Integer = 0
                For i As Integer = 0 To jlhInsert - 1
                    For j As Integer = 0 To namaKolom.Length - 1
                        cmd.Parameters.AddWithValue("@" & namaKolom(j).Replace("[", "").Replace("]", "") & i.ToString, isiKolom(cntJlh))
                        'Console.WriteLine("@" & namaKolom(j).Replace("[", "").Replace("]", "") & i.ToString & " = " & isiKolom(cntJlh).ToString)
                        cntJlh += 1
                    Next
                    'Console.WriteLine()
                Next
            End If
            cmd.CommandText = myQuery
            Console.WriteLine(myQuery)
            cmd.ExecuteNonQuery()

            cmd.Connection.Close()
        Catch ex As System.Exception
            MessageBox.Show(ex.Message, "warning")
            'lblValid.Text = (ex.Message)
        End Try
    End Sub
    Public Sub updateCommand(ByVal pilihan As Integer, ByVal myQuery As String, ByVal namaKolom As String(), ByVal isiKolom As Object(), ByVal kondisiWhere As String, Optional ByVal namaKolom2 As String() = Nothing, Optional ByVal isiKolom2 As Object() = Nothing, Optional ByVal opt As Integer = 0)
        Try
            Dim cmd As New MySqlCommand
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()
            If opt = 2 Then
                For j As Integer = 0 To namaKolom2.Length - 1
                    cmd.Parameters.AddWithValue("@" + namaKolom2(j).Replace("[", "").Replace("]", ""), isiKolom2(j))
                Next
            Else
                For i As Integer = 0 To namaKolom.Length - 1
                    If i = 0 Then
                        myQuery = myQuery + namaKolom(i) + "= @" + namaKolom(i).Replace("[", "").Replace("]", "")
                    Else
                        myQuery = myQuery + "," + namaKolom(i) + "= @" + namaKolom(i).Replace("[", "").Replace("]", "")
                    End If
                    cmd.Parameters.AddWithValue("@" + namaKolom(i).Replace("[", "").Replace("]", ""), isiKolom(i))
                Next
                If opt = 1 Then
                    For j As Integer = 0 To namaKolom2.Length - 1
                        cmd.Parameters.AddWithValue("@" + namaKolom2(j).Replace("[", "").Replace("]", ""), isiKolom2(j))
                    Next
                End If

            End If
            cmd.CommandText = myQuery + " " + kondisiWhere
            Console.WriteLine(cmd.CommandText)
            cmd.ExecuteNonQuery()

            cmd.Connection.Close()
        Catch ex As System.Exception
            MessageBox.Show(ex.Message, "warning")
            'lblValid.Text = (ex.Message)
        End Try
    End Sub

    Public Sub update(ByVal pilihan As Integer, ByVal myQuery As String, Optional ByVal namaKolom As String() = Nothing, Optional ByVal isiKolom As Object() = Nothing, Optional ByVal opt As Integer = 0)
        Try
            Dim cmd As New MySqlCommand
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()

            cmd.CommandText = myQuery

            If opt = 1 Then
                For i As Integer = 0 To namaKolom.Length - 1
                    cmd.Parameters.AddWithValue("@" + namaKolom(i), isiKolom(i))
                Next
            End If
            cmd.ExecuteNonQuery()
            Console.WriteLine(myQuery)

            cmd.Connection.Close()
        Catch ex As System.Exception
            MessageBox.Show(ex.Message, "warning")
            'lblValid.Text = (ex.Message)
        End Try
    End Sub

    Public Function NextDayOfMonth(dTgl As DateTime, iDay As Integer) As DateTime
        Dim num As Integer = dTgl.Month
        Dim num2 As Integer = dTgl.Year

        If num < 12 Then
            num += 1
        Else
            num = 1
            num2 += 1
        End If

        If num2 Mod 4 = 0 Then
            If iDay >= 30 AndAlso num = 2 Then
                iDay = 29
            ElseIf num = 4 OrElse num = 6 OrElse num = 9 OrElse num = 11 Then
                If iDay > 30 Then
                    iDay = 30
                End If
            End If
        ElseIf iDay >= 29 AndAlso num = 2 Then
            iDay = 28
        ElseIf num = 4 OrElse num = 6 OrElse num = 9 OrElse num = 11 Then
            If iDay > 30 Then
                iDay = 30
            End If
        End If

        Return Convert.ToDateTime(num.ToString() & "/" & iDay.ToString() & "/" & num2.ToString())
    End Function

    Public Sub isiComboBox(cmbCombo As ComboBox, myQuery As String, pilihan As Integer)
        Dim countUlang As Integer = 0
        Try

ulang:

            countUlang += 1
            cmbCombo.Items.Clear()
            Dim cmd As New MySqlCommand
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()
            cmd.CommandText = myQuery
            Dim mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()

            If mySqlDataReader.HasRows Then
                While mySqlDataReader.Read()
                    cmbCombo.Items.Add(mySqlDataReader(0).ToString())
                End While
            End If

            mySqlDataReader.Close()
            mySqlDataReader.Dispose()

        Catch ex As Exception
            If countUlang > 3 Then
                MsgBox("Program Terputus Dari Server, Jaringan Bermasalah", MsgBoxStyle.Critical, "Error")
            Else
                GoTo ulang
            End If
            '  MessageBox.Show("Error (88) : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try
    End Sub

    Public Function ReturnComboBoxValue(myQuery As String, pilihan As Integer) As String

        Dim countUlang As Integer = 0
        Try

ulang:

            countUlang += 1

            Dim cmd As New MySqlCommand
            cmd.Connection = getConnectionMysql(pilihan)
            cmd.Connection.Close()
            cmd.Connection.Open()
            cmd.CommandText = myQuery
            Dim mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()

            If mySqlDataReader.HasRows Then
                While mySqlDataReader.Read()
                    Dim hasil As String = mySqlDataReader(0).ToString()
                    mySqlDataReader.Close()   ' <-- WAJIB
                    Return hasil

                End While
            End If
            mySqlDataReader.Close()
        Catch ex As Exception
            If countUlang > 3 Then
                MsgBox("Program Terputus Dari Server, Jaringan Bermasalah", MsgBoxStyle.Critical, "Error")
            Else
                GoTo ulang
            End If
        End Try

        Return ""
    End Function
    'Public Function cal_Saldo(Pilihan As Integer, cTgl As Date, cTgl1 As Date, cAccCode As String, cAccDBCR As String, cDepartemen1 As String, cDepartemen2 As String, Optional ByVal cSql As String = "") As Decimal
    '    Dim result As Decimal = 0
    '    If cTgl = Date.MinValue OrElse cTgl1 = Date.MinValue Then Return 0
    '    Dim myQuery As String = "Select IFNULL(Sum(gl_journaldetail.Debet),0) As Debet, " &
    '            "IFNULL(Sum(gl_journaldetail.Kredit),0) As Kredit " &
    '            "From gl_journal " &
    '            "Left Join gl_journaldetail On gl_journal.Ref = gl_journaldetail.Ref " &
    '            "Where gl_journal.Tgl Between '" & cTgl.Date.ToString("yyyy/MM/dd") & "' AND'" & cTgl1.Date.ToString("yyyy/MM/dd") & "' " &
    '            "And gl_journaldetail.Departemen >= '" & cDepartemen1 & "' " &
    '            "And gl_journaldetail.Departemen <= '" & cDepartemen2 & "' " &
    '            "And gl_journaldetail.AccCode = '" & cAccCode & "' " & cSql
    '    Dim cmd As New MySqlCommand
    '    cmd.Connection = getConnectionMysql(Pilihan)
    '    cmd.Connection.Close()
    '    cmd.Connection.Open()
    '    cmd.CommandText = myQuery
    '    Dim num As Decimal = 0
    '    Dim mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()

    '    If mySqlDataReader.HasRows Then
    '        If mySqlDataReader.Read() Then
    '        If cAccDBCR = "Debet" Then
    '            num = Convert.ToDecimal(mySqlDataReader("Debet")) - Convert.ToDecimal(mySqlDataReader("Kredit"))
    '        Else
    '            num = Convert.ToDecimal(mySqlDataReader("Kredit")) - Convert.ToDecimal(mySqlDataReader("Debet"))
    '        End If
    '            If cSql <> "" Then
    '                Dim debugSql As String = cmd.CommandText

    '                For Each p As MySqlParameter In cmd.Parameters
    '                    Dim value As String

    '                    If TypeOf p.Value Is Date OrElse TypeOf p.Value Is DateTime Then
    '                        value = "'" & CDate(p.Value).ToString("yyyy-MM-dd HH:mm:ss") & "'"
    '                    ElseIf TypeOf p.Value Is String Then
    '                        value = "'" & p.Value.ToString().Replace("'", "''") & "'"
    '                    Else
    '                        value = p.Value.ToString()
    '                    End If
    '                    debugSql = debugSql.Replace(p.ParameterName, value)
    '                Next
    '                Console.WriteLine(debugSql)
    '            End If
    '        End If
    '        result = num

    '    End If

    '    Return result
    'End Function


    Public Function cal_Saldo(Pilihan As Integer, cTgl As Date, cTgl1 As Date, cAccCode As String, cAccDBCR As String, cDepartemen1 As String, cDepartemen2 As String, Optional ByVal cSql As String = "") As Decimal
        Dim result As Decimal = 0
        Dim conn As MySqlConnection = getConnectionMysql(Pilihan)

        If conn Is Nothing Then Return 0
        If conn.State <> ConnectionState.Open Then conn.Open()
        If cTgl = Date.MinValue OrElse cTgl1 = Date.MinValue Then Return 0

        Dim num As Decimal = 0
        Using cmd As New MySqlCommand()
            cmd.Connection = conn
            cmd.Parameters.Clear()
            cmd.CommandText =
                "Select IFNULL(Sum(gl_journaldetail.Debet),0) As Debet, " &
                "IFNULL(Sum(gl_journaldetail.Kredit),0) As Kredit " &
                "From gl_journal " &
                "Left Join gl_journaldetail On gl_journal.Ref = gl_journaldetail.Ref " &
                "Where gl_journal.Tgl >= @Tgl1 " &
                "And gl_journal.Tgl < @Tgl2 " &
                "And gl_journaldetail.Departemen >= @Dept1 " &
                "And gl_journaldetail.Departemen <= @Dept2 " &
                "And gl_journaldetail.AccCode = @AccCode " & cSql


            cmd.Parameters.Add("@Tgl1", MySqlDbType.Date).Value = cTgl.ToString("yyyy/MM/dd")
            cmd.Parameters.Add("@Tgl2", MySqlDbType.Date).Value = cTgl1.Date.AddDays(1).ToString("yyyy/MM/dd")
            cmd.Parameters.AddWithValue("@Dept1", cDepartemen1)
            cmd.Parameters.AddWithValue("@Dept2", cDepartemen2)
            cmd.Parameters.AddWithValue("@AccCode", cAccCode)


            Using rdr As MySqlDataReader = cmd.ExecuteReader()
                If rdr.Read() Then
                    If cAccDBCR = "Debet" Then
                        num = Convert.ToDecimal(rdr("Debet")) - Convert.ToDecimal(rdr("Kredit"))
                    Else
                        num = Convert.ToDecimal(rdr("Kredit")) - Convert.ToDecimal(rdr("Debet"))
                    End If

                End If


                result = num

            End Using
        End Using

        Return result
    End Function

    Public Function loginAccount(ByVal pilihan As Integer, ByVal userName As String, ByVal passWord As String) As Boolean
        Dim dsSet As New DataSet()
        'load the List one time to be used thru out the intire application
        Try

            Using conn As MySqlConnection = clsKoneksi.getConnectionMysql(pilihan)

                conn.Open()

                Using cmd As New MySqlCommand("select * from pegawai where Username=@username", conn)
                    cmd.Parameters.AddWithValue("@username", userName)

                    Dim dap As New MySqlDataAdapter(cmd)
                    dap.Fill(dsSet)

                    Dim userText As String = clsKoneksi.Encrypt(userName)
                    Dim text As String = clsKoneksi.Encrypt(passWord)
                    Console.WriteLine(text)
                    If dsSet.Tables(0).Rows.Count > 0 Then
                        If text <> dsSet.Tables(0).Rows(0).Item("Password") Then
                            Return False
                        Else
                            cUserName = dsSet.Tables(0).Rows(0).Item("Username")
                            cJabatan = dsSet.Tables(0).Rows(0).Item("jabatan")

                            If cJabatan <> "Super Admin" Then
                                frmHome.menuPegawai.Visible = False
                            Else
                                frmHome.menuPegawai.Visible = True
                            End If

                            CurrentUsername = cUserName
                            frmHome.StatusStripUser.Text = cUserName
                            'CurrentGudang = dsSet.Tables(0).Rows(0).Item("Gudang")

                            'If userText = text Then
                            '    frmGantiPassword.status = "true"
                            '    frmGantiPassword.ShowDialog()
                            'End If

                            Return True
                        End If
                    Else
                        Return False
                    End If

                End Using

                conn.Close()

            End Using
            'Using cmd As New MySqlCommand("select * from pegawai where Username=@username", getConnectionMysql(pilihan))
            '    cmd.Parameters.AddWithValue("@username", userName)
            '    cmd.Connection.Close()
            '    cmd.Connection.Open()
            '    Dim dap As MySqlDataAdapter = New MySqlDataAdapter(cmd)
            '    dap.Fill(dsSet)
            '    cmd.Connection.Close()
            '    Dim userText As String = clsKoneksi.Encrypt(userName)
            '    Dim text As String = clsKoneksi.Encrypt(passWord)
            '    Console.WriteLine(text)
            '    If dsSet.Tables(0).Rows.Count > 0 Then
            '        If text <> dsSet.Tables(0).Rows(0).Item("Password") Then
            '            Return False
            '        Else
            '            cUserName = dsSet.Tables(0).Rows(0).Item("Username")
            '            cJabatan = dsSet.Tables(0).Rows(0).Item("jabatan")

            '            If cJabatan <> "Super Admin" Then
            '                frmHome.menuPegawai.Visible = False
            '            Else
            '                frmHome.menuPegawai.Visible = True
            '            End If

            '            CurrentUsername = cUserName
            '            frmHome.StatusStripUser.Text = cUserName
            '            'CurrentGudang = dsSet.Tables(0).Rows(0).Item("Gudang")

            '            'If userText = text Then
            '            '    frmGantiPassword.status = "true"
            '            '    frmGantiPassword.ShowDialog()
            '            'End If

            '            Return True
            '        End If
            '    Else
            '        Return False
            '    End If
            'End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "warning")
            Return False
        End Try
        Return False
    End Function

    Public Function Encrypt(cPlainText As String) As String
        'Return HashPasswordForStoringInConfigFile(cPlainText.Trim(), "MD5")

        If String.IsNullOrEmpty(cPlainText) Then
            Return String.Empty
        End If

        ' Konversi teks ke byte array
        Dim bytes As Byte() = Encoding.UTF8.GetBytes(cPlainText)

        ' Buat objek MD5
        Using md5 As MD5 = md5.Create()
            Dim hashBytes As Byte() = md5.ComputeHash(bytes)

            ' Konversi hash ke string hex
            Dim sb As New StringBuilder()
            For Each b As Byte In hashBytes
                sb.Append(b.ToString("x2")) ' Format hex 2 digit
            Next

            Return sb.ToString()
        End Using
    End Function

    Public Function md5(sPassword As String) As String
        Dim x As New System.Security.Cryptography.MD5CryptoServiceProvider()
        Dim bs As Byte() = System.Text.Encoding.UTF8.GetBytes(sPassword)
        bs = x.ComputeHash(bs)
        Dim s As New System.Text.StringBuilder()
        For Each b As Byte In bs
            s.Append(b.ToString("x2").ToLower())
        Next
        Return s.ToString()
    End Function
End Module



