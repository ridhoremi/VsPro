<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSetupCoaTipe
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSetupCoaTipe))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.dtpTglUbah = New System.Windows.Forms.TextBox()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblTglUbah = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtAccNum = New System.Windows.Forms.TextBox()
        Me.cmbDBCR = New System.Windows.Forms.ComboBox()
        Me.cmbAlokasi = New System.Windows.Forms.ComboBox()
        Me.cmbGroup = New System.Windows.Forms.ComboBox()
        Me.txtSelisih = New System.Windows.Forms.TextBox()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.lblNoPo = New System.Windows.Forms.Label()
        Me.txtTipe = New System.Windows.Forms.TextBox()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnBatal = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator3 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnHapus = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator4 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnSimpan = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator6 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnBaru = New System.Windows.Forms.ToolStripButton()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.ToolStrip1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Window
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.ToolStrip1)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(492, 325)
        Me.Panel1.TabIndex = 34
        '
        'GroupBox2
        '
        Me.GroupBox2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox2.Controls.Add(Me.dtpTglUbah)
        Me.GroupBox2.Controls.Add(Me.txtUsername)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.lblTglUbah)
        Me.GroupBox2.Location = New System.Drawing.Point(11, 256)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(469, 61)
        Me.GroupBox2.TabIndex = 327
        Me.GroupBox2.TabStop = False
        '
        'dtpTglUbah
        '
        Me.dtpTglUbah.BackColor = System.Drawing.Color.White
        Me.dtpTglUbah.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dtpTglUbah.Enabled = False
        Me.dtpTglUbah.Font = New System.Drawing.Font("Century", 9.75!)
        Me.dtpTglUbah.ForeColor = System.Drawing.Color.Black
        Me.dtpTglUbah.Location = New System.Drawing.Point(334, 19)
        Me.dtpTglUbah.Name = "dtpTglUbah"
        Me.dtpTglUbah.Size = New System.Drawing.Size(112, 23)
        Me.dtpTglUbah.TabIndex = 328
        '
        'txtUsername
        '
        Me.txtUsername.BackColor = System.Drawing.Color.White
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsername.Enabled = False
        Me.txtUsername.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtUsername.ForeColor = System.Drawing.Color.Black
        Me.txtUsername.Location = New System.Drawing.Point(152, 19)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.Size = New System.Drawing.Size(96, 23)
        Me.txtUsername.TabIndex = 327
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label6.Location = New System.Drawing.Point(19, 21)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(89, 16)
        Me.Label6.TabIndex = 321
        Me.Label6.Text = "Username ID"
        '
        'lblTglUbah
        '
        Me.lblTglUbah.AutoSize = True
        Me.lblTglUbah.Font = New System.Drawing.Font("Century", 9.75!)
        Me.lblTglUbah.Location = New System.Drawing.Point(263, 22)
        Me.lblTglUbah.Name = "lblTglUbah"
        Me.lblTglUbah.Size = New System.Drawing.Size(65, 16)
        Me.lblTglUbah.TabIndex = 323
        Me.lblTglUbah.Text = "Tgl Ubah"
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtAccNum)
        Me.GroupBox1.Controls.Add(Me.cmbDBCR)
        Me.GroupBox1.Controls.Add(Me.cmbAlokasi)
        Me.GroupBox1.Controls.Add(Me.cmbGroup)
        Me.GroupBox1.Controls.Add(Me.txtSelisih)
        Me.GroupBox1.Controls.Add(Me.Button5)
        Me.GroupBox1.Controls.Add(Me.lblNoPo)
        Me.GroupBox1.Controls.Add(Me.txtTipe)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 61)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(469, 189)
        Me.GroupBox1.TabIndex = 188
        Me.GroupBox1.TabStop = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label5.Location = New System.Drawing.Point(17, 150)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(83, 16)
        Me.Label5.TabIndex = 326
        Me.Label5.Text = "Urutan (0-9)"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label4.Location = New System.Drawing.Point(17, 121)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(84, 16)
        Me.Label4.TabIndex = 325
        Me.Label4.Text = "Debet/Kredit"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label3.Location = New System.Drawing.Point(17, 91)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 16)
        Me.Label3.TabIndex = 324
        Me.Label3.Text = "Alokasi"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label1.Location = New System.Drawing.Point(17, 61)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(110, 16)
        Me.Label1.TabIndex = 323
        Me.Label1.Text = "Group Perkiraan"
        '
        'txtAccNum
        '
        Me.txtAccNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtAccNum.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtAccNum.Location = New System.Drawing.Point(152, 148)
        Me.txtAccNum.Name = "txtAccNum"
        Me.txtAccNum.Size = New System.Drawing.Size(63, 23)
        Me.txtAccNum.TabIndex = 4
        Me.txtAccNum.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cmbDBCR
        '
        Me.cmbDBCR.Font = New System.Drawing.Font("Century", 9.75!)
        Me.cmbDBCR.FormattingEnabled = True
        Me.cmbDBCR.Items.AddRange(New Object() {"Debet", "Kredit"})
        Me.cmbDBCR.Location = New System.Drawing.Point(152, 118)
        Me.cmbDBCR.Name = "cmbDBCR"
        Me.cmbDBCR.Size = New System.Drawing.Size(176, 24)
        Me.cmbDBCR.TabIndex = 3
        '
        'cmbAlokasi
        '
        Me.cmbAlokasi.Font = New System.Drawing.Font("Century", 9.75!)
        Me.cmbAlokasi.FormattingEnabled = True
        Me.cmbAlokasi.Items.AddRange(New Object() {"Neraca", "Laba Rugi"})
        Me.cmbAlokasi.Location = New System.Drawing.Point(152, 88)
        Me.cmbAlokasi.Name = "cmbAlokasi"
        Me.cmbAlokasi.Size = New System.Drawing.Size(260, 24)
        Me.cmbAlokasi.TabIndex = 2
        '
        'cmbGroup
        '
        Me.cmbGroup.Font = New System.Drawing.Font("Century", 9.75!)
        Me.cmbGroup.FormattingEnabled = True
        Me.cmbGroup.Items.AddRange(New Object() {"Balance Sheet", "Income Statement", "Retained Earnings"})
        Me.cmbGroup.Location = New System.Drawing.Point(152, 58)
        Me.cmbGroup.Name = "cmbGroup"
        Me.cmbGroup.Size = New System.Drawing.Size(295, 24)
        Me.cmbGroup.TabIndex = 1
        '
        'txtSelisih
        '
        Me.txtSelisih.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSelisih.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtSelisih.Location = New System.Drawing.Point(536, 505)
        Me.txtSelisih.Name = "txtSelisih"
        Me.txtSelisih.Size = New System.Drawing.Size(197, 23)
        Me.txtSelisih.TabIndex = 318
        Me.txtSelisih.Text = "0"
        Me.txtSelisih.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.SystemColors.Window
        Me.Button5.BackgroundImage = CType(resources.GetObject("Button5.BackgroundImage"), System.Drawing.Image)
        Me.Button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Button5.FlatAppearance.BorderSize = 0
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Button5.Location = New System.Drawing.Point(425, 30)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(21, 20)
        Me.Button5.TabIndex = 317
        Me.Button5.UseVisualStyleBackColor = False
        '
        'lblNoPo
        '
        Me.lblNoPo.AutoSize = True
        Me.lblNoPo.Font = New System.Drawing.Font("Century", 9.75!)
        Me.lblNoPo.Location = New System.Drawing.Point(17, 31)
        Me.lblNoPo.Name = "lblNoPo"
        Me.lblNoPo.Size = New System.Drawing.Size(99, 16)
        Me.lblNoPo.TabIndex = 279
        Me.lblNoPo.Text = "Tipe Perkiraan"
        '
        'txtTipe
        '
        Me.txtTipe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTipe.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtTipe.Location = New System.Drawing.Point(152, 29)
        Me.txtTipe.Name = "txtTipe"
        Me.txtTipe.Size = New System.Drawing.Size(295, 23)
        Me.txtTipe.TabIndex = 0
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ToolStrip1.BackColor = System.Drawing.Color.Lavender
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.ToolStrip1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripSeparator2, Me.btnBatal, Me.ToolStripSeparator3, Me.btnHapus, Me.ToolStripSeparator4, Me.btnSimpan, Me.ToolStripSeparator6, Me.btnBaru})
        Me.ToolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.ToolStrip1.Location = New System.Drawing.Point(179, 33)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(307, 25)
        Me.ToolStrip1.TabIndex = 187
        Me.ToolStrip1.Text = "ToolStrip1"
        '
        'ToolStripSeparator2
        '
        Me.ToolStripSeparator2.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ToolStripSeparator2.BackColor = System.Drawing.SystemColors.Window
        Me.ToolStripSeparator2.Name = "ToolStripSeparator2"
        Me.ToolStripSeparator2.Size = New System.Drawing.Size(6, 25)
        '
        'btnBatal
        '
        Me.btnBatal.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnBatal.AutoSize = False
        Me.btnBatal.BackColor = System.Drawing.SystemColors.Window
        Me.btnBatal.Font = New System.Drawing.Font("Century", 9.75!)
        Me.btnBatal.Image = CType(resources.GetObject("btnBatal.Image"), System.Drawing.Image)
        Me.btnBatal.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnBatal.Name = "btnBatal"
        Me.btnBatal.Size = New System.Drawing.Size(70, 22)
        Me.btnBatal.Text = "Batal"
        '
        'ToolStripSeparator3
        '
        Me.ToolStripSeparator3.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ToolStripSeparator3.Name = "ToolStripSeparator3"
        Me.ToolStripSeparator3.Size = New System.Drawing.Size(6, 25)
        '
        'btnHapus
        '
        Me.btnHapus.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnHapus.AutoSize = False
        Me.btnHapus.BackColor = System.Drawing.SystemColors.Window
        Me.btnHapus.Font = New System.Drawing.Font("Century", 9.75!)
        Me.btnHapus.Image = CType(resources.GetObject("btnHapus.Image"), System.Drawing.Image)
        Me.btnHapus.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnHapus.Name = "btnHapus"
        Me.btnHapus.Size = New System.Drawing.Size(70, 22)
        Me.btnHapus.Text = "Hapus"
        '
        'ToolStripSeparator4
        '
        Me.ToolStripSeparator4.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ToolStripSeparator4.Name = "ToolStripSeparator4"
        Me.ToolStripSeparator4.Size = New System.Drawing.Size(6, 25)
        '
        'btnSimpan
        '
        Me.btnSimpan.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnSimpan.AutoSize = False
        Me.btnSimpan.BackColor = System.Drawing.SystemColors.Window
        Me.btnSimpan.Font = New System.Drawing.Font("Century", 9.75!)
        Me.btnSimpan.Image = CType(resources.GetObject("btnSimpan.Image"), System.Drawing.Image)
        Me.btnSimpan.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSimpan.Name = "btnSimpan"
        Me.btnSimpan.Padding = New System.Windows.Forms.Padding(10)
        Me.btnSimpan.Size = New System.Drawing.Size(70, 22)
        Me.btnSimpan.Text = "Simpan"
        '
        'ToolStripSeparator6
        '
        Me.ToolStripSeparator6.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ToolStripSeparator6.BackColor = System.Drawing.SystemColors.Window
        Me.ToolStripSeparator6.Name = "ToolStripSeparator6"
        Me.ToolStripSeparator6.Size = New System.Drawing.Size(6, 25)
        '
        'btnBaru
        '
        Me.btnBaru.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnBaru.AutoSize = False
        Me.btnBaru.BackColor = System.Drawing.SystemColors.Window
        Me.btnBaru.Font = New System.Drawing.Font("Century", 9.75!)
        Me.btnBaru.Image = CType(resources.GetObject("btnBaru.Image"), System.Drawing.Image)
        Me.btnBaru.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnBaru.Name = "btnBaru"
        Me.btnBaru.Size = New System.Drawing.Size(70, 22)
        Me.btnBaru.Text = "Baru"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FloralWhite
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.btnClose)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(492, 29)
        Me.Panel2.TabIndex = 17
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(8, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(99, 16)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "Tipe Perkiraan"
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.BackColor = System.Drawing.Color.FloralWhite
        Me.btnClose.BackgroundImage = CType(resources.GetObject("btnClose.BackgroundImage"), System.Drawing.Image)
        Me.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Location = New System.Drawing.Point(459, 1)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(31, 27)
        Me.btnClose.TabIndex = 14
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'frmSetupCoaTipe
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(492, 325)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "frmSetupCoaTipe"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmSetupCoaTipe"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtSelisih As System.Windows.Forms.TextBox
    Friend WithEvents lblNoPo As System.Windows.Forms.Label
    Friend WithEvents txtTipe As System.Windows.Forms.TextBox
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnBatal As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnHapus As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnSimpan As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator6 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnBaru As System.Windows.Forms.ToolStripButton
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtAccNum As System.Windows.Forms.TextBox
    Friend WithEvents cmbDBCR As System.Windows.Forms.ComboBox
    Friend WithEvents cmbAlokasi As System.Windows.Forms.ComboBox
    Friend WithEvents cmbGroup As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents lblTglUbah As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents dtpTglUbah As System.Windows.Forms.TextBox
End Class
