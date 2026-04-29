Imports MySql.Data.MySqlClient

Public Class frmGl_lapjurnal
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
    Private Sub frmGl_lapjurnal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
        cmbOrder.Text = "NO. BUKTI"
    End Sub
    Sub viewTabel(ByVal arg As String, dgv As Windows.Forms.DataGridView)

        Dim currentPage As Integer = 1
        Dim pageSize As Integer = 30
        dgv.Columns.Clear()
        With dgv.Columns
            .Add("Tgl", "Tanggal")
            .Add("Ref", "No. Bukti")
            .Add("Person", "Person")
        End With
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.Columns("Tgl").DefaultCellStyle.Format = "dd MM yyyy"
        Dim query As String = TampilQuery(arg, currentPage, pageSize)
        clsKoneksi.ShowData(1, query, dgv)

    End Sub
    Function TampilQuery(arg As String, page As Integer, size As Integer) As String
        ' mySqlCommand.CommandText = string.Format("Select Tgl As 'Tanggal',Ref As 'No. Bukti',Person From gl_journal Where Ref Like '{0}' Order By Tgl", arg);

        Dim offset As Integer = (page - 1) * size
        Dim q As String
        q = "Select Tgl As 'Tanggal',Ref As 'No. Bukti',Person From gl_journal Where Ref Like '%" & arg & "%' Order By Tgl Desc " &
            "LIMIT " & size & " OFFSET " & offset
        Console.WriteLine(q)
        Return q

    End Function

    Sub NoBukti1()

        Dim arg As String = Me.txtNoBukti1.Text.Trim()
        Dim f As New frnCari()
        viewTabel(arg, f.dgv)
        f.HitungTotalHalaman(arg, queryTotalHalaman(arg))
        f.FormPemanggil = Me
        f.Modecari = "gl_lapjurnal"
        f.status = "NoBukti1"
        f.ShowDialog()

    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        NoBukti1()
        'End If
    End Sub
    Function queryTotalHalaman(ByVal arg As String) As Integer
        Dim q As String
        q = "SELECT COUNT(*) FROM gl_journal Where Ref Like '%" & arg & "%'"
        Return clsKoneksi.scalarCommand(1, q)
    End Function
    Sub NoBukti2()
        Dim arg As String = Me.txtNoBukti2.Text.Trim()
        Dim f As New frnCari()
        viewTabel(arg, f.dgv)
        f.HitungTotalHalaman(arg, queryTotalHalaman(arg))
        f.FormPemanggil = Me
        f.Modecari = "gl_lapjurnal"
        f.status = "NoBukti2"
        f.ShowDialog()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        NoBukti2()
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click

        Dim text As String = txtTgl1.Value.Date.ToString("yyyy-MM-dd")
        Dim text2 As String = txtTgl2.Value.Date.ToString("yyyy-MM-dd")
        Dim text3 As String = text & " - " & text2
        Dim text4 As String = "Tanggal " & text &
                              " S/d " & text2

        Dim text5 As String = If(Me.txtNoBukti1.Text.Trim() = "", "0", Me.txtNoBukti1.Text)
        Dim text6 As String = If(Me.txtNoBukti2.Text.Trim() = "", If(text5 = "0", "Z", text5), Me.txtNoBukti2.Text)

        Dim text7 As String = If(Me.cmbDepartemen1.Text.Trim() = "", "0", Me.cmbDepartemen1.Text.Trim())
        Dim text8 As String = If(Me.cmbDepartemen2.Text.Trim() = "", If(text7 = "0", "Z", text7), Me.cmbDepartemen2.Text.Trim())

        Dim text9 As String = ""
        Dim text10 As String = Me.cmbOrder.Text
        Dim dataTable As New DataTable()
        Dim gl_lapjurnal As New DataTable()
        'text4 &= " dari No.Bukti (" & text5 & ") s/d (" & text6 & ") "
        'text4 &= " - dari Departemen (" & text7 & ") s/d (" & text8 & ")"

        If text10 IsNot Nothing Then
            If text10 = "TANGGAL" Then
                text9 = " Order By gl_journal.Tgl "
            ElseIf text10 = "NO. BUKTI" Then
                text9 = " Order By gl_journal.Ref "
            ElseIf text10 = "KETERANGAN" Then
                text9 = " Order By gl_journaldetail.Keterangan "
            End If
        End If


        If rbAsc.Checked Then
            text9 &= " Asc "
        ElseIf rbDesc.Checked Then
            text9 &= " Desc "
        End If

        Dim text11 As String = text4
        text4 = text11 & " dari No.Bukti (" & text5 & ") s/d (" & text6 & ") "

        text11 = text4
        text4 = text11 & " - dari Departemen (" & text7 & ") s/d (" & text8 & ")"

        Me.Cursor = Cursors.WaitCursor

        Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
        Dim cmd As New MySqlCommand()
        cmd.Connection = conn
        If conn.State <> ConnectionState.Open Then
            conn.Open()
        End If

        cmd.CommandText = String.Format("Select gl_journal.Tgl,   gl_journal.Ref As NoBukti,  gl_journaldetail.AccCode As NoAkun,gl_journaldetail.Departemen, " &
        "gl_journaldetail.Debet,  gl_journaldetail.Kredit,gl_journaldetail.Keterangan, gl_coa.AccName As Nama " &
        " From (gl_journal Left Join gl_journaldetail On gl_journal.Ref = gl_journaldetail.Ref) Left Join gl_coa On gl_journaldetail.AccCode = gl_coa.AccCode " &
        "Where gl_journal.Ref >= '{0}' And gl_journal.Ref <= '{1}' And gl_journal.Tgl Between '{2}' And '{3}'  And gl_journaldetail.Departemen >= '{4}' And gl_journaldetail.Departemen <= '{5}' " & text9,
        text5, text6, text, text2, text7, text8)
        Console.WriteLine(cmd.CommandText)

        Dim dt As New DataTable("gl_LapJurnal")
        Using da As New MySqlDataAdapter(cmd)
            da.Fill(dt)
        End Using
        'Dim ds As New DataSet()
        'ds.Tables.Add(dt)
        Dim tampilLaporan As New prt_glLapJurnal
        tampilLaporan.Database.Tables("gl_LapJurnal").SetDataSource(dt)
        tampilLaporan.SetParameterValue("Periode", text4)
        frmPreviewLaporan.rptView.ReportSource = tampilLaporan

        frmPreviewLaporan.rptView.ShowGroupTreeButton = False
        frmPreviewLaporan.rptView.ShowRefreshButton = False
        frmPreviewLaporan.rptView.Refresh()
        frmPreviewLaporan.StartPosition = FormStartPosition.CenterScreen
        frmPreviewLaporan.WindowState = FormWindowState.Maximized
        frmPreviewLaporan.ShowDialog()


        'For Each row As DataRow In gl_lapjurnal.Rows
        '    For Each col As DataColumn In gl_lapjurnal.Columns
        '        Debug.Write(row(col).ToString() & vbTab)
        '    Next
        '    Debug.WriteLine("")
        'Next
        Me.Cursor = Cursors.Default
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
        txtNoBukti1.Text = ""
        txtNoBukti2.Text = ""
        cmbDepartemen1.Text = ""
        cmbDepartemen2.Text = ""
        cmbOrder.Text = "NO. BUKTI"
        txtNoBukti1.Focus()
    End Sub

    Private Sub txtNoBukti1_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNoBukti1.KeyDown
        If e.KeyCode = Keys.F1 Then
            NoBukti1()
        End If
    End Sub

   

    Private Sub txtNoBukti1_TextChanged(sender As Object, e As EventArgs) Handles txtNoBukti1.TextChanged

    End Sub

    Private Sub txtNoBukti2_KeyDown(sender As Object, e As KeyEventArgs) Handles txtNoBukti2.KeyDown
        If e.KeyCode = Keys.F1 Then
            NoBukti2()
        End If
    End Sub

    Private Sub txtNoBukti2_TextChanged(sender As Object, e As EventArgs) Handles txtNoBukti2.TextChanged

    End Sub
End Class