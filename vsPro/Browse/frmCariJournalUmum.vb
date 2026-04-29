Public Class frmCariJournalUmum

    Private MouseIsDown As Boolean = False
    Private MouseIsDownLoc As Point = Nothing
    Public Property FormPemanggil As Form
    Dim pageSize As Integer = 30
    Dim currentPage As Integer = 1
    Dim totalPage As Integer

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        ControlPaint.DrawBorder(e.Graphics, Panel1.ClientRectangle, Color.LemonChiffon, ButtonBorderStyle.Solid)
    End Sub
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

    Private Sub frmCariJournalUmum_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

    End Sub
    Private Sub frmCariJournalUmum_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        With dgv
            .ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter   'Header jadi center
            .ColumnHeadersDefaultCellStyle.Font = New Font(.Font, FontStyle.Bold)                  'Opsional — biar lebih tegas
        End With
        query = "Select Tgl,Tgl1 From gl_periode Where Aktif=1"
        Dim tds As DataSet = clsKoneksi.selectCommand(1, query)
        If tds.Tables(0).Rows.Count > 0 Then

            dtpDari.Value = CDate(tds.Tables(0).Rows(0).Item("Tgl"))
            dtpSampai.Value = CDate(tds.Tables(0).Rows(0).Item("Tgl1"))
        Else
            MessageBox.Show("Periode Akuntansi Belum diAktifkan, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
        'dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
       
      
    End Sub


    Sub cariData()

        Dim offset As Integer = (currentPage - 1) * pageSize
        Dim filterTanggal As String = ""
        filterTanggal = "AND gl_journal.Tgl BETWEEN '" & dtpDari.Value.ToString("yyyy-MM-dd") & "' AND '" & dtpSampai.Value.ToString("yyyy-MM-dd") & "' "
        Dim filterKeyword As String = txtCari.Text.Trim()
        query = "SELECT gl_journal.Tgl AS 'Tanggal', " &
        "gl_journal.Ref AS 'No. Bukti', " &
        "IFNULL(SUM(gl_journaldetail.Debet),0) AS Debet, " &
        "IFNULL(SUM(gl_journaldetail.Kredit),0) AS Kredit, " &
        "gl_journal.Keterangan " &
        "FROM gl_journal " &
        "LEFT JOIN gl_journaldetail ON gl_journal.Ref = gl_journaldetail.Ref " &
        "WHERE (gl_journal.Ref LIKE '%" & filterKeyword & "%') " & filterTanggal &
        "GROUP BY gl_journal.Tgl, gl_journal.Ref " &
        "ORDER BY gl_journal.Tgl DESC, gl_journal.Ref " &
        "LIMIT " & pageSize & " OFFSET " & offset
        clsKoneksi.ShowData(1, query, Me.dgv)
        HitungTotalHalaman()

    End Sub

    Private Sub HitungTotalHalaman()

        Dim filterKeyword As String = txtCari.Text.Trim()
        Dim filterTanggal As String = "AND gl_journal.Tgl BETWEEN '" & dtpDari.Value.ToString("yyyy-MM-dd") & "' AND '" & dtpSampai.Value.ToString("yyyy-MM-dd") & "' "
        Dim totalQuery As String =
            "SELECT COUNT(*) FROM (" &
            " SELECT gl_journal.Ref " &
            " FROM gl_journal " &
            " LEFT JOIN gl_journaldetail ON gl_journal.Ref = gl_journaldetail.Ref " &
            " WHERE gl_journal.Ref LIKE '%" & filterKeyword & "%' " & filterTanggal &
            " AND gl_journal.Jenis = 'G' " &
            " GROUP BY gl_journal.Ref) AS total_data"

        Dim totalRecords As Integer = clsKoneksi.scalarCommand(1, totalQuery)
        Dim totalPages As Integer = Math.Ceiling(totalRecords / pageSize)
        '🟢 Jika tidak ada data
        If totalRecords = 0 Then
            currentPage = 0
            txtTotalPage.Text = "Halaman: 0 dari 0 — Tidak ada data ditemukan."
            btnPrev.Enabled = False
            btnNext.Enabled = False
            Return
        End If


        Dim startRow As Integer = ((currentPage - 1) * pageSize) + 1
        Dim endRow As Integer = Math.Min(currentPage * pageSize, totalRecords)

        txtTotalPage.Text = "Halaman: " & currentPage & " dari " & totalPages &
        " — Menampilkan baris ke-" & startRow & " s/d " & endRow & " dari total " & totalRecords & " data."

        btnPrev.Enabled = currentPage > 1
        btnNext.Enabled = currentPage < totalPages

    End Sub


   

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Close()
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        cariData()
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If currentPage > 1 Then
            currentPage -= 1
            cariData()
        End If
    End Sub

    Private Sub dgv_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellContentClick

    End Sub

    Private Sub dgv_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgv.CellMouseDoubleClick
        If dgv.SelectedRows.Count > 0 Then
            Dim no As String = dgv.Rows(e.RowIndex).Cells(1).Value.ToString()

            If TypeOf FormPemanggil Is frmTransaksiJournal Then
                Dim frm As frmTransaksiJournal = CType(FormPemanggil, frmTransaksiJournal)
                frm.txtNoBukti.Text = no
                frm.tampilData()
            End If

            Me.Close()
        End If
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        timerSearch.Stop()
        timerSearch.Start()
    End Sub

    Private Sub timerSearch_Tick(sender As Object, e As EventArgs) Handles timerSearch.Tick
        timerSearch.Stop()
        currentPage = 1
        cariData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        currentPage = 1
        cariData()
    End Sub
End Class