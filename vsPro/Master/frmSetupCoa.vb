Imports MySql.Data.MySqlClient

Public Class frmSetupCoa

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        ControlPaint.DrawBorder(e.Graphics, Panel1.ClientRectangle, Color.LemonChiffon, ButtonBorderStyle.Solid)
    End Sub
    Public Property FormPemanggil As Form
    Private MouseIsDown As Boolean = False
    Private MouseIsDownLoc As Point = Nothing
    Private btnBrowse As Boolean = True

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
    Private cTgl As String = ""
    Private cRef As String = ""
    Private Sub frmSetupCoa_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.FormBorderStyle = Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = True


        clsKoneksi.isiComboBox(Me.cmbDepartemen, "Select Departemen From gl_departemen Order By Departemen", 1)

        query = "Select Periode,Tgl From gl_periode Where Aktif = 1"

        Dim mySqlDataReader As MySqlDataReader = clsKoneksi.selectReaderDR(1, query)

        If mySqlDataReader.HasRows Then
            mySqlDataReader.Read()

            Me.cTgl = Convert.ToDateTime(mySqlDataReader("Tgl")).ToString("dd-MM-yyyy")
            Me.cRef = " SLD" & Convert.ToDateTime(mySqlDataReader("Tgl")).ToString("dd-MM-yyyy").Trim()

            'If Convert.ToInt32(mySqlDataReader("Periode")) <> 1 Then
            '    Me.cmbDepartemen.Enabled = False
            '    Me.txtSaldo.Enabled = False
            'End If

        End If
        mySqlDataReader.Close()
        txtOperator.Text = clsKoneksi.cUserName
        txtTime.Text = Now
    End Sub

    Private Sub btnBaru_Click(sender As Object, e As EventArgs) Handles btnBaru.Click
        Me.txtNoAkun.Text = ""
        Me.txtNama.Text = ""
        Me.txtTipe.Text = ""
        Me.txtDescri.Text = ""
        Me.cmbDBCR.Text = ""
        Me.txtSaldo.Text = 0
        Me.txtNoSub.Text = ""
        Me.txtNamaSub.Text = ""
        Me.txtOperator.Text = clsKoneksi.cUserName
        Me.txtTime.Text = Convert.ToString(DateTime.Now)
        Me.txtNoAkun.Focus()
    End Sub

    Sub cariDataAkun(ByVal arg As String)


        Dim tDs As DataSet


        query = String.Format("Select gl_coa.AccCode,gl_coa.AccName,gl_coa.CoaType,gl_coa.SubAcc,IfNull((Select AccName From gl_coa gc Where AccCode=gl_coa.SubAcc),'') As SubAccName,gl_coa.AccDbCr,gl_coa.TglUbah,gl_coa.Username,gl_coatype.AccGroup,gl_coatype.AccDbCr As defAccDbCr From gl_coa Left Join gl_coatype On gl_coa.CoaType=gl_coatype.CoaType Where gl_coa.AccCode = '{0}'", arg)
        tDs = clsKoneksi.selectCommand(1, query)
        If tDs.Tables(0).Rows.Count > 0 Then
            If tDs.Tables(0).Rows.Count > 0 Then

                Me.txtNoAkun.Text = Convert.ToString(tDs.Tables(0).Rows(0)("AccCode")).Trim()
                Me.txtNama.Text = Convert.ToString(tDs.Tables(0).Rows(0)("AccName")).Trim()
                Me.txtTipe.Text = Convert.ToString(tDs.Tables(0).Rows(0)("CoaType")).Trim()
                Me.txtDescri.Text = Convert.ToString(tDs.Tables(0).Rows(0)("AccGroup")).Trim() & " - " & Convert.ToString(tDs.Tables(0).Rows(0)("defAccDbCr")).Trim()
                Me.cmbDBCR.Text = Convert.ToString(tDs.Tables(0).Rows(0)("AccDbCr")).Trim()
                Me.txtNoSub.Text = Convert.ToString(tDs.Tables(0).Rows(0)("SubAcc")).Trim()
                Me.txtNamaSub.Text = Convert.ToString(tDs.Tables(0).Rows(0)("SubAccName")).Trim()
                Me.txtTime.Text = Convert.ToString(tDs.Tables(0).Rows(0)("TglUbah"))
                Me.txtOperator.Text = Convert.ToString(tDs.Tables(0).Rows(0)("Username"))

            Else

                Me.txtNama.Text = ""
                Me.txtTipe.Text = ""
                Me.txtDescri.Text = ""
                Me.cmbDBCR.Text = ""
                Me.txtNoSub.Text = ""
                Me.txtNamaSub.Text = ""
                Me.txtTime.Text = Convert.ToString(DateTime.Now)
                Me.txtOperator.Text = clsKoneksi.cUserName

            End If
        End If


    End Sub
    Private Sub txtNoAkun_Leave(sender As Object, e As EventArgs) Handles txtNoAkun.Leave
        cariDataAkun(txtNoAkun.Text.Trim())
    End Sub
    Function TampilQuery(arg As String, page As Integer, size As Integer, opt As Integer) As String
        ' mySqlCommand.CommandText = string.Format("Select Tgl As 'Tanggal',Ref As 'No. Bukti',Person From gl_journal Where Ref Like '{0}' Order By Tgl", arg);

        Dim offset As Integer = (page - 1) * size
        Dim q As String
        If opt = 1 Then
            q = String.Format("Select AccCode As 'No.Perkiraan',AccName As 'Nama Perkiraan',CoaType As 'Tipe Perkiraan',AccDbCr As 'Debet/Kredit', SubAcc As 'Sub Acc' From gl_coa Where (AccCode Like '%{0}%' Or AccName Like '%{1}%') Order By AccCode  LIMIT " & size & " OFFSET " & offset, arg, arg)
        ElseIf opt = 2 Then
            q = String.Format("Select CoaType As 'Tipe Perkiraan',AccGroup As 'Group Perkiraan',Alokasi,AccDBCR From gl_coatype Where CoaType Like '%{0}%' Order By CoaType  LIMIT " & size & " OFFSET " & offset, arg)
        ElseIf opt = 3 Then
            q = String.Format("Select AccCode As 'No.Perkiraan',AccName As 'Nama Perkiraan',CoaType As 'Tipe Perkiraan',AccDbCr As 'Debet/Kredit' From gl_coa Where (AccCode Like '%{0}%' Or AccName Like '%{1}%') Order By AccCode LIMIT " & size & " OFFSET " & offset, arg, arg)
        Else
            q = ""
        End If
        Console.WriteLine(q)
        Return q
    End Function
    Function queryTotalHalaman(ByVal arg As String, opt As Integer) As Integer
        Dim q As String
        If opt = 1 Then
            q = "SELECT COUNT(*) FROM gl_coa Where (AccCode Like '%" & arg & "%' Or AccName Like '%" & arg & "%')"
        ElseIf opt = 2 Then
            q = "SELECT COUNT(*) FROM gl_coatype Where CoaType Like '%" & arg & "%'"
        Else
            q = ""
        End If
        Return clsKoneksi.scalarCommand(1, q)
    End Function
    Sub tabelNoAkun(ByVal arg As String, dgv As Windows.Forms.DataGridView)

        Dim currentPage As Integer = 1
        Dim pageSize As Integer = 30
        dgv.Columns.Clear()
        With dgv.Columns
            .Add("AccCode", "No.Perkiraan")
            .Add("AccName", "Nama Perkiraan")
            .Add("CoaType", "Tipe Perkiraan")
            .Add("AccDbCr", "Debet/Kredit")
            .Add("SubAcc", "Sub Acc")
        End With
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Dim query As String = TampilQuery(arg, currentPage, pageSize, 1)
        clsKoneksi.ShowData(1, query, dgv)

    End Sub

    Sub tabelTipe(ByVal arg As String, dgv As Windows.Forms.DataGridView)

        Dim currentPage As Integer = 1
        Dim pageSize As Integer = 30
        dgv.Columns.Clear()
        With dgv.Columns
            .Add("CoaType", "Tipe Perkiraan")
            .Add("AccGroup", "Group Perkiraan")
            .Add("Alokasi", "Alokasi")
            .Add("AccDbCr", "Debet/Kredit")
        End With
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Dim query As String = TampilQuery(arg, currentPage, pageSize, 2)
        clsKoneksi.ShowData(1, query, dgv)

    End Sub

    Sub tabelNoSub(ByVal arg As String, dgv As Windows.Forms.DataGridView)

        Dim currentPage As Integer = 1
        Dim pageSize As Integer = 30
        dgv.Columns.Clear()
        With dgv.Columns
            .Add("AccCode", "No.Perkiraan")
            .Add("AccName", "Nama Perkiraan")
            .Add("CoaType", "Tipe Perkiraan")
            .Add("AccDbCr", "Debet/Kredit")
        End With
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Dim query As String = TampilQuery(arg, currentPage, pageSize, 3)
        clsKoneksi.ShowData(1, query, dgv)

    End Sub
    Sub NoAkun()

        Dim arg As String = Me.txtNoAkun.Text.Trim()
        Dim f As New frnCari()
        tabelNoAkun(arg, f.dgv)
        f.HitungTotalHalaman(arg, queryTotalHalaman(arg, 1))
        f.FormPemanggil = Me
        f.Modecari = "gl_coa_NoAkun"
        f.status = "NoAkun"
        f.ShowDialog()

    End Sub

    Sub Tipe()
        Dim arg As String = Me.txtTipe.Text.Trim()
        Dim f As New frnCari()
        tabelTipe(arg, f.dgv)
        f.HitungTotalHalaman(arg, queryTotalHalaman(arg, 2))
        f.FormPemanggil = Me
        f.Modecari = "gl_coa_Tipe"
        f.status = "Tipe"
        f.ShowDialog()
    End Sub

    Sub NoSub()
        Dim arg As String = Me.txtNoSub.Text.Trim()
        Dim f As New frnCari()
        tabelNoSub(arg, f.dgv)
        f.HitungTotalHalaman(arg, queryTotalHalaman(arg, 1))
        f.FormPemanggil = Me
        f.Modecari = "gl_coa_NoSub"
        f.status = "NoSub"
        f.ShowDialog()
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        NoAkun()
    End Sub
    Sub cariTipe(ByVal arg As String)
        Dim tDs As DataSet

        query = String.Format("Select CoaType,AccGroup,Alokasi,AccDBCR From gl_coatype Where CoaType='{0}'", arg)
        tDs = clsKoneksi.selectCommand(1, query)

        If tDs.Tables(0).Rows.Count > 0 Then
            btnBrowse = False
            Me.txtTipe.Text = Convert.ToString(tDs.Tables(0).Rows(0)("CoaType")).Trim()
            Me.txtDescri.Text = Convert.ToString(tDs.Tables(0).Rows(0)("AccGroup")) & " " & Convert.ToString(tDs.Tables(0).Rows(0)("AccDBCR"))
        Else

            Me.txtDescri.Text = ""
        End If

    End Sub

    Sub cariNoSub(ByVal arg As String)
        Dim tDs As DataSet

        query = String.Format("Select * From gl_coa Where AccCode = '{0}'", arg)
        tDs = clsKoneksi.selectCommand(1, query)

        If tDs.Tables(0).Rows.Count > 0 Then
            btnBrowse = False
            Me.txtNoSub.Text = Convert.ToString(tDs.Tables(0).Rows(0)("AccCode")).Trim()
            Me.txtNamaSub.Text = Convert.ToString(tDs.Tables(0).Rows(0)("AccName"))
        Else


            Me.txtNamaSub.Text = ""
        End If

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Tipe()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        NoSub()
    End Sub

    Private Sub btnTambah_Click(sender As Object, e As EventArgs) Handles btnTambah.Click
        Dim nilai As Integer = 0

        If Integer.TryParse(txtSaldo.Text, nilai) Then
            nilai += 1
        End If

        txtSaldo.Text = nilai.ToString()
    End Sub

    Private Sub btnMinus_Click(sender As Object, e As EventArgs) Handles btnMinus.Click
        Dim nilai As Integer = 0

        If Integer.TryParse(txtSaldo.Text, nilai) Then
            If nilai > 0 Then
                nilai -= 1
            End If
        End If

        txtSaldo.Text = nilai.ToString()
    End Sub

    Private Sub txtSaldoAwal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtSaldo.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> Chr(8) Then
            e.Handled = True
        End If
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click

        Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
        Dim cmd As New MySqlCommand()
        cmd.Connection = conn

        If conn.State <> ConnectionState.Open Then
            conn.Open()
        End If

       

        Me.Cursor = Cursors.WaitCursor
        Dim ds_global As New ds_global
        Dim dataTable As New DataTable

        Dim arg As String = ""
        Dim arg2 As String = ""
     
        cmd.CommandText = "Select Tgl,Tgl1 From gl_periode Where Aktif = 1"
        Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
            If mySqlDataReader.Read() Then
                arg = Convert.ToDateTime(mySqlDataReader("Tgl")).ToString("yyyy-MM-dd")
                arg2 = Convert.ToDateTime(mySqlDataReader("Tgl1")).ToString("yyyy-MM-dd")
            End If
            ' dataTable.Load(mySqlDataReader)
        End Using

        cmd.CommandText = String.Format("Select Ref From gl_journal Where Tgl Between '{0}' And '{1}'", arg, arg2)
        dataTable.Clear()
        Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
            dataTable.Load(mySqlDataReader)
        End Using

        If dataTable.Rows.Count > 0 Then
            For Each dataRow As DataRow In dataTable.Rows
                Dim text As String = Convert.ToString(dataRow("Ref")).Trim()

                cmd.CommandText = String.Format("Select IfNull(Sum(Debet),0) As Debet, IfNull(Sum(Kredit),0) As Kredit From gl_journaldetail Where Ref = '{0}'", text)
                Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
                    If mySqlDataReader.HasRows Then
                        mySqlDataReader.Read()

                        If Convert.ToDecimal(mySqlDataReader("Debet")) <> Convert.ToDecimal(mySqlDataReader("Kredit")) Then


                            cmd.CommandText = String.Format("Update gl_journal Set Posting = 0 Where Ref = '{0}'", text)
                            cmd.ExecuteNonQuery()

                            MessageBox.Show("No. Bukti (" & text & ") Tidak Balance, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                          
                            Return
                        End If
                    End If
                End Using

                

                'GlobalFunction.CloseReader(MySqlDataReader, False)
            Next
        End If

        'dataTable.Dispose()
        'MySqlCommand.Dispose()
        'mySqlDataReader.Dispose()

        MessageBox.Show("Jurnal Umum Sudah Balance....!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Me.Cursor = Cursors.Default

    End Sub

    Private Sub btnPosting_Click(sender As Object, e As EventArgs) Handles btnPosting.Click
        Dim dialogResult As DialogResult = MessageBox.Show("Yakin Lakukan Posting Saldo Awal, Klik No Untuk Batal...!!!", "Perhatian", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If dialogResult <> dialogResult.No Then
            If txtSaldo.Enabled Then

                If txtNoAkun.Text.Trim() = "" Then
                    MessageBox.Show("No. Perkiraan Belum Lengkap, Periksa Kembali....!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                ElseIf cmbDepartemen.Text.Trim() = "" Then
                    MessageBox.Show("Departemen Belum Lengkap, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                Else
                    Dim num As Decimal = 0D
                    Dim num2 As Decimal = 0D

                    If cmbDBCR.Text.Trim() = "Debet" Then
                        num = txtSaldo.Text
                    Else
                        num2 = txtSaldo.Text
                    End If

                    Dim text As String = txtNoAkun.Text.Trim()
                    Dim text2 As String = cmbDepartemen.Text.Trim()
                    Dim text3 As String = Now.Date.ToString("yyyy-MM-dd")
                    Dim cUsername As String = clsKoneksi.cUserName

                    Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
                    Dim cmd As New MySqlCommand()
                    cmd.Connection = conn

                    If conn.State <> ConnectionState.Open Then
                        conn.Open()
                    End If

                 
                    Try
                        cmd.CommandText = String.Format("Select Tgl From gl_journal Where Ref = '{0}'", cRef)
                        Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
                            If mySqlDataReader.HasRows Then
                                If mySqlDataReader.Read() Then
                                    cmd.CommandText = String.Format("Insert Into gl_journal (Tgl,Ref,Person,Keterangan,Jenis,Posting,TglUbah,Username) Values ('{0}','{1}','{2}','{3}','{4}',{5},'{6}','{7}')",
                               cTgl, cRef, "Pindah Saldo", "", "C", 1, text3, cUsername)
                                    cmd.ExecuteNonQuery()
                                End If
                            End If
                        End Using

                        cmd.CommandText = String.Format("Delete From gl_journaldetail Where Ref = '{0}' And AccCode = '{1}' And Departemen = '{2}'", cRef, text, text2)
                        cmd.ExecuteNonQuery()

                        cmd.CommandText = String.Format("Insert Into gl_journaldetail (Ref,AccCode,Debet,Kredit,Keterangan,Departemen) Values ('{0}','{1}',{2},{3},'{4}','{5}')",
                        cRef, text, num, num2, " SALDO AWAL USER INPUT", text2)
                        cmd.ExecuteNonQuery()

                        MessageBox.Show("Saldo Awal Untuk No. Perkiraan (" & text & ") Sudah diPosting...", "Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                        cmbDepartemen.Text = ""
                        txtSaldo.Text = 0D
                        cmbDepartemen.Focus()

                    Catch ex As Exception

                        MessageBox.Show("Error Message (2) : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End Try

                End If
            End If
        End If
    End Sub
    Dim errProvider As New ErrorProvider
    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Try
            errProvider.SetError(txtNoAkun, "")


            If txtNoAkun.Text.Trim() = "" Then
                MessageBox.Show("No.Akun Belum Lengkap, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                errProvider.SetError(txtNoAkun, "No.Akun Belum diIsi.")

            Else
                errProvider.SetError(txtNama, "")

                If txtNama.Text.Trim() = "" Then
                    MessageBox.Show("Nama Akun Belum Lengkap, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    errProvider.SetError(txtNama, "Nama Akun Belum diIsi.")

                ElseIf txtDescri.Text.Trim() = "" Then
                    MessageBox.Show("Tipe Perkiraan Belum Lengkap, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                ElseIf cmbDBCR.Text.Trim() = "" Then
                    MessageBox.Show("Debet/Kredit Belum Lengkap, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)

                Else
                    Dim text As String = txtNoAkun.Text.Trim()
                    Dim text2 As String = txtNama.Text.Trim()
                    Dim text3 As String = txtTipe.Text.Trim()
                    Dim text4 As String = cmbDBCR.Text.Trim()
                    Dim text5 As String = txtNoSub.Text.Trim()

                    Dim cUsername As String = clsKoneksi.cUserName
                    Dim text6 As String = Now.Date.ToString("yyyy-MM-dd")

                    Dim flag As Boolean = False

                    Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
                    Dim cmd As New MySqlCommand()
                    cmd.Connection = conn

                    If conn.State <> ConnectionState.Open Then
                        conn.Open()
                    End If

                    cmd.CommandText = String.Format("Select AccName From gl_coa Where AccCode = '{0}'", text)

                    Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
                        If mySqlDataReader.HasRows Then
                            mySqlDataReader.Read()
                            Dim dialogResult As DialogResult = MessageBox.Show("Yakin Data Ini Akan diUpdate, Klik No Untuk Batal...!!!", "Perhatian", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                            If dialogResult = dialogResult.No Then
                                Return
                            End If

                            flag = True
                        End If
                    End Using

                   

                    Try
                        If flag Then
                            cmd.CommandText = String.Format("Update gl_coa Set AccName = '{1}',CoaType = '{2}', AccDbCr = '{3}', SubAcc = '{4}',TglUbah = '{5}',Username = '{6}' Where AccCode = '{0}'",
                            text, text2, text3, text4, text5, text6, cUsername)
                        Else
                            cmd.CommandText = String.Format("Insert Into gl_coa (AccCode,AccName,CoaType,AccDbCr,SubAcc,TglUbah,Username) Values ('{0}','{1}','{2}','{3}','{4}','{5}','{6}')",
                            text, text2, text3, text4, text5, text6, cUsername)
                        End If
                        cmd.ExecuteNonQuery()
                        btnBaru_Click(Nothing, Nothing)
                    Catch ex As Exception
                        MessageBox.Show("Error Message (2) : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    End Try

                End If
            End If


        Catch ex2 As Exception
            MessageBox.Show("Error Message (1) : " & ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        Try
            errProvider.SetError(txtNoAkun, "")

            If txtNoAkun.Text.Trim() = "" Then
                MessageBox.Show("No.Akun Belum Lengkap, Periksa Kembali...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                errProvider.SetError(txtNoAkun, "No.Akun Belum diIsi.")

            Else
                Dim arg As String = txtNoAkun.Text.Trim()

                Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
                Dim cmd As New MySqlCommand()
                cmd.Connection = conn

                If conn.State <> ConnectionState.Open Then
                    conn.Open()
                End If
                cmd.CommandText = String.Format("Select AccCode From gl_coa Where AccCode = '{0}'", arg)
                Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
                    If mySqlDataReader.Read() Then
                        Dim dialogResult As DialogResult = MessageBox.Show("Yakin Data Ini Akan diHapus, Klik No Untuk Batal...!!!", "Perhatian", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

                        If dialogResult = dialogResult.No Then
                            Return
                        End If
                    End If
                End Using

                Try
                    cmd.CommandText = String.Format("Delete From gl_coa Where AccCode = '{0}'", arg)
                    cmd.ExecuteNonQuery()
                    btnBaru_Click(Nothing, Nothing)

                Catch ex As Exception

                    MessageBox.Show("Error Message (2) : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                End Try
            End If


        Catch ex2 As Exception
            MessageBox.Show("Error Message (1) : " & ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

    End Sub

    Private Sub txtTipe_Leave(sender As Object, e As EventArgs) Handles txtTipe.Leave
        cariTipe(txtTipe.Text.Trim())
    End Sub

    Private Sub txtTipe_TextChanged(sender As Object, e As EventArgs) Handles txtTipe.TextChanged

    End Sub

    Private Sub txtNoSub_Leave(sender As Object, e As EventArgs) Handles txtNoSub.Leave
        cariNoSub(txtNoSub.Text.Trim())
    End Sub

    Private Sub txtNoSub_TextChanged(sender As Object, e As EventArgs) Handles txtNoSub.TextChanged

    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        Try
            Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
            Dim cmd As New MySqlCommand()
            cmd.Connection = conn

            If conn.State <> ConnectionState.Open Then
                conn.Open()
            End If

            cmd.CommandText = "Select AccCode,AccName,CoaType From gl_coa Order By AccCode"
            Dim dt As New DataTable("gl_Coa")
            Using da As New MySqlDataAdapter(cmd)
                da.Fill(dt)
            End Using
            'Dim ds As New DataSet()
            'ds.Tables.Add(dt)
            Dim tampilLaporan As New rpt_coa
            tampilLaporan.Database.Tables("gl_coa").SetDataSource(dt)

            frmPreviewLaporan.rptView.ReportSource = tampilLaporan

            frmPreviewLaporan.rptView.ShowGroupTreeButton = False
            frmPreviewLaporan.rptView.ShowRefreshButton = False
            frmPreviewLaporan.rptView.Refresh()
            frmPreviewLaporan.StartPosition = FormStartPosition.CenterScreen
            frmPreviewLaporan.WindowState = FormWindowState.Maximized
            frmPreviewLaporan.ShowDialog()

        Catch ex As Exception
            MessageBox.Show("Error Message (1) : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        End Try

    End Sub
End Class