Imports MySql.Data.MySqlClient

Public Class frmSetupCoaTipe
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

    Private Sub frmSetupCoaTipe_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.F1
                Dim f As New frnCari()
                cariSetupCoaTipe(txtTipe.Text.Trim, f.dgv)
                f.HitungTotalHalaman(txtTipe.Text.Trim, HitungTotalCoaTipe(txtTipe.Text.Trim))
                f.FormPemanggil = Me
                f.Modecari = "SetupCoaType"
                f.ShowDialog()
        End Select
    End Sub
    Private Sub frmSetupCoaTipe_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click


        Dim f As New frnCari()
        cariSetupCoaTipe(txtTipe.Text.Trim, f.dgv)
        f.HitungTotalHalaman(txtTipe.Text.Trim, HitungTotalCoaTipe(txtTipe.Text.Trim))
        f.FormPemanggil = Me
        f.Modecari = "SetupCoaType"
        f.ShowDialog()

    End Sub

    Function TampilQueryCoaTipe(ByVal arg As String, ByVal page As Integer, ByVal size As Integer) As String


        Dim offset As Integer = (page - 1) * size
        Dim q As String = "Select CoaType As 'Tipe Perkiraan', AccGroup As 'Group Perkiraan', Alokasi, AccDBCR From gl_coatype " &
         "Where CoaType Like '%" & arg & "%' " &
         "Order By CoaType " &
         "LIMIT " & size & " OFFSET " & offset

        Return q
    End Function

    Function HitungTotalCoaTipe(ByVal arg As String) As Integer
        Dim q As String

        q = "SELECT COUNT(*) FROM gl_coatype WHERE CoaType Like '%" & arg & "%'"

        Return clsKoneksi.scalarCommand(1, q)
    End Function

    Public Sub cariSetupCoaTipe(ByVal arg As String, dgv As Windows.Forms.DataGridView)

        Try
            ' Dim arg As String = If(Me.txtTipe.Text.Trim() = "", "%", "%" & Me.txtTipe.Text.Trim() & "%")

            Dim currentPage As Integer = 1
            Dim pageSize As Integer = 30
            dgv.Columns.Clear()
            With dgv.Columns
                .Add("CoaType", "Tipe Perkiraan")
                .Add(" AccGroup", "Group Perkiraan")
                .Add("Alokasi", "Alokasi")
                .Add("AccDBCR", "AccDBCR")
            End With
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

            Dim query As String = TampilQueryCoaTipe(arg, currentPage, pageSize)
            clsKoneksi.ShowData(1, query, dgv)



        Catch ex As Exception
            MessageBox.Show("Error Message (1) : " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Hand)
        End Try
    End Sub

    Sub cariData(ByVal id As String)
        Try

            txtTipe.Text = id.Trim
            query = "Select AccGroup, Alokasi, AccDBCR, AccNum, TglUbah, Username From gl_coatype Where CoaType='" & id & "'"
            Dim tDs As DataSet
            tDs = clsKoneksi.selectCommand(1, query)
            If tDs.Tables(0).Rows.Count > 0 Then
                Dim row As DataRow = tDs.Tables(0).Rows(0)

                cmbGroup.Text = Convert.ToString(row("AccGroup"))
                cmbDBCR.Text = Convert.ToString(row("AccDBCR"))
                cmbAlokasi.Text = Convert.ToString(row("Alokasi"))
                txtAccNum.Text = Convert.ToString(row("AccNum"))
                dtpTglUbah.Text = Format(Convert.ToDateTime(row("TglUbah")), "dd MMM yyyy")
                txtUsername.Text = Convert.ToString(row("Username"))
            Else
                cmbGroup.Text = ""
                cmbDBCR.Text = ""
                cmbAlokasi.Text = ""
                txtAccNum.Text = "0"
            End If

        Catch ex As Exception
            MessageBox.Show("Error Message (1) : " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Hand)
        End Try
    End Sub

    Private Sub not_edit(sender As Object, e As KeyPressEventArgs) Handles cmbGroup.KeyPress, cmbDBCR.KeyPress, cmbAlokasi.KeyPress
        e.Handled = True
    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        txtTipe.Text = ""
        cmbGroup.Text = ""
        cmbDBCR.Text = ""
        cmbAlokasi.Text = ""
        txtAccNum.Text = 0
        txtUsername.Text = "Admin"
        dtpTglUbah.Text = ""
       
        txtTipe.Focus()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        'Try
        If Me.txtTipe.Text.Trim() = "" Then
            MessageBox.Show("Tipe Perkiraan Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.txtTipe.Focus()

        ElseIf Me.cmbGroup.Text.Trim() = "" Then
            MessageBox.Show("Group Perkiraan Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        ElseIf Me.cmbAlokasi.Text.Trim() = "" Then
            MessageBox.Show("Alokasi Perkiraan Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        ElseIf Me.cmbDBCR.Text.Trim() = "" Then
            MessageBox.Show("Debet/Kredit Perkiraan Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

        Else
            Dim text As String = Me.txtTipe.Text.Trim()
            Dim text2 As String = Me.cmbGroup.Text.Trim()
            Dim text3 As String = Me.cmbDBCR.Text.Trim()
            Dim text4 As String = Me.cmbAlokasi.Text.Trim()
            Dim num As Integer = Convert.ToInt32(Me.txtAccNum.Text)
            Dim text5 As String = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            Dim cUsername As String = "Admin"
            Dim flag As Boolean = False
            query = "Select CoaType From gl_coatype Where CoaType ='" & text & "'"
            Dim tDs As DataSet
            tDs = clsKoneksi.selectCommand(1, query)
            If tDs.Tables(0).Rows.Count > 0 Then
                flag = True
                Dim dialogResult As DialogResult = MessageBox.Show("Yakin Data Ini Akan diUpdate, Klik No Untuk Batal...!!!",
                            "Perhatian", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If dialogResult = dialogResult.No Then
                    Return
                End If

            End If

            Try
                If flag Then

                    Dim myQuery3 As String = "Update gl_coatype Set "
                    Dim namaKolom3 As String() = {"AccGroup", "Alokasi", "AccDBCR", "AccNum", "TglUbah", "Username"}
                    Dim isiKolom3 As Object() = {text2, text4, text3, num, text5, cUsername}
                    Dim kondisi3 As String = " Where CoaType=@Kode "
                    Dim namaKolom31 As String() = {"Kode"}
                    Dim isiKolom31 As Object() = {text}
                    clsKoneksi.updateCommand(1, myQuery3, namaKolom3, isiKolom3, kondisi3, namaKolom31, isiKolom31, 1)

                    '
                Else
                    
                    query = "Insert Into gl_coatype "
                    Dim namaKolom As String() = {"CoaType", "AccGroup", "Alokasi", "AccDBCR", "AccNum", "TglUbah", "Username"}
                    Dim isiKolom As Object() = {text, text2, text4, text3, num, text5, cUsername}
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
        If Me.txtTipe.Text.Trim() = "" Then
            MessageBox.Show("Tipe Perkiraan Belum Lengkap, Periksa Kembali...!!!",
                            "Perhatian",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation)
            Me.txtTipe.Focus()
        Else
            Dim arg As String = Me.txtTipe.Text.Trim()
            query = "Select CoaType From gl_coatype Where CoaType ='" & arg & "'"
            Dim tDs As DataSet
            tDs = clsKoneksi.selectCommand(1, query)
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
                query = "Delete From gl_coatype Where CoaType='" & arg & "'"
                clsKoneksi.deleteCommand(1, query)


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
        Close()
    End Sub

    Private Sub txtTipe_Leave(sender As Object, e As EventArgs) Handles txtTipe.Leave
        cariData(txtTipe.Text)
    End Sub

    Private Sub txtTipe_TextChanged(sender As Object, e As EventArgs) Handles txtTipe.TextChanged

    End Sub
End Class