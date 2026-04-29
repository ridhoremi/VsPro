Imports MySql.Data.MySqlClient

Public Class frmGl_neraca
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        ControlPaint.DrawBorder(e.Graphics, Panel1.ClientRectangle, Color.LemonChiffon, ButtonBorderStyle.Solid)
    End Sub
    Public Property FormPemanggil As Form
    Private MouseIsDown As Boolean = False
    Private MouseIsDownLoc As Point = Nothing


    Private Sub Panel1_MouseMove(sender As Object, e As MouseEventArgs) Handles Panel2.MouseMove, Panel1.MouseMove

        If e.Button = MouseButtons.Left Then
            If MouseIsDown = False Then
                MouseIsDown = True
                MouseIsDownLoc = New Point(e.X, e.Y)
            End If

            Me.Location = New Point(Me.Location.X + e.X - MouseIsDownLoc.X, Me.Location.Y + e.Y - MouseIsDownLoc.Y)
        End If
    End Sub
    Private Sub Panel1_MouseUp(sender As Object, e As MouseEventArgs) Handles Panel2.MouseUp, Panel1.MouseUp
        MouseIsDown = False
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub


    Private Sub frmGl_neraca_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True

        clsKoneksi.isiComboBox(Me.cmbDepartemen1, "Select Departemen From gl_departemen Order By Departemen", 1)
        clsKoneksi.isiComboBox(Me.cmbDepartemen2, "Select Departemen From gl_departemen Order By Departemen", 1)
        query = "Select Tgl,Tgl1 From gl_periode Where Aktif=1"
        Dim tds As DataSet = clsKoneksi.selectCommand(1, query)
        If tds.Tables(0).Rows.Count > 0 Then

            txtTgl1.Value = CDate(tds.Tables(0).Rows(0).Item("Tgl"))
            txtTgl2.Value = CDate(tds.Tables(0).Rows(0).Item("Tgl1"))
        Else
            MessageBox.Show("Periode Akuntansi Belum diAktifkan, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click


        Dim cTgl As String = txtTgl1.Value.Date.ToString("yyyy-MM-dd")
        Dim cTgl2 As String = txtTgl2.Value.Date.ToString("yyyy-MM-dd")
        Dim cPeriode As String = "Periode " &
                            cTgl &
                             " S/d " &
                            cTgl2

        Dim arg As String = " SLD" & Me.txtTgl1.Value.Date.ToString("dd-MM-yyyy")
        Dim arg2 As String = " TTP%"
        Dim array(3) As String

        Dim text As String = If(Me.cmbDepartemen1.Text.Trim() = "", "0", Me.cmbDepartemen1.Text.Trim())
        Dim text2 As String =
            If(Me.cmbDepartemen2.Text.Trim() = "",
               If(text = "0", "Z", text),
               Me.cmbDepartemen2.Text.Trim())
        Dim text3 As String = ""
        Dim flag As Boolean = False
        Dim text4 As String = ""
        Dim text5 As String = Me.cmbOrder.Text.Trim()

        If text5 IsNot Nothing Then
            If text5 = "TYPE PERKIRAAN" Then
                text4 = " Order By CoaType "
            ElseIf text5 = "URUTAN (0-9)" Then
                text4 = " Order By AccNum "
            End If
        End If

        If rbAsc.Checked Then
            text4 &= " Asc "
        ElseIf rbDesc.Checked Then
            text4 &= " Desc "
        End If

        Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
        Dim cmd As New MySqlCommand()
        cmd.Connection = conn

        If conn.State <> ConnectionState.Open Then
            conn.Open()
        End If


        Me.Cursor = Cursors.WaitCursor
        Dim ds_global As New ds_global
        Dim dataTable As New DataTable
        Dim dataTable2 As New DataTable
        Dim dataTable3 As New DataTable

        cmd.CommandText =
            String.Format("Select Departemen From gl_departemen Where Departemen >= '{0}' And Departemen <= '{1}' Order By Departemen",
                          text, text2)
        Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
            dataTable.Load(mySqlDataReader)
        End Using


        If dataTable.Rows.Count > 2 Then
            flag = True
            array(0) = text
            array(1) = text2
            array(2) = ""
            array(3) = ""
            text3 = Convert.ToString(dataTable.Rows(0)("Departemen")).Trim() &
                    " s/d " &
                    Convert.ToString(dataTable.Rows(dataTable.Rows.Count - 1)("Departemen")).Trim()
        Else
            Dim num As Integer = 0
            For Each dataRow As DataRow In dataTable.Rows
                If num = 0 Then
                    array(0) = Convert.ToString(dataRow("Departemen")).Trim()
                    array(1) = Convert.ToString(dataRow("Departemen")).Trim()
                End If
                If num = 1 Then
                    array(2) = Convert.ToString(dataRow("Departemen")).Trim()
                    array(3) = Convert.ToString(dataRow("Departemen")).Trim()
                End If
                num += 1
            Next
            text3 = array(0) & " s/d " & array(2)
        End If



        Dim text6 As String = ""
        Dim num2 As Decimal = 0D
        Dim num3 As Decimal = 0D
        Dim num4 As Decimal = 0D
        Dim num5 As Decimal = 0D
        Dim num6 As Decimal = 0D
        Dim num7 As Decimal = 0D
        Dim num8 As Decimal = 0D
        Dim num9 As Decimal = 0D

        Dim num10 As Decimal = 0D
        Dim num11 As Decimal = 0D
        Dim num12 As Decimal = 0D
        Dim num13 As Decimal = 0D
        Dim num14 As Decimal = 0D
        Dim num15 As Decimal = 0D
        Dim num16 As Decimal = 0D
        Dim num17 As Decimal = 0D

        Dim num18 As Decimal = 0D
        Dim num19 As Decimal = 0D
        Dim num20 As Decimal = 0D
        Dim num21 As Decimal = 0D
        Dim num22 As Decimal = 0D
        Dim num23 As Decimal = 0D
        Dim num24 As Decimal = 0D
        Dim num25 As Decimal = 0D

        Dim num26 As Decimal = 0D
        Dim num27 As Decimal = 0D
        Dim num28 As Decimal = 0D
        Dim d As Decimal = 0D
        Dim d2 As Decimal = 0D

        Dim flag2 As Boolean = False
        Dim num29 As Integer = 0
        Dim text7 As String = "Debet"
        Dim dt As New DataTable("gl_Neraca")
        dt.Columns.Add("AccName", GetType(String))
        dt.Columns.Add("AktivaPassiva", GetType(String))
        With dt.Columns
            .Add("d1Before", GetType(Decimal))
            .Add("d1Now", GetType(Decimal))
            .Add("d1Saldo", GetType(Decimal))

            .Add("d2Before", GetType(Decimal))
            .Add("d2Now", GetType(Decimal))
            .Add("d2Saldo", GetType(Decimal))

            .Add("d3Before", GetType(Decimal))
            .Add("d3Now", GetType(Decimal))
            .Add("d3Saldo", GetType(Decimal))
        End With

        For i As Integer = 0 To 1
            dt.Rows.Add()
            dt(num29)("AccName") = If(text7 = "Debet", " AKTIVA", " PASSIVA")
            dt(num29)("AktivaPassiva") = If(text7 = "Debet", "AKTIVA", "PASSIVA")
            num29 += 1

            cmd.CommandText =
                String.Format("Select CoaType,AccDbCr From gl_coatype Where Alokasi = 'Neraca' And AccDbCr = '{0}' And CoaType In (Select Distinct Coatype From gl_coa) " & text4,
                              text7)
            dataTable2.Clear()
            Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
                dataTable2.Load(mySqlDataReader)
            End Using



            For Each dataRow2 As DataRow In dataTable2.Rows
                text6 = Convert.ToString(dataRow2("CoaType")).Trim().ToUpper()

                dt.Rows.Add()
                dt(num29)("AccName") = "    " & text6
                dt(num29)("AktivaPassiva") = If(text7 = "Debet", "AKTIVA", "PASSIVA")
                num29 += 1

                cmd.CommandText =
                    String.Format("Select AccCode,AccName,AccDbCr From gl_coa Where gl_coa.CoaType = '{0}' And SubAcc = '' Order By AccCode",
                                  text6)

                dataTable3.Clear()
                Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
                    dataTable3.Load(mySqlDataReader)
                End Using


                For Each dataRow3 As DataRow In dataTable3.Rows
                    Dim text8 As String = Convert.ToString(dataRow3("AccCode")).Trim()
                    Dim cAccDBCR As String = Convert.ToString(dataRow3("AccDbCr")).Trim()

                    Dim num30 As Decimal = Me.cal_Saldo(1, cTgl, cTgl2, text8, cAccDBCR, array(0), array(1),
                                        String.Format("And j.Ref = '{0}'", arg))

                    Dim num31 As Decimal = Me.cal_Saldo(1, cTgl, cTgl2, text8, cAccDBCR, array(0), array(1),
                                        String.Format("And j.Ref <> '{0}' And j.Ref Not Like '{1}'", arg, arg2))

                    Dim num32 As Decimal = Me.cal_Saldo(1, cTgl, cTgl2, text8, cAccDBCR, array(2), array(3),
                                        String.Format("And j.Ref = '{0}'", arg))

                    Dim num33 As Decimal = Me.cal_Saldo(1, cTgl, cTgl2, text8, cAccDBCR, array(2), array(3),
                                        String.Format("And j.Ref <> '{0}' And gl_journal.Ref Not Like '{1}'", arg, arg2))

                    If num30 <> 0D OrElse num31 <> 0D OrElse num32 <> 0D OrElse num33 <> 0D Then
                        flag2 = True

                        dt.Rows.Add()
                        dt(num29)("AccName") = "       " & Convert.ToString(dataRow3("AccName")).Trim()
                        dt(num29)("AktivaPassiva") = If(text7 = "Debet", "AKTIVA", "PASSIVA")

                        dt(num29)("d1Before") = If(num30 = 0D, DBNull.Value, String.Format("{0:N2}", num30))
                        dt(num29)("d1Now") = If(num31 = 0D, DBNull.Value, String.Format("{0:N2}", num31))
                        dt(num29)("d1Saldo") = If(num30 + num31 = 0D, DBNull.Value, String.Format("{0:N2}", num30 + num31))

                        dt(num29)("d2Before") = If(num32 = 0D, DBNull.Value, String.Format("{0:N2}", num32))
                        dt(num29)("d2Now") = If(num33 = 0D, DBNull.Value, String.Format("{0:N2}", num33))
                        dt(num29)("d2Saldo") = If(num32 + num33 = 0D, DBNull.Value, String.Format("{0:N2}", num32 + num33))

                        Dim num34 As Decimal = num30 + num32
                        Dim num35 As Decimal = num31 + num33

                        dt(num29)("d3Before") = If(num34 = 0D, DBNull.Value, String.Format("{0:N2}", num34))
                        dt(num29)("d3Now") = If(num35 = 0D, DBNull.Value, String.Format("{0:N2}", num35))
                        dt(num29)("d3Saldo") = If(num34 + num35 = 0D, DBNull.Value, String.Format("{0:N2}", num34 + num35))

                        num29 += 1

                        num20 += num30
                        num21 += num31
                        num22 += num30 + num31
                        num23 += num32
                        num24 += num33
                        num25 += num32 + num33
                        num26 += num30 + num32
                        num27 += num31 + num33
                        num28 += num30 + num32 + num31 + num33

                        If text7 = "Debet" Then
                            num2 += num30
                            num4 += num31
                            num6 += num30 + num31
                            num8 += num32
                            num10 += num33
                            num12 += num32 + num33
                            num14 += num34
                            num16 += num35
                            num18 += num34 + num35
                        Else
                            num3 += num30
                            num5 += num31
                            num7 += num30 + num31
                            num9 += num32
                            num11 += num33
                            num13 += num32 + num33
                            num15 += num34
                            num17 += num35
                            num19 += num34 + num35
                        End If

                    End If

                Next

                If flag2 Then
                    dt.Rows.Add()
                    dt(num29)("AccName") = "    TOTAL " & text6
                    dt(num29)("AktivaPassiva") = If(text7 = "Debet", "AKTIVA", "PASSIVA")

                    If num20 <> 0D Then dt(num29)("d1Before") = String.Format("{0:N2}", num20)
                    If num21 <> 0D Then dt(num29)("d1Now") = String.Format("{0:N2}", num21)
                    If num22 <> 0D Then dt(num29)("d1Saldo") = String.Format("{0:N2}", num22)
                    If num23 <> 0D Then dt(num29)("d2Before") = String.Format("{0:N2}", num23)
                    If num24 <> 0D Then dt(num29)("d2Now") = String.Format("{0:N2}", num24)
                    If num25 <> 0D Then dt(num29)("d2Saldo") = String.Format("{0:N2}", num25)
                    If num26 <> 0D Then dt(num29)("d3Before") = String.Format("{0:N2}", num26)
                    If num27 <> 0D Then dt(num29)("d3Now") = String.Format("{0:N2}", num27)
                    If num28 <> 0D Then dt(num29)("d3Saldo") = String.Format("{0:N2}", num28)

                    num29 += 1

                    num20 = 0D : num21 = 0D : num22 = 0D
                    num23 = 0D : num24 = 0D : num25 = 0D
                    num26 = 0D : num27 = 0D : num28 = 0D
                Else
                    num29 -= 1
                    dt.Rows(num29).Delete()
                End If

                flag2 = False
            Next


            dt.Rows.Add()
            dt(num29)("AccName") = If(text7 = "Debet", " TOTAL AKTIVA", "TOTAL PASSIVA")

            dt(num29)("AktivaPassiva") = If(text7 = "Debet", "AKTIVA", "PASSIVA")

            If num2 <> 0D OrElse num3 <> 0D Then
                dt(num29)("d1Before") = If(text7 = "Debet", String.Format("{0:N2}", num2), String.Format("{0:N2}", num3))
            End If

            If num4 <> 0D OrElse num5 <> 0D Then
                dt(num29)("d1Now") =
                    If(text7 = "Debet",
                       String.Format("{0:N2}", num4),
                       String.Format("{0:N2}", num5))
            End If

            If num6 <> 0D OrElse num7 <> 0D Then
                dt(num29)("d1Saldo") =
                    If(text7 = "Debet",
                       String.Format("{0:N2}", num6),
                       String.Format("{0:N2}", num7))
            End If

            If num8 <> 0D OrElse num9 <> 0D Then
                dt(num29)("d2Before") =
                    If(text7 = "Debet",
                       String.Format("{0:N2}", num8),
                       String.Format("{0:N2}", num9))
            End If

            If num10 <> 0D OrElse num11 <> 0D Then
                dt(num29)("d2Now") =
                    If(text7 = "Debet",
                       String.Format("{0:N2}", num10),
                       String.Format("{0:N2}", num11))
            End If

            If num12 <> 0D OrElse num13 <> 0D Then
                dt(num29)("d2Saldo") =
                    If(text7 = "Debet",
                       String.Format("{0:N2}", num12),
                       String.Format("{0:N2}", num13))
            End If

            If num14 <> 0D OrElse num15 <> 0D Then
                dt(num29)("d3Before") =
                    If(text7 = "Debet",
                       String.Format("{0:N2}", num14),
                       String.Format("{0:N2}", num15))
            End If

            If num16 <> 0D OrElse num17 <> 0D Then
                dt(num29)("d3Now") =
                    If(text7 = "Debet",
                       String.Format("{0:N2}", num16),
                       String.Format("{0:N2}", num17))
            End If

            If num18 <> 0D OrElse num19 <> 0D Then
                dt(num29)("d3Saldo") =
                    If(text7 = "Debet",
                       String.Format("{0:N2}", num18),
                       String.Format("{0:N2}", num19))
            End If

            If text7 = "Kredit" Then
                d2 = num19
            Else
                d = num18
            End If

            num2 = 0D
            num4 = 0D
            num6 = 0D
            num8 = 0D
            num10 = 0D
            num12 = 0D
            num14 = 0D
            num16 = 0D
            num18 = 0D

            num3 = 0D
            num5 = 0D
            num7 = 0D
            num9 = 0D
            num11 = 0D
            num13 = 0D
            num14 = 0D
            num17 = 0D
            num19 = 0D

            text7 = "Kredit"
            num29 += 1
        Next
        dt.AcceptChanges()





        If d <> d2 Then
            MessageBox.Show("Saldo Aktiva & Passiva Selisih : " &
                            String.Format("{0:N2}", d - d2) &
                            " ,Crosscek Selisih...!!!",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If


        Cursor = Cursors.Default


        If dt.Rows.Count > 0 Then

            Dim tampilLaporan As New prt_glNeraca2
            Dim ds As New DataSet()
            ds.Tables.Add(dt)


            Dim BulanSebelumnya As String = Format(txtTgl1.Value.AddDays(-1), "MMMM").ToUpper() & " " & txtTgl1.Value.AddDays(-1).Year.ToString().Substring(2, 2)
            Dim BulanSelanjutnya As String = Format(txtTgl1.Value, "MMMM").ToUpper() & " " & txtTgl1.Value.Year.ToString().Substring(2, 2)
            tampilLaporan.Database.Tables("gl_Neraca2").SetDataSource(ds.Tables(0))
            tampilLaporan.SetParameterValue("pTitle", "DEPARTMENT (" & text & ") s/d (" & text2 & ")")
            tampilLaporan.SetParameterValue("pPeriode", cPeriode)
            tampilLaporan.SetParameterValue("pBulanSebelum", BulanSebelumnya)
            tampilLaporan.SetParameterValue("pBulanIni", "BULAN INI")
            tampilLaporan.SetParameterValue("pBulanBerikut", BulanSelanjutnya)
            tampilLaporan.SetParameterValue("pDepartement1", text & " s/d " & text2)

            frmPreviewLaporan.rptView.ReportSource = tampilLaporan

            frmPreviewLaporan.rptView.ShowGroupTreeButton = False
            frmPreviewLaporan.rptView.ShowRefreshButton = False
            frmPreviewLaporan.rptView.Refresh()
            frmPreviewLaporan.StartPosition = FormStartPosition.CenterScreen
            frmPreviewLaporan.WindowState = FormWindowState.Maximized
            frmPreviewLaporan.ShowDialog()

        Else
            MessageBox.Show("Data tidak diTemukan, Proses Print diBatalkan...!!!",
                            "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        End If




    End Sub
    Private cacheSaldo As New Dictionary(Of String, Decimal)

    Private Function cal_Saldo(Pilihan As Integer,
                        cTgl As Date,
                        cTgl1 As Date,
                        cAccCode As String,
                        cAccDBCR As String,
                        cDepartemen1 As String,
                        cDepartemen2 As String,
                        Optional ByVal cSql As String = "") As Decimal

        '========================
        ' 1. KEY CACHE
        '========================
        Dim key As String =
            cAccCode & "|" &
            cAccDBCR & "|" &
            cDepartemen1 & "|" &
            cDepartemen2 & "|" &
            cSql & "|" &
            cTgl.ToString("yyyyMMdd") & "|" &
            cTgl1.ToString("yyyyMMdd")

        If cacheSaldo.ContainsKey(key) Then
            Return cacheSaldo(key)
        End If

        '========================
        ' 2. KONEKSI
        '========================
        Dim result As Decimal = 0D
        Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)

        If conn.State <> ConnectionState.Open Then conn.Open()

        Using cmd As New MySqlCommand()
            cmd.Connection = conn

            If cTgl = Nothing OrElse cTgl1 = Nothing Then
                result = 0D
            Else

                Dim [date] As DateTime = Me.txtTgl1.Value.Date
                Dim num As Decimal = 0D

                '========================
                ' 3. QUERY JOURNAL (OPTIMIZED)
                '========================
                cmd.CommandText =
                    "SELECT IFNULL(SUM(d.Debet),0) AS Debet, IFNULL(SUM(d.Kredit),0) AS Kredit FROM gl_journal j  INNER JOIN gl_journaldetail d ON j.Ref = d.Ref WHERE j.Tgl BETWEEN @tgl1 AND @tgl2 AND d.Departemen BETWEEN @dep1 AND @dep2 " & _
                    "AND (d.AccCode = @acc  OR d.AccCode IN (SELECT AccCode FROM gl_coa WHERE SubAcc = @acc))" & cSql

                cmd.Parameters.Clear()
                cmd.Parameters.AddWithValue("@tgl1", cTgl.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@tgl2", cTgl1.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@dep1", cDepartemen1)
                cmd.Parameters.AddWithValue("@dep2", cDepartemen2)
                cmd.Parameters.AddWithValue("@acc", cAccCode)

                Using rd As MySqlDataReader = cmd.ExecuteReader()
                    If rd.Read() Then
                        If cAccDBCR = "Debet" Then
                            num = Convert.ToDecimal(rd("Debet")) - Convert.ToDecimal(rd("Kredit"))
                        Else
                            num = Convert.ToDecimal(rd("Kredit")) - Convert.ToDecimal(rd("Debet"))
                        End If
                    End If
                End Using

                '========================
                ' 4. LABA RUGI (JIKA PERLU)
                '========================
                If cSql.StartsWith("And gl_journal.Ref <>") Then

                    cmd.CommandText =
                        "SELECT IFNULL(SUM(LabaRugi),0) AS LabaRugi FROM gl_periodedetail WHERE Periode IN(SELECT Periode FROM gl_periode WHERE Tgl = @tgl) AND AccLR = @acc AND Departemen BETWEEN @dep1 AND @dep2"

                    cmd.Parameters.Clear()
                    cmd.Parameters.AddWithValue("@tgl", cTgl.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@acc", cAccCode)
                    cmd.Parameters.AddWithValue("@dep1", cDepartemen1)
                    cmd.Parameters.AddWithValue("@dep2", cDepartemen2)

                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            num += Convert.ToDecimal(rd("LabaRugi"))
                        End If
                    End Using
                End If

                If cSql.StartsWith("And gl_journal.Ref =") AndAlso Me.txtTgl1.Value.Month <> 1 Then

                    cmd.CommandText =
                        "SELECT IFNULL(SUM(LabaRugi),0) AS LabaRugi FROM gl_periodedetail WHERE Periode IN (SELECT Periode FROM gl_periode WHERE Tgl < @tgl AND YEAR(Tgl) = @tahun) AND AccLR = @acc AND Departemen BETWEEN @dep1 AND @dep2"
                    cmd.Parameters.Clear()
                    cmd.Parameters.AddWithValue("@tgl", cTgl.ToString("yyyy-MM-dd"))
                    cmd.Parameters.AddWithValue("@tahun", [date].Year)
                    cmd.Parameters.AddWithValue("@acc", cAccCode)
                    cmd.Parameters.AddWithValue("@dep1", cDepartemen1)
                    cmd.Parameters.AddWithValue("@dep2", cDepartemen2)

                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            num += Convert.ToDecimal(rd("LabaRugi"))
                        End If
                    End Using
                End If

                result = num
            End If
        End Using

        '========================
        ' 5. SIMPAN KE CACHE
        '========================
        cacheSaldo(key) = result

        Return result

    End Function


    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click

    End Sub
End Class