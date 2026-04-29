Public Class frmSetupDepartemen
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

    Private Sub frmSetupDepartemen_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.F1
                Dim f As New frnCari()
                cariSetupDepartemen(txtDepartemen.Text.Trim, f.dgv)
                f.HitungTotalHalaman(txtDepartemen.Text.Trim, HitungTotalDepart(txtDepartemen.Text.Trim))
                f.FormPemanggil = Me
                f.Modecari = "SetupDepartemen"
                f.ShowDialog()
        End Select
    End Sub
    Private Sub frmSetupDepartemen_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True
    End Sub

    Sub cariSetupDepartemen(ByVal arg As String, dgv As Windows.Forms.DataGridView)

        Try
            ' Dim arg As String = If(Me.txtTipe.Text.Trim() = "", "%", "%" & Me.txtTipe.Text.Trim() & "%")

            Dim currentPage As Integer = 1
            Dim pageSize As Integer = 30
            dgv.Columns.Clear()
            With dgv.Columns
                .Add("Departemen", "Departemen")
                .Add("Keterangan", "Keterangan")
                .Add("TglUbah", "Date/Time")
                .Add("Username", "Operator ID")
            End With
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            Dim query As String = TampilQueryDepertemen(arg, currentPage, pageSize)
            clsKoneksi.ShowData(1, query, dgv)



        Catch ex As Exception
            MessageBox.Show("Error Message (1) : " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Hand)
        End Try
    End Sub

    Function TampilQueryDepertemen(ByVal arg As String, ByVal page As Integer, ByVal size As Integer) As String


        Dim offset As Integer = (page - 1) * size
        Dim q As String = "Select Departemen,Keterangan,TglUbah As 'Date/Time',Username As 'Operator ID' From gl_departemen " &
         "Where Departemen Like '%" & arg & "%' " &
         "Order By Departemen " &
         "LIMIT " & size & " OFFSET " & offset

        Return q
    End Function

    Function HitungTotalDepart(ByVal arg As String) As Integer
        Dim q As String

        q = "SELECT COUNT(*) FROM gl_departemen WHERE Departemen Like '%" & arg & "%'"

        Return clsKoneksi.scalarCommand(1, q)
    End Function



    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim f As New frnCari()
        cariSetupDepartemen(txtDepartemen.Text.Trim, f.dgv)
        f.HitungTotalHalaman(txtDepartemen.Text.Trim, HitungTotalDepart(txtDepartemen.Text.Trim))
        f.FormPemanggil = Me
        f.Modecari = "SetupDepartemen"
        f.ShowDialog()
    End Sub

    Sub cariData(ByVal id As String)
        Try

            txtDepartemen.Text = id.Trim
            query = "Select Departemen,Keterangan,TglUbah,Username From gl_departemen Where Departemen='" & id & "'"
            Dim tDs As DataSet
            tDs = clsKoneksi.selectCommand(1, query)
            If tDs.Tables(0).Rows.Count > 0 Then
                Dim row As DataRow = tDs.Tables(0).Rows(0)

                txtDepartemen.Text = Convert.ToString(row("Departemen"))
                txtKet.Text = Convert.ToString(row("Keterangan"))
                dtpTglUbah.Text = Format(Convert.ToDateTime(row("TglUbah")), "dd MMM yyyy")
                txtUsername.Text = Convert.ToString(row("Username"))

            Else

                txtDepartemen.Text = ""
                txtKet.Text = ""
                txtUsername.Text = ""
            End If

        Catch ex As Exception
            MessageBox.Show("Error Message (1) : " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        txtDepartemen.Text = ""
        txtKet.Text = ""
        txtUsername.Text = "Admin"
        dtpTglUbah.Text = ""

    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Me.txtDepartemen.Text.Trim() = "" Then
            MessageBox.Show("Departemen Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtDepartemen.Focus()

        Else
            Dim text As String = Me.txtDepartemen.Text.Trim()
            Dim text2 As String = Me.txtKet.Text.Trim()
            Dim text3 As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            Dim cUsername As String = "Admin"
            Dim flag As Boolean = False

            ' Cek apakah data sudah ada
            query = "Select Departemen From gl_departemen Where Departemen = '" & text & "'"
            Dim tDs As DataSet = clsKoneksi.selectCommand(1, query)

            If tDs.Tables(0).Rows.Count > 0 Then
                flag = True
                Dim dialogResult As DialogResult =
                    MessageBox.Show("Yakin Data Ini Akan diUpdate, Klik No Untuk Batal...!!!",
                                    "Perhatian", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                If dialogResult = dialogResult.No Then
                    Return
                End If
            End If

            Try
                If flag Then
                    ' UPDATE
                    Dim myQuery As String = "Update gl_departemen Set "
                    Dim namaKolom As String() = {"Keterangan", "TglUbah", "Username"}
                    Dim isiKolom As Object() = {text2, text3, cUsername}
                    Dim kondisi As String = " Where Departemen=@Departemen "
                    Dim namaKondisi As String() = {"Departemen"}
                    Dim isiKondisi As Object() = {text}

                    clsKoneksi.updateCommand(1, myQuery,namaKolom, isiKolom, kondisi, namaKondisi, isiKondisi, 1)
                Else
                    ' INSERT
                    query = "Insert Into gl_departemen "
                    Dim namaKolom As String() =
                        {"Departemen", "Keterangan", "TglUbah", "Username"}
                    Dim isiKolom As Object() =
                        {text, text2, text3, cUsername}

                    clsKoneksi.insertCommand(1, query, namaKolom, isiKolom)
                End If

                MessageBox.Show("Data berhasil disimpan.",
                                "Informasi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)

                Me.btnBaru_Click(Nothing, Nothing)

            Catch ex As Exception
                MessageBox.Show("Error Message (2) : " & ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            End Try
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If Me.txtDepartemen.Text.Trim() = "" Then
            MessageBox.Show("Departemen Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation)
            Me.txtDepartemen.Focus()

        Else
            Dim arg As String = Me.txtDepartemen.Text.Trim()

            ' Cek data
            query = "Select Departemen From gl_departemen Where Departemen ='" & arg & "'"
            Dim tDs As DataSet = clsKoneksi.selectCommand(1, query)

            If tDs.Tables(0).Rows.Count > 0 Then
                Dim dialogResult As DialogResult =
                    MessageBox.Show("Yakin Data Ini Akan diHapus, Klik No Untuk Batal...!!!",
                                    "Perhatian",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Question)

                If dialogResult = dialogResult.No Then
                    Return
                End If
            End If

            Try
                ' DELETE
                query = "Delete From gl_Departemen Where Departemen='" & arg & "'"
                clsKoneksi.deleteCommand(1, query)

                ' MESSAGE BERHASIL
                MessageBox.Show("Data berhasil dihapus.",
                                "Informasi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information)

                Me.btnBaru_Click(Nothing, Nothing)

            Catch ex As Exception
                MessageBox.Show("Error Message (2) : " & ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Hand)
            End Try
        End If
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        Me.Close()
    End Sub
End Class