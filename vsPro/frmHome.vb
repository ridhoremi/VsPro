Imports MySql.Data.MySqlClient

Public Class frmHome

    Private Sub ToolStripMenuItem4_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem4.Click
        Dim frm As New frmTransaksiJournal()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub frmHome_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        End
    End Sub

    Private Sub frmHome_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub ToolStripMenuItem19_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem19.Click
        Try
            Me.OpenFileDialog1.Multiselect = False
            Me.OpenFileDialog1.Filter = "Microsoft Excel (*.Xls)|*.Xls"
            Me.OpenFileDialog1.DefaultExt = "*.Xls"
            Me.OpenFileDialog1.FileName = ""
            Me.OpenFileDialog1.RestoreDirectory = True
            Me.OpenFileDialog1.ShowDialog()

            If Me.OpenFileDialog1.FileName.Trim() <> "" Then
                Dim fileName As String = Me.OpenFileDialog1.FileName
                If MessageBox.Show("Yakin Proses Import from Microsoft Excel Akan diLanjutkan, Klik No Untuk Batal...!!!",
                                   "Perhatian",
                                   MessageBoxButtons.YesNo,
                                   MessageBoxIcon.Question) <> DialogResult.No Then

                    Dim dataTable As New DataTable()
                    dataTable = clsKoneksi.getDataFromXLS(fileName)
                    Dim listRef As New List(Of String)

                    For Each row As DataRow In dataTable.Rows
                        Dim ref As String = Convert.ToString(row(1)).Trim()
                        If ref <> "" Then
                            listRef.Add("'" & ref.Replace("'", "''") & "'")
                        End If

                    Next

                    If listRef.Count > 0 Then
                        'Dim sqlDelete As String =
                        query = "DELETE FROM gl_journal WHERE Ref IN (" & String.Join(",", listRef) & ")"
                        clsKoneksi.deleteCommand(1, query)

                    End If


                    Dim queryJ As String = "INSERT INTO gl_Journal "

                    Dim kolomJ() As String =
                        {"Tgl", "Ref", "Person", "Keterangan", "Jenis", "Posting", "TglUbah", "Username"}

                    Dim listHeader = dataTable.AsEnumerable().
                                     Where(Function(r) Convert.ToString(r(1)).Trim() <> "").
                                     GroupBy(Function(r) Convert.ToString(r(1)).Trim()).
                                     Select(Function(g) g.First()).
                                     ToList()

                    Dim isiJ() As Object
                    ReDim isiJ((kolomJ.Length * listHeader.Count) - 1)

                    Dim idxJ As Integer = 0

                    For Each row As DataRow In listHeader
                        isiJ(idxJ + 0) = "'" & Convert.ToDateTime(row(0)).ToString("yyyy-MM-dd") & "'"
                        isiJ(idxJ + 1) = "'" & Convert.ToString(row(1)).Trim() & "'"
                        isiJ(idxJ + 2) = "'-'"
                        isiJ(idxJ + 3) = "'" & Convert.ToString(row(6)).Trim().Replace("'", "''") & "'"
                        isiJ(idxJ + 4) = "'G'"
                        isiJ(idxJ + 5) = "0"
                        isiJ(idxJ + 6) = "'" & DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") & "'"
                        isiJ(idxJ + 7) = "'" & clsKoneksi.cUserName & "'"
                        idxJ += kolomJ.Length
                    Next

                    clsKoneksi.insertCommand2(1, queryJ, kolomJ, isiJ)

                    query = "INSERT INTO gl_journaldetail "
                    Dim namaKolom() As String = {"Ref", "AccCode", "Departemen", "Debet", "Kredit", "Keterangan"}

                    Dim listIsi As New List(Of String)

                    For Each row As DataRow In dataTable.Rows

                        Dim ref As String = Convert.ToString(row(1)).Trim()
                        If ref = "" Then Continue For

                        listIsi.Add("'" & ref & "'")
                        listIsi.Add("'" & Convert.ToString(row(2)).Trim() & "'")
                        listIsi.Add("'" & Convert.ToString(row(3)).Trim() & "'")

                        listIsi.Add(If(row.IsNull(4), "0",
                                       Convert.ToDecimal(row(4)).ToString(System.Globalization.CultureInfo.InvariantCulture)))

                        listIsi.Add(If(row.IsNull(5), "0",
                                       Convert.ToDecimal(row(5)).ToString(System.Globalization.CultureInfo.InvariantCulture)))

                        listIsi.Add("'" & Convert.ToString(row(6)).Trim().Replace("'", "''") & "'")

                    Next

                    If listIsi.Count > 0 Then
                        clsKoneksi.insertCommand2(1, "INSERT INTO gl_journaldetail", namaKolom, listIsi.ToArray())
                    End If

                    Dim frm As New Tampil()
                    frm.Datagridview1.DataSource = dataTable
                    frm.ShowDialog()

                    'Dim browse As New Browse(False)
                    'browse.cReturnValue = ""
                    'browse.ShowDialog(dataTable)
                    'browse.Dispose()

                    'SqlConn.OpenConnection()

                    'Dim mySqlCommand As New MySqlCommand("", SqlConn.Conn)
                    'Dim text As String = ""

                    'Dim mySqlTransaction As MySqlTransaction = SqlConn.Conn.BeginTransaction()
                    'mySqlCommand.Transaction = mySqlTransaction

                    'Try
                    '    ' === DELETE DATA ===
                    '    For Each row As DataRow In dataTable.Rows
                    '        text = Convert.ToString(row(1)).Trim()
                    '        If text <> "" Then
                    '            mySqlCommand.CommandText =
                    '                String.Format("Delete From gl_Journal Where Ref = '{0}'", text)
                    '            mySqlCommand.ExecuteNonQuery()
                    '        End If
                    '    Next

                    '    ' === INSERT DATA ===
                    '    For Each row As DataRow In dataTable.Rows
                    '        text = Convert.ToString(row(1)).Trim()

                    '        Dim debet As Decimal = If(row.IsNull(4), 0D, Convert.ToDecimal(row(4)))
                    '        Dim kredit As Decimal = If(row.IsNull(5), 0D, Convert.ToDecimal(row(5)))

                    '        If text <> "" Then
                    '            mySqlCommand.CommandText =
                    '                String.Format("Select Ref From gl_Journal Where Ref = '{0}'", text)

                    '            Dim reader As MySqlDataReader = mySqlCommand.ExecuteReader()

                    '            If Not reader.HasRows Then
                    '                reader.Dispose()

                    '                mySqlCommand.CommandText = String.Format(
                    '                    "Insert Into gl_Journal (Tgl,Ref,Person,Keterangan,Jenis,Posting,TglUbah,Username) " &
                    '                    "Values ('{0}','{1}','{2}','{3}','{4}',{5},'{6}','{7}')",
                    '                    dtFormat.cultureName(Convert.ToDateTime(row(0)).Date, "ja-JP").Substring(0, 10),
                    '                    text,
                    '                    "-",
                    '                    Convert.ToString(row(6)).Trim(),
                    '                    "G",
                    '                    0,
                    '                    dtFormat.cultureName(DateTime.Now, "ja-JP"),
                    '                    GlobalVariable.cUsername)

                    '                mySqlCommand.ExecuteNonQuery()
                    '            Else
                    '                reader.Dispose()
                    '            End If

                    '            mySqlCommand.CommandText = String.Format(
                    '                "Insert Into gl_JournalDetail (Ref,AccCode,Departemen,Debet,Kredit,Keterangan) " &
                    '                "Values ('{0}','{1}','{2}',{3},{4},'{5}')",
                    '                text,
                    '                Convert.ToString(row(2)).Trim(),
                    '                Convert.ToString(row(3)).Trim(),
                    '                debet,
                    '                kredit,
                    '                Convert.ToString(row(6)))

                    '            mySqlCommand.ExecuteNonQuery()
                    '        End If
                    '    Next

                    '    'mySqlTransaction.Commit()
                    '    'dataTable.Dispose()

                    'Catch ex As Exception
                    '    '  mySqlTransaction.Rollback()
                    '    MessageBox.Show("Error Message (2) : " & ex.Message & " Ref = " & text,
                    '                    "Error",
                    '                    MessageBoxButtons.OK,
                    '                    MessageBoxIcon.Hand)
                    'Finally
                    '    'If SqlConn.Conn.State = ConnectionState.Open Then
                    '    '    SqlConn.CloseConnection()
                    '    'End If

                    '    'mySqlTransaction.Dispose()
                    '    'mySqlCommand.Dispose()
                    'End Try
                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Error Message (1) : " & ex.Message,
                            "Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation)
        End Try
    End Sub

    Private Sub ToolStripMenuItem14_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem14.Click
        Dim frm As New frmSetupCoaTipe()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem2_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem2.Click
        Dim frm As New frmSetupDepartemen()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem3_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem3.Click
        Dim frm As New frmPindahSaldo()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem5_Click(sender As Object, e As EventArgs)

    End Sub


    Private Sub ToolStripMenuItem7_Click(sender As Object, e As EventArgs)

    End Sub





    Private Sub ToolStripMenuItem10_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem10.Click
        Dim frm As New frmGl_bukubesar()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem12_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem12.Click
        Dim frm As New frmGl_labarugi()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem11_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem11.Click
        Dim frm As New frmGl_lapjurnal()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem8_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ToolStripMenuItem13_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem13.Click
        Dim frm As New frmGl_neracaSaldo()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem9_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ToolStripMenuItem15_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem15.Click
        Dim frm As New frmGl_neraca()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem5_Click_1(sender As Object, e As EventArgs)

    End Sub

    Private Sub ToolStripMenuItem6_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub menuPegawai_Click(sender As Object, e As EventArgs) Handles menuPegawai.Click
        Dim frm As New frmPegawai()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click
        Dim frm As New frmSetupCoa()
        frm.MdiParent = Me
        frm.Show()
    End Sub

    Private Sub ToolStripMenuItem5_Click_2(sender As Object, e As EventArgs) Handles ToolStripMenuItem5.Click
        Try
            Dim conn As MySqlConnection = clsKoneksi.getConnectionMysql(1)
            Dim cmd As New MySqlCommand()
            cmd.Connection = conn

            If conn.State <> ConnectionState.Open Then
                conn.Open()
            End If
            Dim dataTable As New DataTable()

            cmd.CommandText = "Select Periode,Tgl,Tgl1 From gl_periode Order By Periode Desc Limit 0,2"
            Using mySqlDataReader As MySqlDataReader = cmd.ExecuteReader()
                dataTable.Load(mySqlDataReader)
            End Using

            If dataTable.Rows.Count < 2 Then
                dataTable.Dispose()
                MessageBox.Show("Periode Akutansi Belum Pernah diTutup, Proses diBatalkan...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Else
                Dim str As String = Convert.ToString(dataTable.Rows(0)("Periode")).Trim() &
                                    " (" &
                                    Convert.ToDateTime(dataTable.Rows(0)("Tgl")).Date.ToString("dd-MM-yyyy").Trim() &
                                    " s/d " &
                                    Convert.ToDateTime(dataTable.Rows(0)("Tgl1")).Date.ToString("dd-MM-yyyy") &
                                    ") "

                If MessageBox.Show("Yakin Periode Berjalan " & str & " Akan diBatalkan , Klik Yes Untuk Melanjutkan...!!!", "Perhatian", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
                    dataTable.Dispose()
                Else
                    Dim num As Integer = Convert.ToInt32(dataTable.Rows(0)("Periode"))

                    Dim arg As String = " SLD" & Convert.ToDateTime(dataTable.Rows(0)("Tgl")).Date.ToString("dd-MM-yyyy").Trim()

                    Dim arg2 As String = " TTP31-12-" & Convert.ToString(Convert.ToDateTime(dataTable.Rows(0)("Tgl")).Date.Year - 1).Trim()

                    cmd.CommandText = String.Format("Delete From gl_journal Where Ref = '{0}'", arg)
                    cmd.ExecuteNonQuery()

                    If Convert.ToDateTime(dataTable.Rows(0)("Tgl")).Month = 1 Then
                        cmd.CommandText = String.Format("Delete From gl_journal Where Ref = '{0}'", arg2)
                        cmd.ExecuteNonQuery()
                    End If

                    cmd.CommandText = String.Format("Delete From gl_periode Where Periode = {0}", num)
                    cmd.ExecuteNonQuery()

                    cmd.CommandText = "Update gl_periode Set Aktif = 0"
                    cmd.ExecuteNonQuery()

                    cmd.CommandText = String.Format("Update gl_periode Set Aktif = 1, Tutup = 0 Where Periode = {0}", num - 1)
                    cmd.ExecuteNonQuery()

                    dataTable.Dispose()
                    cmd.Dispose()

                    MessageBox.Show("Proses Re-open Closed Periode Selesai...!!!", "Perhatian", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show("Error Message (1) : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)


        End Try

    End Sub

    
    Private Sub barPeriode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles barPeriode.SelectedValueChanged
        'Try
        '    If boolAktif Then

        '        Dim text As String = barPeriode.SelectedValue.ToString().Trim()

        '        If MessageBox.Show("Yakin Akan Aktifkan Periode (" & text & "), Klik No Untuk Batal...!!!", "Perhatian", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.No Then

        '            Dim num As Integer = 0

        '            For i As Integer = 1 To text.Length - 1
        '                If text.Substring(i, 1) = "." Then
        '                    num = Convert.ToInt32(text.Substring(0, i).Trim())
        '                    Exit For
        '                End If
        '            Next

        '            If num <> 0 Then
        '                SqlConn.OpenConnection()

        '                Dim mySqlCommand As New MySqlCommand("", SqlConn.Conn)

        '                mySqlCommand.CommandText = "Update gl_Periode Set Aktif = 0 Where Aktif = 1"
        '                mySqlCommand.ExecuteNonQuery()

        '                mySqlCommand.CommandText = String.Format("Update gl_Periode Set Aktif = 1 Where Periode = {0}", num)
        '                mySqlCommand.ExecuteNonQuery()

        '                mySqlCommand.Dispose()

        '                SqlConn.CloseConnection()

        '                MessageBox.Show("Periode (" & barPeriode.EditValue.ToString().Trim() & ") Sudah diAktifkan...!!!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
        '            End If

        '        End If
        '    End If

        'Catch ex As Exception
        '    MessageBox.Show("Error Message (1) : " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
        'End Try


    End Sub
End Class