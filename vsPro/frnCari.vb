Public Class frnCari
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        ControlPaint.DrawBorder(e.Graphics, Panel1.ClientRectangle, Color.LemonChiffon, ButtonBorderStyle.Solid)
    End Sub
    Public Property FormPemanggil As Form
    Private MouseIsDown As Boolean = False
    Private MouseIsDownLoc As Point = Nothing
    Public Modecari As String = ""
    Dim myQuery As String = ""
    Private currentPage As Integer = 1
    Private pageSize As Integer = 30
    Dim totalPage As Integer
    Public status As String = ""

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
    Private Sub frnCari_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

    End Sub


  
    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        timerSearch.Stop()
        timerSearch.Start()
    End Sub
    Sub HitungTotalHalaman(ByVal keyword As String, ByVal totalRecords As Integer)

        ' Total baris dari DB
        'Dim totalRecords As Integer = frmSetupCoaTipe.HitungTotalCoaTipe(keyword)

        ' Hitung total halaman
        Dim totalPages As Integer = If(totalRecords = 0, 1,
            CInt(Math.Ceiling(totalRecords / pageSize)))

        ' Tampilkan info halaman + jumlah baris
        txtTotalPage.Text =
            "Baris: " & totalRecords &
            " | Halaman: " & currentPage & " dari " & totalPages

        btnPrev.Enabled = currentPage > 1
        btnNext.Enabled = currentPage < totalPages

    End Sub

    Private Sub LoadDataByMode()

        Select Case Modecari
            Case "SetupCoaType"
                myQuery = frmSetupCoaTipe.TampilQueryCoaTipe(txtCari.Text.Trim(), currentPage, pageSize)
                clsKoneksi.ShowData(1, myQuery, Me.dgv)
                HitungTotalHalaman(txtCari.Text.Trim, frmSetupCoaTipe.HitungTotalCoaTipe(txtCari.Text))


            Case Is = "SetupDepartemen"
                myQuery = frmSetupDepartemen.TampilQueryDepertemen(txtCari.Text.Trim(), currentPage, pageSize)
                clsKoneksi.ShowData(1, myQuery, Me.dgv)
                HitungTotalHalaman(txtCari.Text.Trim, frmSetupDepartemen.HitungTotalDepart(txtCari.Text.Trim))

            Case Is = "gl_bukuBesar"
                myQuery = frmGl_bukubesar.TampilQuery(txtCari.Text.Trim(), currentPage, pageSize)
                clsKoneksi.ShowData(1, myQuery, Me.dgv)
                HitungTotalHalaman(txtCari.Text.Trim, frmGl_bukubesar.HitungTotalNoPerkiraan(txtCari.Text.Trim()))

            Case Is = "gl_lapjurnal"
                myQuery = frmGl_lapjurnal.TampilQuery(txtCari.Text.Trim(), currentPage, pageSize)
                clsKoneksi.ShowData(1, myQuery, Me.dgv)
                HitungTotalHalaman(txtCari.Text.Trim, frmGl_lapjurnal.queryTotalHalaman(txtCari.Text.Trim()))

            Case Is = "gl_coa_NoAkun"
                myQuery = frmSetupCoa.TampilQuery(txtCari.Text.Trim(), currentPage, pageSize, 1)
                clsKoneksi.ShowData(1, myQuery, Me.dgv)
                HitungTotalHalaman(txtCari.Text.Trim, frmSetupCoa.queryTotalHalaman(txtCari.Text.Trim(), 1))

            Case Is = "gl_coa_Tipe"
                myQuery = frmSetupCoa.TampilQuery(txtCari.Text.Trim(), currentPage, pageSize, 2)
                clsKoneksi.ShowData(1, myQuery, Me.dgv)
                HitungTotalHalaman(txtCari.Text.Trim, frmSetupCoa.queryTotalHalaman(txtCari.Text.Trim(), 2))
            Case Is = "gl_coa_NoSub"
                myQuery = frmSetupCoa.TampilQuery(txtCari.Text.Trim(), currentPage, pageSize, 3)
                clsKoneksi.ShowData(1, myQuery, Me.dgv)
                HitungTotalHalaman(txtCari.Text.Trim, frmSetupCoa.queryTotalHalaman(txtCari.Text.Trim(), 1))

        End Select

    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        LoadDataByMode()
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If currentPage > 1 Then
            currentPage -= 1
            LoadDataByMode()
        End If
    End Sub
    Private Sub timerSearch_Tick(sender As Object, e As EventArgs) Handles timerSearch.Tick
        timerSearch.Stop()
        currentPage = 1
        LoadDataByMode()
        
    End Sub

    Private Sub dgv_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellContentClick

    End Sub

    Private Sub dgv_CellMouseDoubleClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dgv.CellMouseDoubleClick

        Dim id As String = dgv.Rows(e.RowIndex).Cells(0).Value.ToString()
        If dgv.SelectedRows.Count > 0 Then
            'Dim id As String = dgv.Rows(e.RowIndex).Cells("CoaType").Value.ToString()

            If TypeOf FormPemanggil Is frmSetupCoaTipe Then
                Dim frm As frmSetupCoaTipe = CType(FormPemanggil, frmSetupCoaTipe)
                frm.cariData(id)

            End If

            If TypeOf FormPemanggil Is frmSetupDepartemen Then
                Dim frm As frmSetupDepartemen = CType(FormPemanggil, frmSetupDepartemen)
                frm.cariData(id)

            End If

            If TypeOf FormPemanggil Is frmGl_bukubesar Then
                Dim frm As frmGl_bukubesar = CType(FormPemanggil, frmGl_bukubesar)
                If status = "NoPerkiraan1" Then
                    frm.txtNoAkun1.Text = id
                Elseif status = "NoPerkiraan2"
                    frm.txtNoAkun2.Text = id
                End If
            End If
            If TypeOf FormPemanggil Is frmGl_lapjurnal Then
                Dim No_bukti As String = dgv.Rows(e.RowIndex).Cells(1).Value.ToString()
                Dim frm As frmGl_lapjurnal = CType(FormPemanggil, frmGl_lapjurnal)
                If status = "NoBukti1" Then
                    frm.txtNoBukti1.Text = No_bukti
                ElseIf status = "NoBukti2" Then
                    frm.txtNoBukti2.Text = No_bukti
                End If

            End If
            If TypeOf FormPemanggil Is frmSetupCoa Then
                Dim frm As frmSetupCoa = CType(FormPemanggil, frmSetupCoa)
                If status = "NoAkun" Then
                    frm.cariDataAkun(id)
                ElseIf status = "Tipe" Then
                    frm.cariTipe(id)
                ElseIf status = "NoSub" Then
                    frm.cariNoSub(id)
                End If
            End If

            Me.Close()
        End If

    End Sub
End Class