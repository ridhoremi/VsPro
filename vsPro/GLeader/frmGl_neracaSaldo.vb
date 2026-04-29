Imports MySql.Data.MySqlClient

Public Class frmGl_neracaSaldo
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
    Private Sub frmGl_neracaSaldo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Function cal_Saldo(Pilihan As Integer, cTgl As Date, cTgl1 As Date, cAccCode As String, cAccDBCR As String, cDepartemen1 As String, cDepartemen2 As String, Optional ByVal cSql As String = "") As Decimal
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
                "And gl_journal.Ref Not Like ' TTP31-12-%' " &
                "And gl_journaldetail.Departemen >= @Dept1 " &
                "And gl_journaldetail.Departemen <= @Dept2 " &
                "And gl_journaldetail.AccCode = @AccCode " & cSql




            cmd.Parameters.Add("@Tgl1", MySqlDbType.Date).Value = cTgl.ToString("yyyy/MM/dd")
            cmd.Parameters.Add("@Tgl2", MySqlDbType.Date).Value = cTgl1.Date.AddDays(1).ToString("yyyy/MM/dd")
            cmd.Parameters.AddWithValue("@Dept1", cDepartemen1)
            cmd.Parameters.AddWithValue("@Dept2", cDepartemen2)
            cmd.Parameters.AddWithValue("@AccCode", cAccCode)


            '' ==== DEBUG QUERY ====
            'Console.WriteLine("SQL:")
            'Console.WriteLine(cmd.CommandText)
            'For Each p As MySqlParameter In cmd.Parameters
            '    Console.WriteLine(p.ParameterName & " = " & p.Value.ToString())
            'Next
            ' =====================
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

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        Dim cTgl As Date = txtTgl1.Value.Date
        Dim cTgl2 As Date = txtTgl2.Value.Date.AddDays(1)

        Dim text2 As String = If(Me.cmbDepartemen1.Text.Trim() = "", "0", Me.cmbDepartemen1.Text.Trim())
        Dim text3 As String = If(Me.cmbDepartemen2.Text.Trim() = "",
                                 If(text2 = "0", "Z", text2),
                                 Me.cmbDepartemen2.Text.Trim())

        Dim cPeriode As String = "Periode " & cTgl.ToString("yyyy-MM-dd") & " S/d " & txtTgl2.Value.ToString("yyyy-MM-dd")

        Dim orderBy As String = " ORDER BY c.AccCode "

        If cmbOrder.Text = "NAMA PERKIRAAN" Then
            orderBy = " ORDER BY c.AccName "
        End If

        If rbDesc.Checked Then
            orderBy &= " DESC "
        Else
            orderBy &= " ASC "
        End If

        Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
        If conn.State <> ConnectionState.Open Then conn.Open()

        Me.Cursor = Cursors.WaitCursor

        Dim dt As New DataTable("gl_NeracaSaldo")

        Dim query As String = "SELECT c.AccCode AS NoAkun, c.AccName AS Nama, c.AccDbCr AS NorBalance, SUM(CASE WHEN j.Ref = @RefAwal THEN d.Debet ELSE 0 END) AS sAwalD, " & _
                            "SUM(CASE WHEN j.Ref = @RefAwal THEN d.Kredit ELSE 0 END) AS sAwalK, SUM(CASE WHEN j.Ref <> @RefAwal AND j.Ref NOT LIKE @RefMutasi THEN d.Debet " & _
                            "ELSE 0 END) AS MutasiD, SUM(CASE WHEN j.Ref <> @RefAwal AND j.Ref NOT LIKE @RefMutasi THEN d.Kredit ELSE 0 END) AS MutasiK FROM gl_coa c LEFT JOIN gl_journaldetail d ON c.AccCode = d.AccCode " & _
                            "LEFT JOIN gl_journal j ON j.Ref = d.Ref WHERE j.Tgl >= @Tgl1 AND j.Tgl < @Tgl2 AND d.Departemen BETWEEN @Dept1 AND @Dept2 GROUP BY c.AccCode, c.AccName, c.AccDbCr " & _
                            orderBy

        Using cmd As New MySqlCommand(query, conn)

            cmd.CommandTimeout = 300
            cmd.Parameters.AddWithValue("@Tgl1", cTgl)
            cmd.Parameters.AddWithValue("@Tgl2", cTgl2)
            cmd.Parameters.AddWithValue("@Dept1", text2)
            cmd.Parameters.AddWithValue("@Dept2", text3)

            Dim arg As String = " SLD" & txtTgl1.Value.Date.ToString("dd-MM-yyyy")
            cmd.Parameters.AddWithValue("@RefAwal", arg)
            cmd.Parameters.AddWithValue("@RefMutasi", " TTP%")

            Dim da As New MySqlDataAdapter(cmd)
            da.Fill(dt)
            dt.Columns.Add("sAkhirD", GetType(Decimal))
            dt.Columns.Add("sAkhirK", GetType(Decimal))
        End Using

        For Each row As DataRow In dt.Rows
            Dim sAwalD As Decimal = Convert.ToDecimal(row("sAwalD"))
            Dim sAwalK As Decimal = Convert.ToDecimal(row("sAwalK"))
            Dim mutD As Decimal = Convert.ToDecimal(row("MutasiD"))
            Dim mutK As Decimal = Convert.ToDecimal(row("MutasiK"))
            Dim nor As String = row("NorBalance").ToString()
            If nor = "Debet" Then
                row("sAkhirD") = sAwalD - sAwalK + mutD - mutK
                row("sAkhirK") = 0
            Else
                row("sAkhirK") = sAwalK - sAwalD + mutK - mutD
                row("sAkhirD") = 0
            End If
        Next

        dt.AcceptChanges()

        ' === REPORT ===
        Dim ds As New DataSet()
        ds.Tables.Add(dt)

        Dim rpt As New prt_glNeracaSaldo
        rpt.Database.Tables("gl_NeracaSaldo").SetDataSource(ds.Tables(0))
        rpt.SetParameterValue("Departemen", "DEPARTMENT (" & text2 & ") s/d (" & text3 & ")")
        rpt.SetParameterValue("Periode", cPeriode)

        frmPreviewLaporan.rptView.ReportSource = rpt
        frmPreviewLaporan.rptView.Refresh()
        frmPreviewLaporan.WindowState = FormWindowState.Maximized
        frmPreviewLaporan.ShowDialog()

        Me.Cursor = Cursors.Default



    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        query = "Select Tgl,Tgl1 From gl_periode where Aktif=1"
        Dim tds As DataSet = clsKoneksi.selectCommand(1, query)
        If tds.Tables(0).Rows.Count > 0 Then

            txtTgl1.Value = CDate(tds.Tables(0).Rows(0).Item("Tgl"))
            txtTgl2.Value = CDate(tds.Tables(0).Rows(0).Item("Tgl1"))
        Else
            MessageBox.Show("Periode Akuntansi Belum diAktifkan, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

        cmbDepartemen1.Text = ""
        cmbDepartemen2.Text = ""
        cmbOrder.Text = "NO. PERKIRAAN"


    End Sub
End Class