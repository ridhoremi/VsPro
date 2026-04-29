Public Class frmTransaksiJournal
    Dim query As String = ""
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

    Private Sub frmTransaksiJournal_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.F1
                Dim cari As New frmCariJournalUmum
                cari.FormPemanggil = Me
                cari.cariData() ' <--- kirim form aktif
                cari.ShowDialog()
        End Select
    End Sub


    Private Sub frmTransaksiJournal_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'dgv.SelectionMode = DataGridViewSelectionMode.CellSelect
        'dgv.MultiSelect = False
        'dgv.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable
        With dgv
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter   'Header jadi center
            .ColumnHeadersDefaultCellStyle.Font = New Font(.Font, FontStyle.Bold)                  'Opsional — biar lebih tegas
            .MultiSelect = False
            .ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable
            .SelectionMode = DataGridViewSelectionMode.CellSelect
        End With
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True
        txtUsername.Text = cUserName
    End Sub

   

    Private Sub txtNoBukti_Leave(sender As Object, e As EventArgs) Handles txtNoBukti.Leave
        tampilData()
    End Sub

    Private Sub txtNoBukti_TextChanged(sender As Object, e As EventArgs) Handles txtNoBukti.TextChanged

    End Sub

    Private Sub GrandTotal()
        Dim totalDebet As Decimal = 0D
        Dim totalKredit As Decimal = 0D

        For Each row As DataGridViewRow In dgv.Rows
            If Not row.IsNewRow Then

                Dim debet As Decimal = 0
                Dim kredit As Decimal = 0

                If Not IsDBNull(row.Cells("Debet").Value) Then
                    Decimal.TryParse(row.Cells("Debet").Value.ToString(), debet)
                End If

                If Not IsDBNull(row.Cells("Kredit").Value) Then
                    Decimal.TryParse(row.Cells("Kredit").Value.ToString(), kredit)
                End If

                totalDebet += debet
                totalKredit += kredit

            End If
        Next

        txtJlhDebet.Text = FormatNumber(totalDebet, 2)
        txtJlhKredit.Text = FormatNumber(totalKredit, 2)
        txtSelisih.Text = FormatNumber(totalDebet - totalKredit, 2)


    End Sub

    Function tampilData() As Boolean

        If txtNoBukti.Text = "" Then
            Return False
        End If
        Dim arg As String = txtNoBukti.Text.Trim()
        query = "SELECT gl_journal.Tgl,gl_journal.Ref, gl_journal.Keterangan, gl_journal.Person, gl_journal.TglUbah, gl_journal.Username FROM gl_journal  WHERE gl_journal.Ref = '" & arg & "' AND gl_journal.Jenis = 'G'"
        Dim tDs As DataSet
        tDs = clsKoneksi.selectCommand(1, query)
        If tDs.Tables(0).Rows.Count > 0 Then
            txtTgl.Value = CDate(tDs.Tables(0).Rows(0).Item("Tgl"))
            txtNoBukti.Text = tDs.Tables(0).Rows(0).Item("Ref")
            txtPerson.Text = tDs.Tables(0).Rows(0).Item("Person")
            txtKet.Text = tDs.Tables(0).Rows(0).Item("Keterangan")

            txtUsername.Text = tDs.Tables(0).Rows(0).Item("Username")
            dtpTglUbah.Text = tDs.Tables(0).Rows(0).Item("TglUbah")
            tDs.Tables.Clear()

            query = "SELECT gl_journaldetail.AccCode, gl_coa.AccName, gl_journaldetail.Debet, gl_journaldetail.Kredit, gl_journaldetail.Departemen, gl_journaldetail.Keterangan FROM gl_journaldetail " & _
             "LEFT JOIN gl_coa ON gl_journaldetail.AccCode = gl_coa.AccCode WHERE gl_journaldetail.Ref = '" & arg & "'"

            tDs = clsKoneksi.selectCommand(1, query)

            If tDs.Tables(0).Rows.Count > 0 Then

                dgv.Rows.Clear()
                Dim debet As Decimal = 0
                Dim kredit As Decimal = 0

                For i As Integer = 0 To tDs.Tables(0).Rows.Count - 1

                    Decimal.TryParse(tDs.Tables(0).Rows(i).Item("Debet"), debet)
                    Decimal.TryParse(tDs.Tables(0).Rows(i).Item("Kredit"), kredit)

                    dgv.Rows.Add(
                        tDs.Tables(0).Rows(i).Item("AccCode"),
                        tDs.Tables(0).Rows(i).Item("AccName"),
                        tDs.Tables(0).Rows(i).Item("Departemen"),
                        FormatNumber(debet, 2),
                        FormatNumber(kredit, 2),
                        tDs.Tables(0).Rows(i).Item("Keterangan")
                    )

                Next
                GrandTotal()
                dgv.ClearSelection()
            End If
            Return True
        Else
            txtPerson.Select()
            bersih(1)
            Return False
        End If

    End Function

    'Sub cariData()

    '    If Me.txtNoBukti.Text.Trim() <> "" Then

    '        Dim arg As String = Me.txtNoBukti.Text.Trim()
    '        Me.txtKet.Text = ""
    '        'Me.txtOperator.Text = GlobalVariable.cUsername.ToString()
    '        'Me.txtTime.Text = DateTime.Now.ToString()
    '        Dim tDs As DataSet
    '        query = "Select gl_journal.Tgl, gl_journal.Keterangan, gl_journal.Person, gl_journal.TglUbah, gl_journal.Username From gl_journal Where gl_journal.Ref = '" & arg & "' And gl_journal.Jenis = 'G'"
    '        tDs = clsKoneksi.selectCommand(1, query)

    '        If tDs.Tables(0).Rows.Count > 0 Then

    '            Me.txtTgl.Value = CDate(tDs.Tables(0).Rows(0).Item("Tgl"))
    '            Me.txtPerson.Text = Convert.ToString(tDs.Tables(0).Rows(0).Item("Person"))
    '            Me.txtKet.Text = Convert.ToString(tDs.Tables(0).Rows(0).Item("Keterangan"))
    '            Me.txtUsername.Text = Convert.ToString(tDs.Tables(0).Rows(0).Item("Username"))

    '            'Me.txtTime.Text = Convert.ToString(mySqlDataReader("TglUbah"))

    '            'GlobalFunction.CloseReader(mySqlDataReader, False)
    '            'tDs.Tables.Clear()

    '            query = "Select gl_journaldetail.AccCode, gl_journaldetail.Debet, gl_journaldetail.Kredit, gl_journaldetail.Departemen, gl_journaldetail.Keterangan, gl_coa.AccName From gl_journaldetail " & _
    '                    "Left Join gl_coa On gl_journaldetail.AccCode = gl_coa.AccCode Where gl_journaldetail.Ref = '" & arg & "'"

    '            tDs = clsKoneksi.selectCommand(1, query)
    '            If tDs.Tables(0).Rows.Count > 0 Then
    '                Dim num As Integer = 0
    '                Dim NoAkun As String = ""
    '                Dim Nama As String = ""
    '                Dim Debet As Double = 0
    '                Dim Kredit As Double = 0
    '                Dim keterangan As String = ""
    '                Dim Departemen As String = ""
    '                dgv.Rows.Clear()
    '                For i As Integer = 0 To tDs.Tables(0).Rows.Count - 1

    '                    NoAkun = tDs.Tables(0).Rows(i).Item("AccCode")
    '                    Nama = tDs.Tables(0).Rows(i).Item("AccName")
    '                    Debet = tDs.Tables(0).Rows(i).Item("Debet")
    '                    Kredit = tDs.Tables(0).Rows(i).Item("Kredit")
    '                    keterangan = tDs.Tables(0).Rows(i).Item("Keterangan")
    '                    Departemen = tDs.Tables(0).Rows(i).Item("Departemen")
    '                    dgv.Rows.Add(NoAkun, Nama, Departemen, FormatNumber(Debet, 2), FormatNumber(Kredit, 2), keterangan)
    '                    'DataTable.Rows(num)("NoAkun") = Convert.ToString(mySqlDataReader("AccCode"))
    '                    'DataTable.Rows(num)("Nama") = Convert.ToString(mySqlDataReader("AccName"))
    '                    'DataTable.Rows(num)("Debet") = Convert.ToDecimal(mySqlDataReader("Debet"))
    '                    'DataTable.Rows(nudgv.Rows.Add(tDs.Tables(0).Rows(i).Item("Kode"), tDs.Tables(0).Rows(i).Item("Nama").ToString() & " (" & tDs.Tables(0).Rows(i).Item("Merek") & ")", tDs.Tables(0).Rows(i).Item("Lokasi"), tDs.Tables(0).Rows(i).Item("NoPo"), tDs.Tables(0).Rows(i).Item("NoPesanan"), tDs.Tables(0).Rows(i).Item("Alokasi"), CDbl(tDs.Tables(0).Rows(i).Item("Qtty")), tDs.Tables(0).Rows(i).Item("Satuan"), FormatNumber(tDs.Tables(0).Rows(i).Item("Harga"), ), tDs.Tables(0).Rows(i).Item("Disc"), FormatNumber(total, 2))m)("Kredit") = Convert.ToDecimal(mySqlDataReader("Kredit"))
    '                    'DataTable.Rows(num)("Keterangan") = Convert.ToString(mySqlDataReader("Keterangan"))
    '                    'DataTable.Rows(num)("Departemen") = Convert.ToString(mySqlDataReader("Departemen")).Trim()

    '                    'num += 1
    '                Next

    '                ' Me.GrandTotal()

    '            End If
    '        End If
    '    End If



    'End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim cari As New frmCariJournalUmum
        cari.FormPemanggil = Me
        cari.cariData() ' <--- kirim form aktif
        cari.ShowDialog()
    End Sub
    Sub bersih(Optional ByVal opt As Integer = 0)
        If opt = 0 Then
            txtNoBukti.Text = ""
        End If
        txtPerson.Text = ""
        txtTgl.Value = Now
        txtJlhDebet.Text = 0
        txtJlhKredit.Text = 0
        txtSelisih.Text = 0
        dgv.Rows.Clear()
        txtKet.Text = ""
        
        txtUsername.Text = clsKoneksi.cUserName
    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        bersih()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        '================ VALIDASI INPUT =======================
        If txtNoBukti.Text.Trim() = "" Then
            MessageBox.Show("No.Bukti Belum Lengkap, Periksa Kembali...!!!", "Perhatian",
                            MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            ' errProvider.SetError(txtNoBukti, "No.Bukti Belum diIsi")
            Return

        ElseIf txtJlhDebet.Text <> txtJlhKredit.Text Or txtJlhDebet.Text = 0 Or txtJlhKredit.Text = 0 Then
            MessageBox.Show("Jumlah Debet & Kredit Tidak Balance Atau Nol (0), Periksa Kembali...!!!",
                            "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Return
        End If

        '================ CEK DATA DGV =======================
        For Each row As DataGridViewRow In dgv.Rows

            'Lewati row terakhir jika AllowUserToAddRows = True
            If row.IsNewRow Then Continue For

            Dim nama As String = Convert.ToString(row.Cells("Nama").Value).Trim()
            Dim dept As String = Convert.ToString(row.Cells("Departemen").Value).Trim()

            If nama = "" Then
                MessageBox.Show("No. Akun (" & nama & ") Tidak Ditemukan, Proses Simpan diBatalkan...!!!",
                        "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return
            End If

            If dept = "" Then
                MessageBox.Show("Departemen Belum Lengkap, Periksa Kembali...!!!",
                                "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return
            End If

        Next

        '================ MAIN PROSES SIMPAN =======================


        ' Dim vTgl As String = dtFormat.cultureName(txtTgl.DateTime.Date, "ja-JP")
        Dim vRef As String = txtNoBukti.Text.Trim()
        Dim vPerson As String = txtPerson.Text.Trim()
        Dim vKet As String = txtKet.Text.Trim()
        Dim vUser As String = "admin"
        'Dim vTglUbah As String = dtFormat.cultureName(DateTime.Now, "ja-JP")

        '==== CEK PERIODE ACCOUNTING ====
        'If CloseDayMonth.CloseBulanan(SqlConn.Conn, txtTgl.DateTime.Date, "Gl_Periode") Then

        query = "Select Tgl,Posting From gl_journal Where Ref = '" & vRef & "'"


        Dim tDs As DataSet
        tDs = clsKoneksi.selectCommand(1, query)
        If tDs.Tables(0).Rows.Count > 0 Then
            Dim tglOld As Date = CType(tDs.Tables(0).Rows(0).Item("Tgl"), Date)
            Dim statusPosting As Integer = Convert.ToInt32(tDs.Tables(0).Rows(0).Item("Posting"))


            'If Not CloseDayMonth.CloseBulanan(SqlConn.Conn, tglOld, "Gl_Periode") Then
            '    cmd.Dispose() : dt.Dispose()
            '    Return
            'End If

            If statusPosting > 0 Then
                MessageBox.Show("Jurnal Ini Merupakan Jurnal Posting, Proses Simpan diBatalkan...!!!",
                                "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                'cmd.Dispose() : dt.Dispose()
                Return
            End If

            If MessageBox.Show("Yakin Data Ini Akan diUpdate, Klik No Untuk Batal...!!!",
                               "Perhatian", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                Return
            End If

        Else
            ' GlobalFunction.CloseReader(rd, True)
        End If

        '================ TRANSAKSI SIMPAN =======================
      
        query = "DELETE FROM gl_Journal WHERE Ref = '{vRef}'"


        query = "INSERT INTO gl_Journal (Tgl,Ref,Person,Jenis,Posting,Keterangan,TglUbah,Username) VALUES ('{vTgl}','{vRef}','{vPerson}','G',0,'{vKet}','{vTglUbah}','{vUser}')"


        query = "INSERT INTO gl_JournalDetail (Ref,AccCode,Debet,Kredit,Departemen,Keterangan)  VALUES (?Ref,?NoAkun,?Debet,?Kredit,?Departemen,?Keterangan)"

        'cmd.Parameters.Add("?Ref", MySqlDbType.VarChar, 30)
        'cmd.Parameters.Add("?NoAkun", MySqlDbType.VarChar, 30)
        'cmd.Parameters.Add("?Debet", MySqlDbType.Decimal)
        'cmd.Parameters.Add("?Kredit", MySqlDbType.Decimal)
        'cmd.Parameters.Add("?Departemen", MySqlDbType.VarChar, 50)
        'cmd.Parameters.Add("?Keterangan", MySqlDbType.VarChar, 200)
        'cmd.Prepare()

        'For Each r As DataRow In dt.Rows
        '    cmd.Parameters("?Ref").Value = vRef
        '    cmd.Parameters("?NoAkun").Value = r("NoAkun")
        '    cmd.Parameters("?Debet").Value = r("Debet")
        '    cmd.Parameters("?Kredit").Value = r("Kredit")
        '    cmd.Parameters("?Departemen").Value = Convert.ToString(r("Departemen")).Trim()
        '    cmd.Parameters("?Keterangan").Value = r("Keterangan")
        '    cmd.ExecuteNonQuery()
        'Next

        'trans.Commit()
        'dt.Dispose()
        'cmd.Dispose()
        'trans.Dispose()

        'tNew_Click(Nothing, Nothing)
    End Sub
End Class