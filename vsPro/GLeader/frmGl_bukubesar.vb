Imports MySql.Data.MySqlClient
Imports System.Diagnostics
Public Class frmGl_bukubesar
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
    Private Sub frmGl_bukubesar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub nEdit(sender As Object, e As KeyPressEventArgs) Handles cmbDepartemen2.KeyPress, cmbDepartemen1.KeyPress, cmbOrder.KeyPress
        e.Handled = True
    End Sub

    Sub NoPerkiraan1()
        Dim arg As String = Me.txtNoAkun1.Text.Trim()
        Dim arg2 As String = Me.txtNoAkun1.Text.Trim()
        'If(Me.txtNoAkun1.Text.Trim() = "<< SEMUA DATA >>" OrElse Me.txtNoAkun1.Text.Trim() = "", "%", "%" & Me.txtNoAkun1.Text.Trim() & "%")

        'SqlConn.OpenConnection()

        'Dim mySqlCommand As New MySqlCommand("", SqlConn.Conn)
        query = "Select AccCode As 'No. Perkiraan', " &
                          "AccName As 'Description', " &
                          "CoaType As 'Tipe Perkiraan' " &
                          "From gl_coa " &
                          "Where (AccCode Like '%" & arg & "%' Or AccName Like '%" & arg & "%') " &
                          "Order By AccCode"
        Dim tds As DataSet = clsKoneksi.selectCommand(1, query)
        If tds.Tables(0).Rows.Count > 0 Then
            Dim f As New frnCari()
            cariNoPerkiraan(txtNoAkun1.Text.Trim, f.dgv)
            f.HitungTotalHalaman(arg, HitungTotalNoPerkiraan(arg))
            f.FormPemanggil = Me
            f.Modecari = "gl_bukuBesar"
            f.status = "NoPerkiraan1"
            f.ShowDialog()
        End If
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

        NoPerkiraan1()
    End Sub

    Sub cariNoPerkiraan(ByVal arg As String, dgv As Windows.Forms.DataGridView)

        ' Dim arg As String = If(Me.txtTipe.Text.Trim() = "", "%", "%" & Me.txtTipe.Text.Trim() & "%")

        Dim currentPage As Integer = 1
        Dim pageSize As Integer = 30
        dgv.Columns.Clear()
        With dgv.Columns
            .Add("AccCode", "No. Perkiraan")
            .Add("AccName", "Description")
            .Add("CoaType", "Tipe Perkiraan")
        End With
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Dim query As String = TampilQuery(arg, currentPage, pageSize)
        clsKoneksi.ShowData(1, query, dgv)

    End Sub
    Function TampilQuery(arg As String, page As Integer, size As Integer) As String


        Dim offset As Integer = (page - 1) * size
        Dim q As String
        q = "Select AccCode As 'No. Perkiraan', AccName As 'Description',  CoaType As 'Tipe Perkiraan'  From gl_coa Where (AccCode Like '%" & arg & "%' Or AccName Like '%" & arg & "%') " &
            "Order By AccCode " &
            "LIMIT " & size & " OFFSET " & offset
        Console.WriteLine(q)
        Return q
    End Function

    Function HitungTotalNoPerkiraan(ByVal arg As String) As Integer
        Dim q As String

        'q = "SELECT COUNT(*) FROM gl_coa WWhere (AccCode Like '%" & arg & "%' Or AccName Like '%" & arg2 & "%') "

        q = "SELECT COUNT(*) FROM gl_coa " &
         "Where (AccCode Like '%" & arg & "%' Or AccName Like '%" & arg & "%')"

        Return clsKoneksi.scalarCommand(1, q)
    End Function

    Sub NoPerkiraan2()
        Dim arg As String = Me.txtNoAkun2.Text.Trim()

        query = "Select AccCode As 'No. Perkiraan', " &
                          "AccName As 'Description', " &
                          "CoaType As 'Tipe Perkiraan' " &
                          "From gl_coa " &
                          "Where (AccCode Like '%" & arg & "%' Or AccName Like '%" & arg & "%') " &
                          "Order By AccCode"
        Dim tds As DataSet = clsKoneksi.selectCommand(1, query)
        If tds.Tables(0).Rows.Count > 0 Then
            Dim f As New frnCari()
            cariNoPerkiraan(arg, f.dgv)
            f.HitungTotalHalaman(arg, HitungTotalNoPerkiraan(arg))
            f.FormPemanggil = Me
            f.Modecari = "gl_bukuBesar"
            f.status = "NoPerkiraan2"
            f.ShowDialog()
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        NoPerkiraan2()
    End Sub
    Private Sub btnPrint1_Click(sender As Object, e As EventArgs)

        Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
        Dim cmd As New MySqlCommand()
        Dim dr As MySqlDataReader = Nothing

        Dim dtBukuBesar As New DataTable()

        '==============================
        ' VALIDASI
        '==============================
        If txtNoAkun1.Text.Trim() = "" Then
            MessageBox.Show("No. Perkiraan Belum Lengkap...!!!", "Perhatian")
            Exit Sub
        End If

        Dim tgl1 As String = txtTgl1.Value.ToString("yyyy-MM-dd")
        Dim tgl2 As String = txtTgl2.Value.ToString("yyyy-MM-dd")

        Dim accFrom As String = txtNoAkun1.Text.Trim()
        Dim accTo As String = If(txtNoAkun2.Text.Trim() = "", accFrom, txtNoAkun2.Text.Trim())

        Dim deptFrom As String = If(cmbDepartemen1.Text.Trim() = "", "0", cmbDepartemen1.Text.Trim())
        Dim deptTo As String = If(cmbDepartemen2.Text.Trim() = "", "Z", cmbDepartemen2.Text.Trim())

        Dim orderSql As String = ""
        If cmbOrder.Text = "TANGGAL" Then
            orderSql = " ORDER BY j.Tgl "
        Else
            orderSql = " ORDER BY j.Ref "
        End If

        If rbDesc.Checked Then
            orderSql &= " DESC, j.Ref "
        Else
            orderSql &= " ASC, j.Ref "
        End If
        Me.Cursor = Cursors.WaitCursor
        '==============================
        ' QUERY FINAL (TANPA LOOP)
        '==============================
        Dim sql As String =
    "SELECT j.Tgl, j.Ref AS NoBukti, " &
    "       c.AccCode AS NoAkun, c.AccName AS Nama, " &
    "       d.Debet, d.Kredit, d.Keterangan, d.Departemen, " &
    "       dp.Keterangan AS DepartemenKet, ct.AccDbCr " &
    "FROM gl_journal j " &
    "LEFT JOIN gl_journaldetail d ON j.Ref = d.Ref " &
    "LEFT JOIN gl_coa c ON d.AccCode = c.AccCode " &
    "LEFT JOIN gl_coatype ct ON c.CoaType = ct.CoaType " &
    "LEFT JOIN gl_departemen dp ON d.Departemen = dp.Departemen " &
    "WHERE c.AccCode BETWEEN '" & accFrom & "' AND '" & accTo & "' " &
    "  AND j.Tgl BETWEEN '" & tgl1 & "' AND '" & tgl2 & "' " &
    "  AND d.Departemen BETWEEN '" & deptFrom & "' AND '" & deptTo & "' " &
    orderSql

        Try
            conn.Close()
            conn.Open()

            cmd.Connection = conn
            cmd.CommandText = sql
            cmd.Parameters.Clear()

            cmd.Parameters.AddWithValue("@accFrom", accFrom)
            cmd.Parameters.AddWithValue("@accTo", accTo)
            cmd.Parameters.AddWithValue("@deptFrom", deptFrom)
            cmd.Parameters.AddWithValue("@deptTo", deptTo)
            cmd.Parameters.AddWithValue("@tgl1", tgl1)
            cmd.Parameters.AddWithValue("@tgl2", tgl2)

            dr = cmd.ExecuteReader()

            '==============================
            ' LOAD KE DATATABLE
            '==============================
            dtBukuBesar.Load(dr)

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If dr IsNot Nothing Then dr.Close()
            conn.Close()
        End Try

        '==============================
        ' TAMBAH KOLOM SALDO
        '==============================
        If Not dtBukuBesar.Columns.Contains("Saldo") Then
            dtBukuBesar.Columns.Add("Saldo", GetType(Decimal))
        End If

        '==============================
        ' HITUNG SALDO
        '==============================
        Dim saldo As Decimal = 0D
        Dim akunAktif As String = ""

        For Each r As DataRow In dtBukuBesar.Rows
            Dim akun As String = r("NoAkun").ToString()
            Dim normal As String = r("AccDbCr").ToString()

            If akunAktif <> akun Then
                akunAktif = akun
                saldo = 0
            End If

            If normal = "Debet" Then
                saldo += CDec(r("Debet")) - CDec(r("Kredit"))
            Else
                saldo += CDec(r("Kredit")) - CDec(r("Debet"))
            End If

            r("Saldo") = saldo
        Next
        Me.Cursor = Cursors.WaitCursor
        '==============================
        ' TAMPILKAN KE REPORT
        '==============================
        Dim rpt As New prt_glBukuBesar
        Dim ds As New DataSet()

        ds.Tables.Add(dtBukuBesar)
        rpt.Database.Tables("gl_BukuBesar").SetDataSource(ds.Tables(0))
        rpt.SetParameterValue("Periode", "DARI KODE " & accFrom & " SAMPAI " & accTo)

        frmPreviewLaporan.rptView.ReportSource = rpt
        frmPreviewLaporan.Show()

    End Sub
    Private Sub btnPrint_Click(sender As Object, e As EventArgs)



        'If Me.txtNoAkun1.Text.Trim() = "" Then
        '    MessageBox.Show("No. Perkiraan Belum Lengkap, Periksa Kembali...!!!",
        '                    "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        '    Me.txtNoAkun1.Focus()
        '    Exit Sub
        'End If


        'Dim tgl1 As String = txtTgl1.Value.Date.ToString("yyyy-MM-dd")
        'Dim tgl2 As String = txtTgl2.Value.Date.ToString("yyyy-MM-dd")
        'Dim cTitle As String

        'Dim accFrom As String = Me.txtNoAkun1.Text.Trim()
        'Dim accTo As String = If(Me.txtNoAkun2.Text.Trim() = "", accFrom, Me.txtNoAkun2.Text.Trim())

        'Dim deptFrom As String = If(Me.cmbDepartemen1.Text.Trim() = "", "0", Me.cmbDepartemen1.Text.Trim())
        'Dim deptTo As String = If(Me.cmbDepartemen2.Text.Trim() = "",
        '                          If(deptFrom = "0", "Z", deptFrom),
        '                          Me.cmbDepartemen2.Text.Trim())

        'cTitle = "DARI KODE ( " & accFrom & " SAMPAI KE KODE " & accTo & " )"
        'Dim orderSql As String = ""

        'If Me.cmbOrder.Text.Trim() = "TANGGAL" Then
        '    orderSql = " Order By gl_journal.Tgl "
        'ElseIf Me.cmbOrder.Text.Trim() = "NO. BUKTI" Then
        '    orderSql = " Order By gl_journal.Ref "
        'End If

        'If rbAsc.Checked Then
        '    orderSql &= " Asc, gl_journal.Ref "
        'ElseIf rbDesc.Checked Then
        '    orderSql &= " Desc, gl_journal.Ref "
        'End If

        'Me.Cursor = Cursors.WaitCursor

        ''==================================================
        '' DICTIONARY CACHE
        ''==================================================
        'Dim dictAkun As New Dictionary(Of String, String)()     ' AccCode -> AccName
        'Dim dictAccDbCr As New Dictionary(Of String, String)() ' AccCode -> AccDbCr
        'Dim dtBukuBesar As DataTable = Nothing
        ''==================================================
        '' LOAD AKUN SEKALI
        ''==================================================
        'Dim query As String =
        '    String.Format("Select gl_coa.AccCode, gl_coa.AccName, gl_coatype.AccDbCr " &
        '                  "From gl_coa " &
        '                  "Left Join gl_coatype On gl_coa.CoaType = gl_coatype.CoaType " &
        '                  "Where gl_coa.AccCode >= '{0}' And gl_coa.AccCode <= '{1}'",
        '                  accFrom, accTo)

        'Dim dsAkun As DataSet = clsKoneksi.selectCommand(1, query)

        'If dsAkun Is Nothing OrElse dsAkun.Tables.Count = 0 Then
        '    MessageBox.Show("Data Akun tidak ditemukan", "Perhatian")
        '    Me.Cursor = Cursors.Default
        '    Exit Sub
        'End If

        'For Each r As DataRow In dsAkun.Tables(0).Rows
        '    Dim kode As String = r("AccCode").ToString().Trim()

        '    If Not dictAkun.ContainsKey(kode) Then
        '        dictAkun.Add(kode, r("AccName").ToString())
        '    End If

        '    If Not dictAccDbCr.ContainsKey(kode) Then
        '        dictAccDbCr.Add(kode, r("AccDbCr").ToString())
        '    End If
        'Next

        'dsAkun.Dispose()
        'dsAkun = Nothing

        ''==================================================
        '' LOAD DEPARTEMEN
        ''==================================================
        'query = String.Format("Select Departemen From gl_departemen " &
        '                      "Where Departemen >= '{0}' And Departemen <= '{1}' " &
        '                      "Order By Departemen", deptFrom, deptTo)

        'Dim dsDept As DataSet = clsKoneksi.selectCommand(1, query)
        'If dsDept Is Nothing OrElse dsDept.Tables.Count = 0 Then
        '    MessageBox.Show("Departemen tidak ditemukan", "Perhatian")
        '    Me.Cursor = Cursors.Default
        '    Exit Sub
        'End If

        'Dim dtDept As DataTable = dsDept.Tables(0).Copy()
        'dsDept.Dispose()
        'dsDept = Nothing

        ''==================================================
        '' LOOP FINAL (DEPARTEMEN x AKUN)
        ''==================================================
        'For Each drDept As DataRow In dtDept.Rows
        '    Dim dept As String = drDept("Departemen").ToString().Trim()

        '    For Each accCode As String In dictAkun.Keys

        '        Dim accDbCr As String = dictAccDbCr(accCode) ' sudah cache

        '        query = String.Format(
        '            "Select gl_journal.Tgl, gl_journal.Ref As NoBukti, " &
        '            "gl_coa.AccCode As NoAkun, gl_coa.AccName As Nama, " &
        '            "gl_journaldetail.Debet, gl_journaldetail.Kredit, " &
        '            "gl_journaldetail.Keterangan, gl_journaldetail.Departemen, " &
        '            "gl_departemen.Keterangan As DepartemenKet " &
        '            "From ((gl_journal Left Join gl_journaldetail On gl_journal.Ref=gl_journaldetail.Ref) " &
        '            "Left Join gl_coa On gl_journaldetail.AccCode=gl_coa.AccCode) " &
        '            "Left Join gl_departemen On gl_journaldetail.Departemen=gl_departemen.Departemen " &
        '            "Where gl_journaldetail.AccCode = '{0}' " &
        '            "And gl_journal.Tgl Between '{1}' And '{2}' " &
        '            "And gl_journaldetail.Departemen = '{3}' {4}",
        '            accCode, tgl1, tgl2, dept, orderSql)

        '        Dim dsBB As DataSet = clsKoneksi.selectCommand(1, query)

        '        If dsBB IsNot Nothing AndAlso dsBB.Tables.Count > 0 AndAlso dsBB.Tables(0).Rows.Count > 0 Then

        '            If dtBukuBesar Is Nothing Then
        '                dtBukuBesar = dsBB.Tables(0).Clone()
        '                dtBukuBesar.Columns.Add("AccDbCr", GetType(String))
        '                dtBukuBesar.Columns.Add("Saldo", GetType(Decimal))
        '            End If

        '            For Each r As DataRow In dsBB.Tables(0).Rows
        '                Dim newRow As DataRow = dtBukuBesar.NewRow()
        '                newRow.ItemArray = r.ItemArray.Clone()

        '                newRow("AccDbCr") = dictAccDbCr(newRow("NoAkun").ToString().Trim())
        '                dtBukuBesar.Rows.Add(newRow)
        '            Next

        '            'Dim dtBukuBesar As DataTable = dsBB.Tables(0).Copy()

        '            'Debug.WriteLine("===== ISI dtBukuBesar =====")
        '            'Debug.WriteLine("Row Count : " & dtBukuBesar.Rows.Count)

        '            'For Each col As DataColumn In dtBukuBesar.Columns
        '            '    Debug.Write(col.ColumnName & vbTab)
        '            'Next
        '            'Debug.WriteLine("")

        '            'For Each row As DataRow In dtBukuBesar.Rows
        '            '    For Each col As DataColumn In dtBukuBesar.Columns
        '            '        Debug.Write(row(col).ToString() & vbTab)
        '            '    Next
        '            '    Debug.WriteLine("")
        '            'Next

        '            ' >>> proses laporan di sini <<<
        '        End If

        '        If dsBB IsNot Nothing Then dsBB.Dispose()
        '    Next
        'Next

        'Me.Cursor = Cursors.Default



        'If dtBukuBesar IsNot Nothing AndAlso dtBukuBesar.Rows.Count > 0 Then
        '    Dim saldo As Decimal = 0D
        '    Dim akunAktif As String = ""
        '    '  text4 = Convert.ToString(dtBukuBesar.Rows(0)("NoAkun")).Trim()

        '    For Each r As DataRow In dtBukuBesar.Rows
        '        Dim akun As String = r("NoAkun").ToString().Trim()
        '        Dim normal As String = r("AccDbCr").ToString()


        '        If akunAktif <> akun Then
        '            akunAktif = akun
        '            saldo = 0D
        '        End If

        '        If normal = "Debet" Then
        '            saldo += Convert.ToDecimal(r("Debet")) - Convert.ToDecimal(r("Kredit"))
        '        Else
        '            saldo += Convert.ToDecimal(r("Kredit")) - Convert.ToDecimal(r("Debet"))
        '        End If

        '        If Convert.ToString(r("NoBukti")).StartsWith(" ") Then
        '            r("Saldo") = saldo
        '            r("Debet") = 0D
        '            r("Kredit") = 0D
        '        Else
        '            r("Saldo") = saldo
        '        End If

        '    Next

        '    Debug.WriteLine("===== ISI dtBukuBesar =====")
        '    Debug.WriteLine("Row Count : " & dtBukuBesar.Rows.Count)

        '    For Each col As DataColumn In dtBukuBesar.Columns
        '        Debug.Write(col.ColumnName & vbTab)
        '    Next
        '    Debug.WriteLine("")

        '    For Each row As DataRow In dtBukuBesar.Rows
        '        For Each col As DataColumn In dtBukuBesar.Columns
        '            Debug.Write(row(col).ToString() & vbTab)
        '        Next
        '        Debug.WriteLine("")
        '    Next



        '    Dim tampilLaporan As New prt_glBukuBesar

        '    ds = New DataSet()
        '    ds.Tables.Add(dtBukuBesar)
        '    tampilLaporan.Database.Tables("gl_BukuBesar").SetDataSource(ds.Tables(0))
        '    tampilLaporan.SetParameterValue("Periode", cTitle)
        '    frmPreviewLaporan.rptView.ReportSource = tampilLaporan

        '    frmPreviewLaporan.rptView.ShowGroupTreeButton = False
        '    frmPreviewLaporan.rptView.ShowRefreshButton = False
        '    frmPreviewLaporan.rptView.Refresh()
        '    frmPreviewLaporan.StartPosition = FormStartPosition.CenterScreen
        '    frmPreviewLaporan.WindowState = FormWindowState.Maximized
        '    frmPreviewLaporan.Show()

        'End If



        If Me.txtNoAkun1.Text.Trim() = "" Then
            MessageBox.Show("No. Perkiraan Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtNoAkun1.Focus()
            Exit Sub
        End If


        Dim tgl1 As String = txtTgl1.Value.Date.ToString("yyyy-MM-dd")
        Dim tgl2 As String = txtTgl2.Value.Date.ToString("yyyy-MM-dd")
        Dim cTitle As String

        Dim accFrom As String = Me.txtNoAkun1.Text.Trim()
        Dim accTo As String = If(Me.txtNoAkun2.Text.Trim() = "", accFrom, Me.txtNoAkun2.Text.Trim())

        Dim deptFrom As String = If(Me.cmbDepartemen1.Text.Trim() = "", "0", Me.cmbDepartemen1.Text.Trim())
        Dim deptTo As String = If(Me.cmbDepartemen2.Text.Trim() = "",
                                  If(deptFrom = "0", "Z", deptFrom),
                                  Me.cmbDepartemen2.Text.Trim())

        cTitle = "DARI KODE ( " & accFrom & " SAMPAI KE KODE " & accTo & " )"
        Dim orderSql As String = ""

        If Me.cmbOrder.Text.Trim() = "TANGGAL" Then
            orderSql = " Order By gl_journal.Tgl "
        ElseIf Me.cmbOrder.Text.Trim() = "NO. BUKTI" Then
            orderSql = " Order By gl_journal.Ref "
        End If

        If rbAsc.Checked Then
            orderSql &= " Asc, gl_journal.Ref "
        ElseIf rbDesc.Checked Then
            orderSql &= " Desc, gl_journal.Ref "
        End If

        Me.Cursor = Cursors.WaitCursor

        '==================================================
        ' DICTIONARY CACHE
        '==================================================
        Dim dictAkun As New Dictionary(Of String, String)()     ' AccCode -> AccName
        Dim dictAccDbCr As New Dictionary(Of String, String)() ' AccCode -> AccDbCr
        Dim dtBukuBesar As DataTable = Nothing
        '==================================================
        ' LOAD AKUN SEKALI
        '==================================================
        Dim query As String =
            String.Format("Select gl_coa.AccCode, gl_coa.AccName, gl_coatype.AccDbCr " &
                          "From gl_coa " &
                          "Left Join gl_coatype On gl_coa.CoaType = gl_coatype.CoaType " &
                          "Where gl_coa.AccCode >= '{0}' And gl_coa.AccCode <= '{1}'",
                          accFrom, accTo)

        Dim dtAkun As DataTable = clsKoneksi.selectReader(1, query)

        If dtAkun Is Nothing OrElse dtAkun.Rows.Count = 0 Then
            MessageBox.Show("Data Akun tidak ditemukan", "Perhatian")
            Me.Cursor = Cursors.Default
            Exit Sub
        End If

        For Each r As DataRow In dtAkun.Rows
            Dim kode As String = r("AccCode").ToString().Trim()

            If Not dictAkun.ContainsKey(kode) Then
                dictAkun.Add(kode, r("AccName").ToString())
            End If

            If Not dictAccDbCr.ContainsKey(kode) Then
                dictAccDbCr.Add(kode, r("AccDbCr").ToString())
            End If
        Next


        '==================================================
        ' LOAD DEPARTEMEN
        '==================================================
        query = String.Format("Select Departemen From gl_departemen " &
                              "Where Departemen >= '{0}' And Departemen <= '{1}' " &
                              "Order By Departemen", deptFrom, deptTo)

        Dim dtDept As DataTable = clsKoneksi.selectReader(1, query)

        If dtDept Is Nothing OrElse dtDept.Rows.Count = 0 Then
            MessageBox.Show("Departemen tidak ditemukan", "Perhatian")
            Me.Cursor = Cursors.Default
            Exit Sub
        End If

        '==================================================
        ' LOOP FINAL (DEPARTEMEN x AKUN)
        '==================================================
        For Each drDept As DataRow In dtDept.Rows
            Dim dept As String = drDept("Departemen").ToString().Trim()

            For Each accCode As String In dictAkun.Keys

                Dim accDbCr As String = dictAccDbCr(accCode) ' sudah cache

                query = String.Format(
                    "Select gl_journal.Tgl, gl_journal.Ref As NoBukti, " &
                    "gl_coa.AccCode As NoAkun, gl_coa.AccName As Nama, " &
                    "gl_journaldetail.Debet, gl_journaldetail.Kredit, " &
                    "gl_journaldetail.Keterangan, gl_journaldetail.Departemen, " &
                    "gl_departemen.Keterangan As DepartemenKet " &
                    "From ((gl_journal Left Join gl_journaldetail On gl_journal.Ref=gl_journaldetail.Ref) " &
                    "Left Join gl_coa On gl_journaldetail.AccCode=gl_coa.AccCode) " &
                    "Left Join gl_departemen On gl_journaldetail.Departemen=gl_departemen.Departemen " &
                    "Where gl_journaldetail.AccCode = '{0}' " &
                    "And gl_journal.Tgl Between '{1}' And '{2}' " &
                    "And gl_journaldetail.Departemen = '{3}' {4}",
                    accCode, tgl1, tgl2, dept, orderSql)

                Dim dtBB As DataTable = clsKoneksi.selectReader(1, query)

                If dtBB IsNot Nothing AndAlso dtBB.Rows.Count > 0 Then

                    If dtBukuBesar Is Nothing Then
                        dtBukuBesar = dtBB.Clone()
                        dtBukuBesar.Columns.Add("AccDbCr", GetType(String))
                        dtBukuBesar.Columns.Add("Saldo", GetType(Decimal))
                    End If

                    For Each r As DataRow In dtBB.Rows
                        Dim newRow As DataRow = dtBukuBesar.NewRow()
                        newRow.ItemArray = r.ItemArray.Clone()
                        newRow("AccDbCr") = dictAccDbCr(newRow("NoAkun").ToString().Trim())
                        dtBukuBesar.Rows.Add(newRow)
                    Next

                    'Dim dtBukuBesar As DataTable = dsBB.Tables(0).Copy()

                    'Debug.WriteLine("===== ISI dtBukuBesar =====")
                    'Debug.WriteLine("Row Count : " & dtBukuBesar.Rows.Count)

                    'For Each col As DataColumn In dtBukuBesar.Columns
                    '    Debug.Write(col.ColumnName & vbTab)
                    'Next
                    'Debug.WriteLine("")

                    'For Each row As DataRow In dtBukuBesar.Rows
                    '    For Each col As DataColumn In dtBukuBesar.Columns
                    '        Debug.Write(row(col).ToString() & vbTab)
                    '    Next
                    '    Debug.WriteLine("")
                    'Next

                    ' >>> proses laporan di sini <<<
                End If

            Next
        Next

        Me.Cursor = Cursors.Default



        If dtBukuBesar IsNot Nothing AndAlso dtBukuBesar.Rows.Count > 0 Then
            Dim saldo As Decimal = 0D
            Dim akunAktif As String = ""
            '  text4 = Convert.ToString(dtBukuBesar.Rows(0)("NoAkun")).Trim()

            For Each r As DataRow In dtBukuBesar.Rows
                Dim akun As String = r("NoAkun").ToString().Trim()
                Dim normal As String = r("AccDbCr").ToString()


                If akunAktif <> akun Then
                    akunAktif = akun
                    saldo = 0D
                End If

                If normal = "Debet" Then
                    saldo += Convert.ToDecimal(r("Debet")) - Convert.ToDecimal(r("Kredit"))
                Else
                    saldo += Convert.ToDecimal(r("Kredit")) - Convert.ToDecimal(r("Debet"))
                End If

                If Convert.ToString(r("NoBukti")).StartsWith(" ") Then
                    r("Saldo") = saldo
                    r("Debet") = 0D
                    r("Kredit") = 0D
                Else
                    r("Saldo") = saldo
                End If

            Next

            Debug.WriteLine("===== ISI dtBukuBesar =====")
            Debug.WriteLine("Row Count : " & dtBukuBesar.Rows.Count)

            For Each col As DataColumn In dtBukuBesar.Columns
                Debug.Write(col.ColumnName & vbTab)
            Next
            Debug.WriteLine("")

            For Each row As DataRow In dtBukuBesar.Rows
                For Each col As DataColumn In dtBukuBesar.Columns
                    Debug.Write(row(col).ToString() & vbTab)
                Next
                Debug.WriteLine("")
            Next



            Dim tampilLaporan As New prt_glBukuBesar

            ds = New DataSet()
            ds.Tables.Add(dtBukuBesar)
            tampilLaporan.Database.Tables("gl_BukuBesar").SetDataSource(ds.Tables(0))
            tampilLaporan.SetParameterValue("Periode", cTitle)
            frmPreviewLaporan.rptView.ReportSource = tampilLaporan

            frmPreviewLaporan.rptView.ShowGroupTreeButton = False
            frmPreviewLaporan.rptView.ShowRefreshButton = False
            frmPreviewLaporan.rptView.Refresh()
            frmPreviewLaporan.StartPosition = FormStartPosition.CenterScreen
            frmPreviewLaporan.WindowState = FormWindowState.Maximized
            frmPreviewLaporan.Show()

        End If




    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click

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

        Me.txtNoAkun1.Text = ""
        Me.txtNoAkun2.Text = ""
        Me.cmbDepartemen1.Text = ""
        Me.cmbDepartemen2.Text = ""
        Me.txtNoAkun1.Focus()
    End Sub

    Private Sub btnPrint_Click_1(sender As Object, e As EventArgs)
        If Me.txtNoAkun1.Text.Trim() = "" Then
            MessageBox.Show("No. Perkiraan Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtNoAkun1.Focus()
            Exit Sub
        End If


        Cursor = Cursors.WaitCursor

        Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
        Dim cmd As New MySqlCommand()
        cmd.Connection = conn

        Dim text As String = txtTgl1.Value.Date.ToString("yyyy-MM-dd")
        Dim text2 As String = txtTgl2.Value.Date.ToString("yyyy-MM-dd")

        Dim text4 As String = Me.txtNoAkun1.Text.Trim()
        Dim text5 As String = If(Me.txtNoAkun2.Text.Trim() = "", text4, Me.txtNoAkun2.Text.Trim())

        Dim text6 As String = If(Me.cmbDepartemen1.Text.Trim() = "", "0", Me.cmbDepartemen1.Text.Trim())
        Dim arg As String = If(Me.cmbDepartemen2.Text.Trim() = "",
                               If(text6 = "0", "Z", text6),
                               Me.cmbDepartemen2.Text.Trim())
        Dim text7 As String = ""
        Dim text8 As String = cmbOrder.Text.Trim()
        Dim cTitle As String = "DARI KODE ( " & text4 & " SAMPAI KE KODE " & text5 & " )"
        If text8 = "TANGGAL" Then
            text7 = " Order By gl_journal.Tgl "
        ElseIf Me.cmbOrder.Text.Trim() = "NO. BUKTI" Then
            text7 = " Order By gl_journal.Ref "
        End If

        If rbAsc.Checked Then
            text7 &= " Asc, gl_journal.Ref "
        ElseIf rbDesc.Checked Then
            text7 &= " Desc, gl_journal.Ref "
        End If
        Dim a As String = ""
        Dim dataTable2 As New DataTable()
        Dim dataTable3 As New DataTable()
        Dim gl_bukubesar As New DataTable()
        If conn.State <> ConnectionState.Open Then
            conn.Open()
        End If

        cmd.CommandText = String.Format("SELECT Departemen FROM gl_departemen " &
            "WHERE Departemen >= '{0}' AND Departemen <= '{1}' " &
            "ORDER BY Departemen", text6, arg)

        Using dr As MySqlDataReader = cmd.ExecuteReader()
            dataTable2.Load(dr)
        End Using
        For Each rowDept As DataRow In dataTable2.Rows

            ' ===== LOAD COA =====
            cmd.CommandText = String.Format(
                "SELECT AccCode, AccName " &
                "FROM gl_coa " &
                "WHERE AccCode >= '{0}' AND AccCode <= '{1}'",
                text4, text5)
            Using dr As MySqlDataReader = cmd.ExecuteReader()
                dataTable3.Clear()
                dataTable3.Load(dr)
            End Using

            For Each datarow2 As DataRow In dataTable3.Rows
                text5 = Convert.ToString(datarow2("AccCode")).Trim()

                cmd.CommandText = String.Format(
                    "SELECT gl_coatype.AccDbCr " &
                            "FROM gl_coa " &
                            "LEFT JOIN gl_coatype ON gl_coa.CoaType = gl_coatype.CoaType " &
                            "WHERE gl_coa.AccCode = '{0}'",
                            text5)

                Using drNormal As MySqlDataReader = cmd.ExecuteReader()

                    If Not drNormal.HasRows Then
                        MessageBox.Show(
                            "Nor Balance Untuk No.Akun (" & text5 & ") Belum diSet, Periksa Kembali...!!!",
                            "Perhatian",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation)
                        Exit Sub
                    End If

                    drNormal.Read()

                    a = Convert.ToString(drNormal("AccDbCr"))
                End Using
                cmd.CommandText = String.Format(
               "SELECT gl_journal.Tgl, " &
                           "gl_journal.Ref AS NoBukti, " &
                           "gl_coa.AccCode AS NoAkun, " &
                           "gl_coa.AccName AS Nama, " &
                           "gl_journaldetail.Debet, " &
                           "gl_journaldetail.Kredit, " &
                           "gl_journaldetail.Keterangan, " &
                           "gl_journaldetail.Departemen, " &
                           "gl_departemen.Keterangan AS DepartemenKet " &
                           "FROM ((gl_journal " &
                           "LEFT JOIN gl_journaldetail ON gl_journal.Ref = gl_journaldetail.Ref) " &
                           "LEFT JOIN gl_coa ON gl_journaldetail.AccCode = gl_coa.AccCode) " &
                           "LEFT JOIN gl_departemen ON gl_journaldetail.Departemen = gl_departemen.Departemen " &
                           "WHERE gl_journaldetail.AccCode = '{0}' " &
                           "AND gl_journal.Tgl BETWEEN '{1}' AND '{2}' " &
                           "AND gl_journaldetail.Departemen = '{3}' " &
                           text7,
                           text5,
                           text,
                           text2,
                           Convert.ToString(rowDept("Departemen")).Trim())

                Using drBuku As MySqlDataReader = cmd.ExecuteReader()
                    If drBuku.HasRows Then
                        gl_bukubesar.Load(drBuku)
                    End If

                End Using
            Next
        Next

        If Not gl_bukubesar.Columns.Contains("Saldo") Then
            gl_bukubesar.Columns.Add("Saldo", GetType(Decimal))
        End If



        If gl_bukubesar IsNot Nothing AndAlso gl_bukubesar.Rows.Count > 0 Then
            Dim saldo As Decimal = 0D
            Dim akunAktif As String = ""
            text4 = Convert.ToString(gl_bukubesar.Rows(0)("NoAkun")).Trim()
            '  text4 = Convert.ToString(dtBukuBesar.Rows(0)("NoAkun")).Trim()

            For Each r As DataRow In gl_bukubesar.Rows
                text5 = r("NoAkun").ToString().Trim()

                If text4 <> text5 Then
                    text4 = text5
                    saldo = 0
                End If

                If a = "Debet" Then
                    saldo += Convert.ToDecimal(r("Debet")) - Convert.ToDecimal(r("Kredit"))
                Else
                    saldo += Convert.ToDecimal(r("Kredit")) - Convert.ToDecimal(r("Debet"))
                End If

                If Convert.ToString(r("NoBukti")).StartsWith(" ") Then
                    r("Saldo") = saldo
                    r("Debet") = 0D
                    r("Kredit") = 0D
                Else
                    r("Saldo") = saldo
                End If

            Next

            'For Each row As DataRow In gl_bukubesar.Rows
            '    For Each col As DataColumn In gl_bukubesar.Columns
            '        Debug.Write(row(col).ToString() & vbTab)
            '    Next
            '    Debug.WriteLine("")
            'Next
            Cursor = Cursors.Default
            Dim tampilLaporan As New prt_glBukuBesar

            ds = New DataSet()
            ds.Tables.Add(gl_bukubesar)
            tampilLaporan.Database.Tables("gl_BukuBesar").SetDataSource(ds.Tables(0))
            tampilLaporan.SetParameterValue("Periode", cTitle)
            frmPreviewLaporan.rptView.ReportSource = tampilLaporan

            frmPreviewLaporan.rptView.ShowGroupTreeButton = False
            frmPreviewLaporan.rptView.ShowRefreshButton = False
            frmPreviewLaporan.rptView.Refresh()
            frmPreviewLaporan.StartPosition = FormStartPosition.CenterScreen
            frmPreviewLaporan.WindowState = FormWindowState.Maximized
            frmPreviewLaporan.Show()

        End If
    End Sub

    Private Sub btnPrint_Click_2(sender As Object, e As EventArgs) Handles btnPrint.Click
        If Me.txtNoAkun1.Text.Trim() = "" Then
            MessageBox.Show("No. Perkiraan Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation)
            Me.txtNoAkun1.Focus()
            Exit Sub
        End If

        Cursor = Cursors.WaitCursor

        ' ================= KONEKSI =================
        Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
        If conn.State <> ConnectionState.Open Then conn.Open()

        Dim cmd As New MySqlCommand()
        cmd.Connection = conn

        ' ================= PARAMETER =================
        Dim tgl1 As Date = txtTgl1.Value.Date
        Dim tgl2 As Date = txtTgl2.Value.Date

        Dim akun1 As String = txtNoAkun1.Text.Trim()
        Dim akun2 As String = If(txtNoAkun2.Text.Trim() = "", akun1, txtNoAkun2.Text.Trim())

        Dim dept1 As String = If(cmbDepartemen1.Text.Trim() = "", "0", cmbDepartemen1.Text.Trim())
        Dim dept2 As String = If(cmbDepartemen2.Text.Trim() = "",
                                 If(dept1 = "0", "Z", dept1),
                                 cmbDepartemen2.Text.Trim())


        Dim orderBy As String = " ORDER BY gl_coa.AccCode, gl_journal.Tgl, gl_journal.Ref "

        If cmbOrder.Text.Trim() = "TANGGAL" Then
            orderBy = " ORDER BY gl_journal.Tgl "
        ElseIf cmbOrder.Text.Trim() = "NO. BUKTI" Then
            orderBy = " ORDER BY gl_journal.Ref "
        End If

        If rbAsc.Checked Then
            orderBy &= " ASC "
        Else
            orderBy &= " DESC "
        End If

        cmd.CommandText = "SELECT gl_journal.Tgl, gl_journal.Ref AS NoBukti, gl_coa.AccCode AS NoAkun, gl_coa.AccName AS Nama, IFNULL(gl_journaldetail.Debet,0) AS Debet, IFNULL(gl_journaldetail.Kredit,0) AS Kredit, gl_journaldetail.Keterangan, " & _
                        "gl_journaldetail.Departemen, gl_departemen.Keterangan AS DepartemenKet, gl_coatype.AccDbCr " & _
                        "FROM gl_journal " & _
                        "LEFT JOIN gl_journaldetail ON gl_journal.Ref = gl_journaldetail.Ref " & _
                        "LEFT JOIN gl_coa ON gl_journaldetail.AccCode = gl_coa.AccCode " & _
                        "LEFT JOIN gl_departemen ON gl_journaldetail.Departemen = gl_departemen.Departemen " & _
                        "LEFT JOIN gl_coatype ON gl_coa.CoaType = gl_coatype.CoaType " & _
                        "WHERE gl_journaldetail.AccCode BETWEEN @akun1 AND @akun2 " & _
                        "AND gl_journaldetail.Departemen BETWEEN @dept1 AND @dept2 " & _
                        "AND gl_journal.Tgl BETWEEN @tgl1 AND @tgl2 " & _
                         orderBy


        cmd.Parameters.AddWithValue("@akun1", akun1)
        cmd.Parameters.AddWithValue("@akun2", akun2)
        cmd.Parameters.AddWithValue("@dept1", dept1)
        cmd.Parameters.AddWithValue("@dept2", dept2)
        cmd.Parameters.AddWithValue("@tgl1", tgl1)
        cmd.Parameters.AddWithValue("@tgl2", tgl2)

        Dim dt As New DataTable()

        Using da As New MySqlDataAdapter(cmd)
            da.Fill(dt)
        End Using

        If dt.Rows.Count = 0 Then
            Cursor = Cursors.Default
            MessageBox.Show("Data tidak ditemukan", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If


        If Not dt.Columns.Contains("Saldo") Then
            dt.Columns.Add("Saldo", GetType(Decimal))
        End If


        Dim saldo As Decimal = 0D
        Dim akunAktif As String = ""

        For Each r As DataRow In dt.Rows

            Dim acc As String = r("NoAkun").ToString().Trim()
            Dim normal As String = r("AccDbCr").ToString().Trim()
            Dim nobukti As String = r("NoBukti").ToString().Trim()

            If akunAktif <> acc Then
                akunAktif = acc
                saldo = 0D
            End If

            Dim debet As Decimal = Convert.ToDecimal(r("Debet"))
            Dim kredit As Decimal = Convert.ToDecimal(r("Kredit"))

            If normal = "Debet" Then
                saldo += debet - kredit
            Else
                saldo += kredit - debet
            End If

            ' ================= KHUSUS SLD =================
            If nobukti.StartsWith("SLD") Then
                r("Debet") = 0D
                r("Kredit") = 0D
            End If

            r("Saldo") = saldo

        Next

        Cursor = Cursors.Default

        Dim cTitle As String =
            "DARI KODE ( " & akun1 & " SAMPAI KE KODE " & akun2 & " )"

        Dim tampilLaporan As New prt_glBukuBesar
        Dim ds As New DataSet()

        ds.Tables.Add(dt)

        tampilLaporan.Database.Tables("gl_BukuBesar").
            SetDataSource(ds.Tables(0))

        tampilLaporan.SetParameterValue("Periode", cTitle)

        frmPreviewLaporan.rptView.ReportSource = tampilLaporan
        frmPreviewLaporan.rptView.ShowGroupTreeButton = False
        frmPreviewLaporan.rptView.ShowRefreshButton = False
        frmPreviewLaporan.rptView.Refresh()
        frmPreviewLaporan.StartPosition = FormStartPosition.CenterScreen
        frmPreviewLaporan.WindowState = FormWindowState.Maximized
        frmPreviewLaporan.Show()



    End Sub

    Private Sub txtNoAkun1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNoAkun1.KeyDown
        If e.KeyCode = Keys.F1 Then
            NoPerkiraan1()
        End If
    End Sub

    Private Sub txtNoAkun1_TextChanged(sender As Object, e As EventArgs) Handles txtNoAkun1.TextChanged

    End Sub

    Private Sub txtNoAkun2_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNoAkun2.KeyDown
        If e.KeyCode = Keys.F1 Then
            NoPerkiraan2()
        End If
    End Sub

    Private Sub txtNoAkun2_TextChanged(sender As Object, e As EventArgs) Handles txtNoAkun2.TextChanged

    End Sub
End Class