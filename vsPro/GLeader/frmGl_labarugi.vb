Imports MySql.Data.MySqlClient
Imports CrystalDecisions.CrystalReports.Engine

Public Class frmGl_labarugi
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        ControlPaint.DrawBorder(e.Graphics, Panel1.ClientRectangle, Color.LemonChiffon, ButtonBorderStyle.Solid)
    End Sub
    Public Property FormPemanggil As Form
    Private MouseIsDown As Boolean = False
    Private MouseIsDownLoc As Point = Nothing
    Private iPeriode As Integer = 0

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
    Private Sub frmGl_labarugi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True

        clsKoneksi.isiComboBox(Me.cmbDepartemen1, "Select Departemen From gl_departemen Order By Departemen", 1)
        clsKoneksi.isiComboBox(Me.cmbDepartemen2, "Select Departemen From gl_departemen Order By Departemen", 1)
        clsKoneksi.isiComboBox(Me.cmbLR, String.Format("Select AccName From gl_coa Where CoaType = '{0}' Order By AccName", "Modal"), 1)
        '   query = "Select Tgl,Tgl1 From gl_periode Where Aktif=1"
        query = "Select gl_periode.Periode,gl_periode.Tgl,gl_periode.Tgl1,gl_periodedetail.AccLR,gl_coa.AccName From (gl_periode Left Join gl_periodedetail On gl_periode.Periode=gl_periodedetail.Periode) Left Join gl_coa On gl_periodedetail.AccLR=gl_coa.AccCode Where gl_periode.Aktif=1"
        Dim tds As DataSet = clsKoneksi.selectCommand(1, query)
        If tds.Tables(0).Rows.Count > 0 Then
            iPeriode = iPeriode = Convert.ToInt32(tds.Tables(0).Rows(0).Item("Periode"))
            txtTgl1.Value = CDate(tds.Tables(0).Rows(0).Item("Tgl"))
            txtTgl2.Value = CDate(tds.Tables(0).Rows(0).Item("Tgl1"))
            cmbLR.Text = Convert.ToString(tds.Tables(0).Rows(0).Item("AccName")).Trim()
        Else
            MessageBox.Show("Periode Akuntansi Belum diAktifkan, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub
    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        ' ================= PARAMETER =================
        Dim cTgl As String = txtTgl1.Value.Date.ToString("yyyy-MM-dd")
        Dim cTgl2 As String = txtTgl2.Value.Date.ToString("yyyy-MM-dd")
        Dim cPeriode As String = "Periode " & cTgl & " S/d " & cTgl2

        Dim dept1 As String = If(cmbDepartemen1.Text.Trim() = "", "0", cmbDepartemen1.Text.Trim())
        Dim dept2 As String = If(cmbDepartemen2.Text.Trim() = "",
                                 If(dept1 = "0", "Z", dept1),
                                 cmbDepartemen2.Text.Trim())

        Dim arrDept(6) As String

        If cmbLR.Text.Trim() = "" Then
            MessageBox.Show("Perkiraan L/R belum dipilih...", "Perhatian")
            Exit Sub
        End If

        Cursor = Cursors.WaitCursor

        ' ================= KONEKSI =================
        Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
        If conn.State <> ConnectionState.Open Then conn.Open()

        Dim cmd As New MySqlCommand()
        cmd.Connection = conn

        ' ================= AMBIL DEPARTEMEN =================
        Dim dtDept As New DataTable()
        cmd.CommandText = "SELECT Departemen FROM gl_departemen WHERE Departemen BETWEEN @d1 AND @d2 ORDER BY Departemen"
        cmd.Parameters.Clear()
        cmd.Parameters.AddWithValue("@d1", dept1)
        cmd.Parameters.AddWithValue("@d2", dept2)

        dtDept.Load(cmd.ExecuteReader())

        Dim idx As Integer = 0
        For Each r As DataRow In dtDept.Rows
            If idx > 6 Then Exit For
            arrDept(idx) = r("Departemen").ToString().Trim()
            idx += 1
        Next

        ' ================= SALDO SEKALIGUS =================
        Dim dictSaldo As New Dictionary(Of String, Decimal)

        cmd.Parameters.Clear()
        cmd.CommandText =
        "SELECT AccCode, Departemen,SUM(IFNULL(Debet,0) - IFNULL(Kredit,0)) AS Saldo FROM gl_journaldetail JOIN gl_journal ON gl_journal.Ref = gl_journaldetail.Ref WHERE gl_journal.Tgl BETWEEN @tgl1 AND @tgl2 " & _
        "GROUP BY AccCode, Departemen"

        cmd.Parameters.AddWithValue("@tgl1", txtTgl1.Value.Date)
        cmd.Parameters.AddWithValue("@tgl2", txtTgl2.Value.Date)

        Using dr = cmd.ExecuteReader()
            While dr.Read()
                Dim key As String = dr("AccCode").ToString().Trim() & "|" & dr("Departemen").ToString().Trim()
                dictSaldo(key) = If(IsDBNull(dr("Saldo")), 0D, Convert.ToDecimal(dr("Saldo")))
            End While
        End Using

        ' ================= NORMAL BALANCE =================
        Dim dictNormal As New Dictionary(Of String, String)

        cmd.Parameters.Clear()
        cmd.CommandText = "SELECT AccCode, AccDbCr FROM gl_coa"

        Using dr = cmd.ExecuteReader()
            While dr.Read()
                dictNormal(dr("AccCode").ToString().Trim()) = dr("AccDbCr").ToString().Trim()
            End While
        End Using

        ' ================= COATYPE =================
        Dim dtType As New DataTable()
        cmd.CommandText =
        "SELECT CoaType, AccDbCr FROM gl_coatype WHERE Alokasi='Laba Rugi' ORDER BY AccNum"

        dtType.Load(cmd.ExecuteReader())

        ' ================= TABLE =================
        Dim dt As New DataTable("gl_LabaRugi")
        dt.Columns.Add("AccName", GetType(String))

        For i As Integer = 1 To 7
            dt.Columns.Add("d" & i, GetType(Decimal))
        Next

        dt.Columns.Add("dTotal", GetType(Decimal))

        Dim arrayType(6) As Decimal
        Dim arrayGroup(6) As Decimal
        Dim arrayLR(6) As Decimal

        Dim totalGroup As Decimal = 0D
        Dim totalLR As Decimal = 0D

        Dim accLR As String = clsKoneksi.ReturnComboBoxValue(
            "Select AccCode From gl_coa Where AccName='" & cmbLR.Text.Trim() & "'", 1)


        For Each t As DataRow In dtType.Rows

            Dim coaType As String = t("CoaType").ToString().Trim()
            Dim accDbCrType As String = t("AccDbCr").ToString().Trim()

            Dim rowType As DataRow = dt.NewRow()
            rowType("AccName") = "  " & coaType
            dt.Rows.Add(rowType)


            Dim dtAcc As New DataTable()
            cmd.Parameters.Clear()
            cmd.CommandText = "SELECT AccCode, AccName, AccDbCr FROM gl_coa WHERE CoaType=@t AND SubAcc=''"

            cmd.Parameters.AddWithValue("@t", coaType)
            dtAcc.Load(cmd.ExecuteReader())

            For Each a As DataRow In dtAcc.Rows

                Dim accCode As String = a("AccCode").ToString().Trim()
                Dim accName As String = a("AccName").ToString().Trim()
                Dim normal As String = dictNormal(accCode)

                Dim subtotal As Decimal = 0D
                Array.Clear(arrayType, 0, arrayType.Length)

                For i As Integer = 0 To 6

                    If String.IsNullOrEmpty(arrDept(i)) Then Continue For

                    Dim key As String = accCode & "|" & arrDept(i)

                    If dictSaldo.ContainsKey(key) Then
                        arrayType(i) = dictSaldo(key)
                    Else
                        arrayType(i) = 0D
                    End If

                    If normal <> "Debet" Then
                        arrayType(i) = -arrayType(i)
                    End If

                    arrayGroup(i) += arrayType(i)
                    subtotal += arrayType(i)

                Next

                If subtotal <> 0D Then
                    Dim rowAcc As DataRow = dt.NewRow()
                    rowAcc("AccName") = "       " & accName

                    For i As Integer = 0 To 6
                        rowAcc("d" & (i + 1)) = If(arrayType(i) = 0D, DBNull.Value, arrayType(i))
                        totalGroup += arrayType(i)
                        totalLR += arrayType(i)
                    Next

                    rowAcc("dTotal") = subtotal
                    dt.Rows.Add(rowAcc)
                End If

            Next


            Dim rowTotal As DataRow = dt.NewRow()
            rowTotal("AccName") = "  TOTAL " & coaType

            For i As Integer = 0 To 6
                rowTotal("d" & (i + 1)) = If(arrayGroup(i) = 0D, DBNull.Value, arrayGroup(i))

                If accDbCrType = "Debet" Then
                    arrayLR(i) -= arrayGroup(i)
                    totalLR -= arrayGroup(i)
                Else
                    arrayLR(i) += arrayGroup(i)
                    totalLR += arrayGroup(i)
                End If

                arrayGroup(i) = 0D
            Next

            rowTotal("dTotal") = totalGroup
            dt.Rows.Add(rowTotal)

            totalGroup = 0D

        Next


        Dim rowLR As DataRow = dt.NewRow()
        rowLR("AccName") = "  LABA/RUGI"

        For i As Integer = 0 To 6
            rowLR("d" & (i + 1)) = If(arrayLR(i) = 0D, DBNull.Value, arrayLR(i))
        Next

        rowLR("dTotal") = totalLR
        dt.Rows.Add(rowLR)


        For i As Integer = 0 To 6
            If String.IsNullOrEmpty(arrDept(i)) Then Continue For
            Dim nilai As Decimal = arrayLR(i)
            query = "INSERT INTO gl_periodedetail (Periode, Departemen, LabaRugi, AccLR) VALUES (" & Me.iPeriode & ", '" & arrDept(i) & "'," & nilai & ",'" & accLR & "') ON DUPLICATE KEY UPDATE LabaRugi = " & nilai & ", AccLR = '" & accLR & "'"
            clsKoneksi.update(1, query)

        Next

        Cursor = Cursors.Default


        If dt.Rows.Count > 0 Then

            Dim rpt As New prt_glLabaRugi
            Dim ds As New DataSet()

            ds.Tables.Add(dt)
            rpt.Database.Tables("gl_LabaRugi").SetDataSource(ds.Tables(0))

            Dim deptList = arrDept.Where(Function(x) Not String.IsNullOrEmpty(x)).ToList()

            Dim deptAwal As String = If(deptList.Count > 0, deptList.First(), "")
            Dim deptAkhir As String = If(deptList.Count > 0, deptList.Last(), "")

            Dim cBulanini As String =
                Format(txtTgl1.Value, "MMMM").ToUpper() & " " &
                txtTgl1.Value.Year.ToString().Substring(2, 2)

            SetupReportParameter(rpt,
                "DEPARTMENT ( " & deptAwal & " s/d " & deptAkhir & " )",
                cPeriode,
                cBulanini,
                If(deptList.Count > 0, deptList(0), ""),
                If(deptList.Count > 1, deptList(1), ""),
                If(deptList.Count > 2, deptList(2), ""),
                If(deptList.Count > 3, deptList(3), ""),
                If(deptList.Count > 4, deptList(4), ""),
                If(deptList.Count > 5, deptList(5), ""),
                If(deptList.Count > 6, deptList(6), "")
            )

            frmPreviewLaporan.rptView.ReportSource = rpt
            frmPreviewLaporan.rptView.Refresh()
            frmPreviewLaporan.ShowDialog()

        Else
            MessageBox.Show("Data tidak ditemukan")
        End If
    End Sub
    'Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click


    '    ' ================= PARAMETER =================
    '    Dim cTgl As Date = txtTgl1.Value.Date
    '    Dim cTgl2 As Date = txtTgl2.Value.Date
    '    Dim cPeriode As String = "Periode " & cTgl.ToString("yyyy-MM-dd") & " S/d " & cTgl2.ToString("yyyy-MM-dd")

    '    Dim dept1 As String = If(cmbDepartemen1.Text.Trim() = "", "0", cmbDepartemen1.Text.Trim())
    '    Dim dept2 As String = If(cmbDepartemen2.Text.Trim() = "",
    '                             If(dept1 = "0", "Z", dept1),
    '                             cmbDepartemen2.Text.Trim())

    '    Dim arrDept(6) As String

    '    If cmbLR.Text.Trim() = "" Then
    '        MessageBox.Show("Perkiraan L/R belum dipilih...", "Perhatian")
    '        Exit Sub
    '    End If

    '    Cursor = Cursors.WaitCursor


    '    Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
    '    If conn.State <> ConnectionState.Open Then conn.Open()

    '    Dim cmd As New MySqlCommand()
    '    cmd.Connection = conn


    '    Dim dtDept As New DataTable()
    '    cmd.CommandText = "SELECT Departemen FROM gl_departemen WHERE Departemen BETWEEN @d1 AND @d2 ORDER BY Departemen"
    '    cmd.Parameters.Clear()
    '    cmd.Parameters.AddWithValue("@d1", dept1)
    '    cmd.Parameters.AddWithValue("@d2", dept2)
    '    dtDept.Load(cmd.ExecuteReader())

    '    Dim idx As Integer = 0
    '    For Each r As DataRow In dtDept.Rows
    '        If idx > 6 Then Exit For
    '        arrDept(idx) = r("Departemen").ToString().Trim()
    '        idx += 1
    '    Next


    '    Dim dictNormal As New Dictionary(Of String, String)

    '    cmd.CommandText = "SELECT AccCode, AccDbCr FROM gl_coa"
    '    Using dr = cmd.ExecuteReader()
    '        While dr.Read()
    '            dictNormal(dr("AccCode").ToString().Trim()) = dr("AccDbCr").ToString().Trim()
    '        End While
    '    End Using

    '    ' ================= SALDO AGREGASI (PENGGANTI cal_Saldo) =================
    '    Dim dictSaldo As New Dictionary(Of String, Decimal)

    '    cmd.Parameters.Clear()
    '    cmd.CommandText =
    '    "SELECT d.AccCode, j.Tgl, d.Departemen,SUM(IFNULL(d.Debet,0) - IFNULL(d.Kredit,0)) AS Saldo FROM gl_journaldetail d " & _
    '    "JOIN gl_journal j ON j.Ref = d.Ref WHERE j.Tgl BETWEEN @tgl1 AND @tgl2 AND j.Ref NOT LIKE 'SLD%' GROUP BY d.AccCode, d.Departemen"

    '    cmd.Parameters.AddWithValue("@tgl1", cTgl)
    '    cmd.Parameters.AddWithValue("@tgl2", cTgl2)

    '    Using dr = cmd.ExecuteReader()
    '        While dr.Read()
    '            Dim key As String = dr("AccCode").ToString().Trim() & "|" & dr("Departemen").ToString().Trim()
    '            dictSaldo(key) = Convert.ToDecimal(dr("Saldo"))
    '        End While
    '    End Using

    '    ' ================= COATYPE =================
    '    Dim dtType As New DataTable()
    '    cmd.CommandText = "SELECT CoaType, AccDbCr FROM gl_coatype WHERE Alokasi='Laba Rugi' ORDER BY AccNum"
    '    dtType.Load(cmd.ExecuteReader())


    '    Dim dt As New DataTable("gl_LabaRugi")
    '    dt.Columns.Add("AccName", GetType(String))

    '    For i As Integer = 1 To 7
    '        dt.Columns.Add("d" & i, GetType(Decimal))
    '    Next

    '    dt.Columns.Add("dTotal", GetType(Decimal))

    '    Dim arrayGroup(6) As Decimal
    '    Dim arrayLR(6) As Decimal

    '    Dim totalGroup As Decimal = 0D
    '    Dim totalLR As Decimal = 0D

    '    Dim accLR As String = clsKoneksi.ReturnComboBoxValue(
    '        "SELECT AccCode FROM gl_coa WHERE AccName='" & cmbLR.Text.Trim() & "'", 1)

    '    ' ================= LOOP COA TYPE =================
    '    For Each t As DataRow In dtType.Rows

    '        Dim coaType As String = t("CoaType").ToString().Trim()
    '        Dim accDbCrType As String = t("AccDbCr").ToString().Trim()

    '        dt.Rows.Add(New Object() {"  " & coaType})

    '        Dim dtAcc As New DataTable()
    '        cmd.CommandText = "SELECT AccCode, AccName FROM gl_coa WHERE CoaType=@t AND SubAcc=''"
    '        cmd.Parameters.Clear()
    '        cmd.Parameters.AddWithValue("@t", coaType)
    '        dtAcc.Load(cmd.ExecuteReader())

    '        For Each a As DataRow In dtAcc.Rows

    '            Dim accCode As String = a("AccCode").ToString().Trim()
    '            Dim accName As String = a("AccName").ToString().Trim()
    '            Dim normal As String = dictNormal(accCode)

    '            Dim subtotal As Decimal = 0D
    '            Dim val(6) As Decimal

    '            For i As Integer = 0 To 6

    '                If String.IsNullOrEmpty(arrDept(i)) Then Continue For

    '                Dim key As String = accCode & "|" & arrDept(i)

    '                If dictSaldo.ContainsKey(key) Then
    '                    val(i) = dictSaldo(key)
    '                Else
    '                    val(i) = 0D
    '                End If

    '                ' logika sama seperti cal_Saldo
    '                If normal <> "Debet" Then
    '                    val(i) = -val(i)
    '                End If

    '                arrayGroup(i) += val(i)
    '                subtotal += val(i)
    '                totalGroup += val(i)
    '                totalLR += val(i)

    '            Next

    '            If subtotal <> 0D Then
    '                Dim row = dt.NewRow()
    '                row("AccName") = "       " & accName

    '                For i As Integer = 0 To 6
    '                    row("d" & (i + 1)) = If(val(i) = 0D, DBNull.Value, val(i))
    '                Next

    '                row("dTotal") = subtotal
    '                dt.Rows.Add(row)
    '            End If

    '        Next

    '        ' ================= TOTAL TYPE =================
    '        Dim rowTotal = dt.NewRow()
    '        rowTotal("AccName") = "  TOTAL " & coaType

    '        For i As Integer = 0 To 6

    '            rowTotal("d" & (i + 1)) = If(arrayGroup(i) = 0D, DBNull.Value, arrayGroup(i))

    '            If accDbCrType = "Debet" Then
    '                arrayLR(i) -= arrayGroup(i)
    '                totalLR -= arrayGroup(i)
    '            Else
    '                arrayLR(i) += arrayGroup(i)
    '                totalLR += arrayGroup(i)
    '            End If

    '            arrayGroup(i) = 0D

    '        Next

    '        rowTotal("dTotal") = totalGroup
    '        dt.Rows.Add(rowTotal)

    '        totalGroup = 0D

    '    Next

    '    ' ================= LABA RUGI =================
    '    Dim rowLR = dt.NewRow()
    '    rowLR("AccName") = "  LABA/RUGI"

    '    For i As Integer = 0 To 6
    '        rowLR("d" & (i + 1)) = If(arrayLR(i) = 0D, DBNull.Value, arrayLR(i))
    '    Next

    '    rowLR("dTotal") = totalLR
    '    dt.Rows.Add(rowLR)

    '    ' ================= INSERT / UPDATE =================
    '    For i As Integer = 0 To 6
    '        If String.IsNullOrEmpty(arrDept(i)) Then Continue For

    '        Dim nilai As Decimal = arrayLR(i)

    '        cmd.CommandText =
    '        "INSERT INTO gl_periodedetail (Periode,Departemen,LabaRugi,AccLR) VALUES (" & Me.iPeriode & ",'" & arrDept(i) & "'," & nilai & ",'" & accLR & "') ON DUPLICATE KEY UPDATE LabaRugi=" & nilai & ", AccLR='" & accLR & "'"

    '        cmd.ExecuteNonQuery()
    '    Next

    '    Cursor = Cursors.Default

    '    ' ================= REPORT =================
    '    If dt.Rows.Count > 0 Then

    '        Dim rpt As New prt_glLabaRugi
    '        Dim ds As New DataSet()

    '        ds.Tables.Add(dt)
    '        rpt.Database.Tables("gl_LabaRugi").SetDataSource(ds.Tables(0))

    '        Dim deptList = arrDept.Where(Function(x) Not String.IsNullOrEmpty(x)).ToList()

    '        Dim deptAwal As String = If(deptList.Count > 0, deptList.First(), "")
    '        Dim deptAkhir As String = If(deptList.Count > 0, deptList.Last(), "")

    '        Dim cBulanini As String =
    '            Format(txtTgl1.Value, "MMMM").ToUpper() & " " &
    '            txtTgl1.Value.Year.ToString().Substring(2, 2)

    '        SetupReportParameter(rpt,
    '            "DEPARTMENT ( " & deptAwal & " s/d " & deptAkhir & " )",
    '            cPeriode,
    '            cBulanini,
    '            If(deptList.Count > 0, deptList(0), ""),
    '            If(deptList.Count > 1, deptList(1), ""),
    '            If(deptList.Count > 2, deptList(2), ""),
    '            If(deptList.Count > 3, deptList(3), ""),
    '            If(deptList.Count > 4, deptList(4), ""),
    '            If(deptList.Count > 5, deptList(5), ""),
    '            If(deptList.Count > 6, deptList(6), "")
    '        )

    '        frmPreviewLaporan.rptView.ReportSource = rpt
    '        frmPreviewLaporan.rptView.Refresh()
    '        frmPreviewLaporan.ShowDialog()

    '    Else
    '        MessageBox.Show("Data tidak ditemukan")
    '    End If

    'End Sub


    Private Sub SetupReportParameter(ByVal rpt As ReportDocument, ByVal cTitle As String, ByVal cPeriode As String, ByVal cBlnIni As String, Optional ByVal d1 As String = "", Optional ByVal d2 As String = "", Optional ByVal d3 As String = "", Optional ByVal d4 As String = "", _
   Optional ByVal d5 As String = "", Optional ByVal d6 As String = "", Optional ByVal d7 As String = "")

        rpt.SetParameterValue("cTitle", cTitle)
        rpt.SetParameterValue("cPeriode", cPeriode)
        rpt.SetParameterValue("cBulanIni", cBlnIni)



        rpt.SetParameterValue("d1", d1)
        rpt.SetParameterValue("d2", d2)
        rpt.SetParameterValue("d3", d3)
        rpt.SetParameterValue("d4", d4)
        rpt.SetParameterValue("d5", d5)
        rpt.SetParameterValue("d6", d6)
        rpt.SetParameterValue("d7", d7)

    End Sub
End Class