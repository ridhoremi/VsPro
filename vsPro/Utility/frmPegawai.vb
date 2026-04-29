Public Class frmPegawai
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

    Private Sub frmPegawai_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

    End Sub
    Private errProvider As New ErrorProvider()
    Private Function CekIput(ByVal pilihan As Integer)
        errProvider.SetError(txtIdPegawai, "")
        If txtIdPegawai.Text = "" Then
            MessageBox.Show("ID Pegawai tidak boleh kosong, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            errProvider.SetError(txtIdPegawai, "ID.Pegawai Belum di isi")
            txtIdPegawai.Focus()
            Return False
        End If

        errProvider.SetError(txtIdPegawai, "")
        If txtNamaPegawai.Text = "" Then
            MessageBox.Show("Nama Pegawai tidak boleh kosong, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            errProvider.SetError(txtNamaPegawai, "Nama.Pegawai Belum di isi")
            txtNamaPegawai.Focus()
            Return False
        End If


        errProvider.SetError(cmbJabatan, "")
        If cmbJabatan.Text = "" Then
            MessageBox.Show("Jabatan tidak boleh kosong, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            errProvider.SetError(cmbJabatan, "Jabatan Pegawai Belum di isi")
            cmbJabatan.Focus()
            Return False
        End If

        errProvider.SetError(txtUsername, "")
        If txtUsername.Text = "" Then
            MessageBox.Show("Username tidak boleh kosong, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            errProvider.SetError(txtUsername, "Username Belum di isi")
            txtUsername.Focus()
            Return False
        End If

        If pilihan = 1 Then
            errProvider.SetError(txtPassword, "")
            If txtPassword.Text = "" Then
                MessageBox.Show("Password tidak boleh kosong, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                errProvider.SetError(txtPassword, "Password Belum di isi")
                txtPassword.Focus()
                Return False
            End If

            errProvider.SetError(txtRePassword, "")
            If txtRePassword.Text = "" Then
                MessageBox.Show("Re Password tidak boleh kosong, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                errProvider.SetError(txtRePassword, " RePassword Belum di isi")
                txtRePassword.Focus()
                Return False
            End If
            If txtRePassword.Text <> txtPassword.Text Then
                MessageBox.Show("Password dan RePassword tidak Sama, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Return False
            End If
        End If
        Return True
    End Function
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Dim tds As DataSet = Nothing
        query = "Select * from pegawai where Nip='" & txtIdPegawai.Text & "'"
        tds = clsKoneksi.selectCommand(1, query)
        If tds.Tables(0).Rows.Count > 0 Then

            Dim username As String
            If Not CekIput(0) Then
                Return
            End If

            username = tds.Tables(0).Rows(0).Item("Username")
            If username <> txtUsername.Text Then

                If txtUsername.Text = "" Then
                    MessageBox.Show("Username tidak boleh kosong, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    errProvider.SetError(txtUsername, "Username Belum di isi")
                    txtUsername.Focus()
                    Return
                End If
                tds.Tables.Clear()

                query = "Select Username From pegawai where Username='" & txtUsername.Text & "'"
                tds = clsKoneksi.selectCommand(1, query)
                If tds.Tables(0).Rows.Count > 0 Then
                    MessageBox.Show("Username Sudah Digunakan !", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    errProvider.SetError(txtUsername, "Username Sudah Dipakai")
                    Return
                End If
            End If

            Dim myQuery3 As String = "Update pegawai Set "
            Dim namaKolom3 As String() = {"Username", "namaPeg", "jabatan"}
            Dim isiKolom3 As Object() = {txtUsername.Text, txtNamaPegawai.Text}
            Dim kondisi3 As String = " Where Nip=@id "
            Dim namaKolom31 As String() = {"id"}
            Dim isiKolom31 As Object() = {txtIdPegawai.Text.Trim()}
            clsKoneksi.updateCommand(1, myQuery3, namaKolom3, isiKolom3, kondisi3, namaKolom31, isiKolom31, 1)
            MessageBox.Show("Data berhasil di Ubah ", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            '  btnBaru_Click(Nothing, Nothing)

        Else

            If Not CekIput(1) Then
                Return
            End If
            tds.Tables.Clear()

            query = "Select Username From pegawai where Username='" & txtUsername.Text & "'"
            tds = clsKoneksi.selectCommand(1, query)
            If tds.Tables(0).Rows.Count > 0 Then

                MessageBox.Show("Username Sudah Digunakan !", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                errProvider.SetError(txtUsername, "Username Sudah Dipakai")
                Return

            Else

                query = "Insert Into pegawai "
                Dim namaKolom As String() = {"Nip", "namaPeg", "jabatan", "Username", "Password"}
                Dim isiKolom As Object() = {txtIdpegawai.Text, txtNamaPegawai.Text, cmbJabatan.Text, txtUsername.Text, md5(txtPassword.Text)}
                clsKoneksi.insertCommand(1, query, namaKolom, isiKolom)

                MessageBox.Show("Data berhasil di Simpan ", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)
                btnBaru_Click(Nothing, Nothing)

            End If
        End If
    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        txtIdpegawai.Text = ""
        txtNamaPegawai.Text = ""
        cmbJabatan.Text = ""
        txtUsername.Text = ""
        txtPassword.Text = ""
        txtRePassword.Text = ""
        errProvider.Clear()
    End Sub

    Private Sub noedit(sender As Object, e As KeyPressEventArgs) Handles cmbJabatan.KeyPress
        e.Handled = True
    End Sub
End Class