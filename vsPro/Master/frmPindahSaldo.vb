Public Class frmPindahSaldo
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
    Private Sub frmPindahSaldo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None

        clsKoneksi.isiComboBox(cmbLR, "Select AccName From gl_coa Where CoaType = 'Modal' Order By AccName", 1)
        query = "Select Periode, Tgl, Tgl1 From gl_periode Where Aktif = 1 And Tutup = 0"
        Dim tDs As DataSet
        tDs = clsKoneksi.selectCommand(1, query)
        If tDs.Tables(0).Rows.Count > 0 Then
            Dim row As DataRow = tDs.Tables(0).Rows(0)
            txtTgl1.Value = Convert.ToDateTime(row("Tgl")).Date
            txtTgl2.Value = Convert.ToDateTime(row("Tgl1")).Date
            txtTgl3.Value = clsKoneksi.NextDayOfMonth(Me.txtTgl1.Value.Date, Me.txtTgl1.Value.Day)
            txtTgl4.Value = clsKoneksi.NextDayOfMonth(Me.txtTgl2.Value.Date, 31)
            Me.txtPeriode1.Text = Convert.ToString(row("Periode")).Trim()
            Me.txtPeriode2.Text = Convert.ToString(Convert.ToInt32(row("Periode")) + 1)
        Else
            MsgBox("tidak ada")

        End If


    End Sub



    Private Sub btnPindah_Click(sender As Object, e As EventArgs) Handles btnPindah.Click
        ' Dim startForm As Start = CType(Me.MdiParent, Start)

        Dim cTgl As String = Me.txtTgl1.Value.Date.ToString("yyyy-MM-dd")
        Dim text As String = Me.txtTgl2.Value.Date.ToString("yyyy-MM-dd")
        Dim text2 As String = Me.txtTgl3.Value.Date.ToString("yyyy-MM-dd")
        Dim text3 As String = Me.txtTgl4.Value.Date.ToString("yyyy-MM-dd")
        Dim text4 As String = Me.txtTgl1.Value.Date.ToString("yyyy-MM-dd") & " - " & Me.txtTgl2.Value.Date.ToString("yyyy-MM-dd")

        Dim cPeriode As String = ""
        Dim num As Integer = Convert.ToInt32(Me.txtPeriode2.Text)


        Dim cUsername As String = "Admin"

        Dim d As Decimal = 0
        Dim num3 As Decimal = 0

        Me.Cursor = Cursors.WaitCursor
        Dim text5 As String = clsKoneksi.ReturnComboBoxValue("Select AccCode From gl_Coa Where AccName ='" & cmbLR.Text.Trim & "'", 1)

        Dim dataTable As New DataTable()
        Dim query As String = "Select Departemen From gl_departemen Order By Departemen"

        Dim tDs As DataSet = clsKoneksi.selectCommand(1, query)

        If tDs IsNot Nothing AndAlso tDs.Tables.Count > 0 Then
            dataTable = tDs.Tables(0).Copy()
        End If
        tDs.Tables.Clear()
        Dim array() As String = {}
        If dataTable.Rows.Count > 0 Then
            ReDim array(dataTable.Rows.Count - 1)

            For i As Integer = 0 To dataTable.Rows.Count - 1
                array(i) = Convert.ToString(dataTable.Rows(i)("Departemen")).Trim()
            Next
        End If

        Dim text6 As String = " SLD" & Me.txtTgl1.Value.Date.ToString("dd-MM-yyyy")
        Dim arg As String = " TTP%"
        query = "Select gl_coa.AccCode As NoAkun, gl_coa.AccName As Nama, gl_coa.AccDbCr As NorBalance, gl_coatype.Alokasi, " &
                "CAST(0 AS DECIMAL(18,2)) As sAwalD,CAST(0 AS DECIMAL(18,2)) As sAwalK, CAST(0 AS DECIMAL(18,2)) As MutasiD, CAST(0 AS DECIMAL(18,2)) As MutasiK, CAST(0 AS DECIMAL(18,2)) As sAkhirD,CAST(0 AS DECIMAL(18,2)) As sAkhirK " &
                "From gl_coa Left Join gl_coaType On gl_coa.CoaType=gl_coaType.CoaType " &
                "Order By gl_coa.AccCode"
        Dim tds_NeracaSaldo As DataSet = clsKoneksi.selectCommand(1, query)
        Dim dtNeracaSaldo As DataTable = tds_NeracaSaldo.Tables(0).Copy()
        If tds_NeracaSaldo IsNot Nothing AndAlso tds_NeracaSaldo.Tables.Count > 0 Then

            Dim saldoDebet As Decimal = 0D
            Dim saldoKredit As Decimal = 0D
            For Each row As DataRow In tds_NeracaSaldo.Tables(0).Rows
                Dim cAccCode As String = Convert.ToString(row("NoAkun")).Trim()
                Dim text7 As String = Convert.ToString(row("NorBalance")).Trim()
                Dim saldo As Decimal = clsKoneksi.cal_Saldo(1, txtTgl1.Value.Date, txtTgl2.Value.Date, cAccCode, text7, "0", "Z", "And gl_Journal.Ref ='" & text6 & "'")


                If text7 = "Debet" Then
                    row("sAwalD") = saldo
                Else
                    row("sAwalK") = saldo
                End If

                saldo = clsKoneksi.cal_Saldo(1, txtTgl1.Value.Date, txtTgl2.Value.Date, cAccCode, text7, "0", "Z", "And gl_journal.Ref <>'" & text6 & "' And gl_Journal.Ref Not Like '" & arg & "'")
                If text7 = "Debet" Then
                    row("MutasiD") = saldo

                Else
                    row("MutasiK") = saldo
                End If

                If Convert.ToDecimal(row("sAwalD")) = 0 AndAlso
                   Convert.ToDecimal(row("sAwalK")) = 0 AndAlso
                   Convert.ToDecimal(row("MutasiD")) = 0 AndAlso
                   Convert.ToDecimal(row("MutasiK")) = 0 Then

                    row.Delete()

                ElseIf text7 = "Debet" Then

                    Dim saldoAkhir As Decimal =
                        Convert.ToDecimal(row("sAwalD")) -
                        Convert.ToDecimal(row("sAwalK")) +
                        Convert.ToDecimal(row("MutasiD")) -
                        Convert.ToDecimal(row("MutasiK"))

                    saldoAkhir = Math.Round(saldoAkhir, 2, MidpointRounding.AwayFromZero)

                    row("sAkhirD") = saldoAkhir
                    d += saldoAkhir   ' ← GRAND TOTAL

                Else ' Kredit
                    Dim saldoAkhir As Decimal =
                        Convert.ToDecimal(row("sAwalK")) -
                        Convert.ToDecimal(row("sAwalD")) +
                        Convert.ToDecimal(row("MutasiK")) -
                        Convert.ToDecimal(row("MutasiD"))

                    saldoAkhir = Math.Round(saldoAkhir, 2, MidpointRounding.AwayFromZero)

                    row("sAkhirK") = saldoAkhir
                    num3 += saldoAkhir ' ← GRAND TOTAL
                End If
            Next
            tds_NeracaSaldo.Tables(0).AcceptChanges()

            Console.WriteLine("SaldoAkhirDebet=" & d)
            Console.WriteLine("SaldoAkhirKredit=" & num3)
            If tds_NeracaSaldo IsNot Nothing AndAlso tds_NeracaSaldo.Tables.Count > 0 Then

                Dim tampilLaporan As New rpt_glNeracaSaldo

                ds = New DataSet()
                Dim dt As DataTable = tds_NeracaSaldo.Tables(0).Copy()
                ds.Tables.Add(dt)
                tampilLaporan.Database.Tables("gl_NeracaSaldo").SetDataSource(ds.Tables(0))

                frmPreviewLaporan.rptView.ReportSource = tampilLaporan
                frmPreviewLaporan.rptView.ShowGroupTreeButton = False
                frmPreviewLaporan.rptView.ShowRefreshButton = False
                frmPreviewLaporan.rptView.Refresh()
                frmPreviewLaporan.StartPosition = FormStartPosition.CenterScreen
                frmPreviewLaporan.WindowState = FormWindowState.Maximized
                frmPreviewLaporan.ShowDialog()


                Cursor = Cursors.Default
                If d <> num3 Then

                    MessageBox.Show("Grand Total Debet & Grand Total Kredit Tidak Sama, Proses Pindah Saldo diBatalkan...!!!",
                                    "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If

                Dim text8 As String = ""
                Dim dataTable2 As New DataTable()

                Dim dialogResult As DialogResult =
                    MessageBox.Show("Proses Pindah Saldo Akuntansi Akan diLanjutkan, Klik No Untuk Batal...!!!",
                                    "Perhatian", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dialogResult = dialogResult.No Then
                    Exit Sub
                End If

                If txtPeriode1.Text.Trim() = "" OrElse txtPeriode2.Text.Trim() = "" Then
                    MessageBox.Show("Periode Akuntansi Belum Lengkap, Periksa Kembali...!!!",
                                    "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If

                ' ====== TUTUP BUKU (DESEMBER) ======
                If txtTgl2.Value.Month = 12 Then

                    query = "Select gl_coa.AccCode As NoAkun, gl_coatype.AccDBCR " &
                            "From gl_coa Left Join gl_coatype On gl_coa.CoaType=gl_coatype.CoaType " &
                            "Where gl_coatype.Alokasi = 'Laba Rugi'"

                    tDs = clsKoneksi.selectCommand(1, query)
                    If tDs IsNot Nothing AndAlso tDs.Tables.Count > 0 Then
                        dataTable2 = tDs.Tables(0)
                    End If

                    If dataTable2.Rows.Count > 0 Then
                        text6 = " TTP" & txtTgl2.Value.ToString("dd-MM-yyyy")
                        text8 = "TTP BUKU PER " & txtTgl1.Value.ToString("dd-MM-yyyy") &
                                    " s/d " & txtTgl2.Value.ToString("dd-MM-yyyy")

                        query = "Delete From gl_journal Where Ref = '" & text6 & "'"
                        clsKoneksi.deleteCommand(1, query)

                        query = "Insert Into gl_journal "
                        Dim namaKolom As String() = {"Tgl", "Ref", "Person", "Keterangan", "Jenis", "Posting", "TglUbah", "Username"}
                        Dim isiKolom As Object() = {text, text6, "-", text8, "C", 1, text4, "Ridho"}
                        clsKoneksi.insertCommand(1, query, namaKolom, isiKolom)


                        For Each r As DataRow In dataTable2.Rows
                            Dim text9 As String = r("NoAkun").ToString().Trim()
                            Dim text10 As String = r("AccDBCR").ToString().Trim()

                            For i As Integer = 0 To array.Length - 1
                                Dim num5 As Decimal = clsKoneksi.cal_Saldo(1, txtTgl1.Value.Date, txtTgl2.Value.Date, text9, text10, array(i), array(i), "")

                                If num5 <> 0 Then
                                    If text10 = "Debet" Then

                                        query = "Insert Into gl_journaldetail "
                                        Dim namaKolom2 As String() = {"Ref", "AccCode", "Departemen", "Debet", "Kredit", "Keterangan", "Username"}
                                        Dim isiKolom2 As Object() = {text6, text9, array(i), 0, num5, text8}
                                        clsKoneksi.insertCommand(1, query, namaKolom2, isiKolom2)

                                    Else

                                        query = "Insert Into gl_journaldetail "
                                        Dim namaKolom2 As String() = {"Ref", "AccCode", "Departemen", "Debet", "Kredit", "Keterangan", "Username"}
                                        Dim isiKolom2 As Object() = {text6, text9, array(i), num5, 0, text8}
                                        clsKoneksi.insertCommand(1, query, namaKolom2, isiKolom2)

                                    End If

                                End If
                            Next
                        Next
                    End If
                End If

                ' ====== PINDAH SALDO ======
                text6 = " SLD" & txtTgl3.Value.ToString("dd-MM-yyyy")
                text8 = "PINDAHAN SALDO DARI PERIODE : " & txtTgl1.Value.ToString("dd-MM-yyyy") & " s/d " & txtTgl2.Value.ToString("dd-MM-yyyy")

                query = "Delete From gl_journal Where Ref = '" & text6 & "'"
                clsKoneksi.deleteCommand(1, query)

                query = "Insert Into gl_journal "
                Dim namaKolom3 As String() = {"Tgl", "Ref", "Person", "Keterangan", "Jenis", "Posting", "TglUbah", "Username"}
                Dim isiKolom3 As Object() = {text2, text6, "Pindah Saldo", text8, "C", 1, Now.Date, "Ridho"}
                clsKoneksi.insertCommand(1, query, namaKolom3, isiKolom3)


                For Each row As DataRow In tds_NeracaSaldo.Tables(0).Rows
                    Dim text11 As String = Convert.ToString(row("NoAkun")).Trim()
                    Dim text12 As String = Convert.ToString(row("NorBalance")).Trim()

                    'debet
                    Dim num5 As Decimal = 0
                    'Kredit
                    Dim num6 As Decimal = 0

                    For i As Integer = 0 To array.Length - 1
                        If text12 = "Debet" Then
                            num5 = clsKoneksi.cal_Saldo(1, txtTgl1.Value.Date, txtTgl2.Value.Date, text11, text12, array(i), array(i), "")
                        Else
                            num6 = clsKoneksi.cal_Saldo(1, txtTgl1.Value.Date, txtTgl2.Value.Date, text11, text12, array(i), array(i), "")
                        End If
                        If num5 <> 0 OrElse num6 <> 0 Then

                            query = "Insert Into gl_journaldetail "
                            Dim namaKolom4 As String() = {"Ref", "AccCode", "Debet", "Kredit", "Keterangan", "Departemen"}
                            Dim isiKolom4 As Object() = {text6, text11, num5, num6, text8, array(i)}


                            '"Insert Into gl_JournalDetail (Ref,AccCode,Debet,Kredit,Keterangan,Departemen) Values " &
                            '"('" & text7 & "','" & accCode & "'," & debet & "," & kredit & ",'" & text9 & "','" & array(i) & "')"

                            If txtTgl2.Value.Month <> 12 OrElse row("Alokasi").ToString().Trim() <> "Laba Rugi" Then
                                clsKoneksi.insertCommand(1, query, namaKolom4, isiKolom4)
                            End If
                        End If
                    Next
                Next

                If Me.txtTgl2.Value.Month = 12 Then
                    For i As Integer = 0 To array.Length - 1

                        query = "Select IfNull(Sum(gl_periodedetail.LabaRugi),0) LabaDThn " &
                            "From gl_periode " &
                            "Left Join gl_periodedetail On gl_periode.Periode=gl_periodedetail.Periode " &
                            "Where Year(gl_periode.Tgl) = " & Me.txtTgl1.Value.Year & " And gl_periodedetail.Departemen = '" & array(i) & "' " &
                            "Group By gl_periodedetail.Departemen"
                        tDs.Tables.Clear()
                        tDs = clsKoneksi.selectCommand(1, query)

                        If tDs IsNot Nothing AndAlso tDs.Tables.Count > 0 AndAlso tDs.Tables(0).Rows.Count > 0 Then

                            Dim num7 As Decimal = Convert.ToDecimal(tDs.Tables(0).Rows(0)("LabaDThn"))

                            If num7 <> 0 Then
                                query = "Insert Into gl_journaldetail "
                                Dim namaKolom4 As String() = {"Ref", "AccCode", "Departemen", "Debet", "Kredit", "Keterangan"}
                                Dim isiKolom4 As Object() = {text6, text5, array(i), 0, num7, text8}
                                clsKoneksi.insertCommand(1, query, namaKolom4, isiKolom4)
                            End If
                        End If


                    Next
                End If
                query = "Update gl_periode Set Aktif = 0,Tutup=1"
                clsKoneksi.update(1, query)

                query = "Insert Into gl_periode "
                Dim namaKolom5 As String() = {"Periode", "Tgl", "Tgl1", "Aktif", "TglUbah", "Username"}
                Dim isiKolom5 As Object() = {num, text2, text3, 1, Now.Date, "Ridho"}
                clsKoneksi.insertCommand(1, query, namaKolom5, isiKolom5)

                MessageBox.Show("Proses Pindah Saldo Akuntansi Selesai...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
            Else
                MessageBox.Show("Data Tidak Ditemukan, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If

        Else
            MessageBox.Show("Data Tidak Ditemukan, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

        Me.Cursor = Cursors.Default


    End Sub
End Class