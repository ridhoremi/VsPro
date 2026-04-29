Public Class frmLogin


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
    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None

        clsKoneksi.createNewConnectionMysql()
        txtUsername.Select()
        Dim localVersion As String = My.Application.Info.Version.ToString()
        labelLogin.Text = "Login-GL V." & localVersion
        ' CheckForUpdate()
    End Sub
    Sub login_akun()
        If clsKoneksi.loginAccount(1, txtUsername.Text, txtPassword.Text) Then

            Me.Hide()
            frmHome.Show()

        Else
            MsgBox("Gagal Masuk, Harap Perikasa kembali Username dan Password ", MsgBoxStyle.Exclamation)
            Exit Sub
        End If
    End Sub
    Private Sub txtUsername_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUsername.KeyPress, txtPassword.KeyPress
        If e.KeyChar = Convert.ToChar(13) Then
            'masuk
            Call login_akun()
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call login_akun()
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        txtUsername.Text = ""
        txtPassword.Text = ""
    End Sub
End Class