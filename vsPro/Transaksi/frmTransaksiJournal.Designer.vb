<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTransaksiJournal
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTransaksiJournal))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtSelisih = New System.Windows.Forms.TextBox()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.dtpTglUbah = New System.Windows.Forms.DateTimePicker()
        Me.labelTglUbah = New System.Windows.Forms.Label()
        Me.dgv = New System.Windows.Forms.DataGridView()
        Me.cNoAkun = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Nama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Departemen = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Debet = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Kredit = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column5 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.txtJlhKredit = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.txtJlhDebet = New System.Windows.Forms.TextBox()
        Me.lblSupplier = New System.Windows.Forms.Label()
        Me.txtPerson = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtUsername = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtKet = New System.Windows.Forms.TextBox()
        Me.lblNoPo = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtNoBukti = New System.Windows.Forms.TextBox()
        Me.txtTgl = New System.Windows.Forms.DateTimePicker()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.ToolStripSeparator2 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnBatal = New System.Windows.Forms.ToolStripButton()
        Me.ToolStripSeparator7 = New System.Windows.Forms.ToolStripSeparator()
        Me.btnPrint = New System.Windows.Forms.ToolStripButton()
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
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ToolStrip1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Window
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.ToolStrip1)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(761, 613)
        Me.Panel1.TabIndex = 33
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.txtSelisih)
        Me.GroupBox1.Controls.Add(Me.Button5)
        Me.GroupBox1.Controls.Add(Me.dtpTglUbah)
        Me.GroupBox1.Controls.Add(Me.labelTglUbah)
        Me.GroupBox1.Controls.Add(Me.dgv)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.txtJlhKredit)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.txtJlhDebet)
        Me.GroupBox1.Controls.Add(Me.lblSupplier)
        Me.GroupBox1.Controls.Add(Me.txtPerson)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.txtUsername)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txtKet)
        Me.GroupBox1.Controls.Add(Me.lblNoPo)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtNoBukti)
        Me.GroupBox1.Controls.Add(Me.txtTgl)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.GroupBox1.Location = New System.Drawing.Point(3, 61)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(753, 540)
        Me.GroupBox1.TabIndex = 188
        Me.GroupBox1.TabStop = False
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
        Me.Button5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button5.BackColor = System.Drawing.SystemColors.Window
        Me.Button5.BackgroundImage = CType(resources.GetObject("Button5.BackgroundImage"), System.Drawing.Image)
        Me.Button5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.Button5.FlatAppearance.BorderSize = 0
        Me.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button5.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Button5.Location = New System.Drawing.Point(359, 42)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(18, 20)
        Me.Button5.TabIndex = 317
        Me.Button5.UseVisualStyleBackColor = False
        '
        'dtpTglUbah
        '
        Me.dtpTglUbah.CustomFormat = "dd/MM/yy HH:mm:ss"
        Me.dtpTglUbah.Enabled = False
        Me.dtpTglUbah.Font = New System.Drawing.Font("Century", 9.75!)
        Me.dtpTglUbah.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpTglUbah.Location = New System.Drawing.Point(267, 503)
        Me.dtpTglUbah.Name = "dtpTglUbah"
        Me.dtpTglUbah.Size = New System.Drawing.Size(146, 23)
        Me.dtpTglUbah.TabIndex = 316
        Me.dtpTglUbah.Visible = False
        '
        'labelTglUbah
        '
        Me.labelTglUbah.AutoSize = True
        Me.labelTglUbah.Font = New System.Drawing.Font("Century", 9.75!)
        Me.labelTglUbah.Location = New System.Drawing.Point(198, 506)
        Me.labelTglUbah.Name = "labelTglUbah"
        Me.labelTglUbah.Size = New System.Drawing.Size(65, 16)
        Me.labelTglUbah.TabIndex = 315
        Me.labelTglUbah.Text = "Tgl Ubah"
        Me.labelTglUbah.Visible = False
        '
        'dgv
        '
        Me.dgv.AllowUserToAddRows = False
        Me.dgv.AllowUserToDeleteRows = False
        Me.dgv.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgv.BackgroundColor = System.Drawing.SystemColors.Window
        Me.dgv.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Raised
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.MenuHighlight
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Century", 9.75!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgv.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgv.ColumnHeadersHeight = 25
        Me.dgv.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cNoAkun, Me.Nama, Me.Departemen, Me.Debet, Me.Kredit, Me.Column5})
        Me.dgv.Location = New System.Drawing.Point(10, 107)
        Me.dgv.Name = "dgv"
        Me.dgv.RowHeadersVisible = False
        Me.dgv.RowHeadersWidth = 20
        Me.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv.Size = New System.Drawing.Size(736, 301)
        Me.dgv.TabIndex = 2
        '
        'cNoAkun
        '
        Me.cNoAkun.HeaderText = "No Akun"
        Me.cNoAkun.Name = "cNoAkun"
        Me.cNoAkun.ReadOnly = True
        '
        'Nama
        '
        Me.Nama.HeaderText = "Deskripsi"
        Me.Nama.Name = "Nama"
        Me.Nama.ReadOnly = True
        Me.Nama.Width = 250
        '
        'Departemen
        '
        Me.Departemen.HeaderText = "Departemen"
        Me.Departemen.Name = "Departemen"
        Me.Departemen.ReadOnly = True
        '
        'Debet
        '
        Me.Debet.HeaderText = "Debet"
        Me.Debet.Name = "Debet"
        Me.Debet.ReadOnly = True
        Me.Debet.Width = 120
        '
        'Kredit
        '
        Me.Kredit.HeaderText = "Kredit"
        Me.Kredit.Name = "Kredit"
        Me.Kredit.ReadOnly = True
        Me.Kredit.Width = 120
        '
        'Column5
        '
        Me.Column5.HeaderText = "Keterangan"
        Me.Column5.Name = "Column5"
        Me.Column5.ReadOnly = True
        Me.Column5.Width = 300
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label13.Location = New System.Drawing.Point(434, 507)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(48, 16)
        Me.Label13.TabIndex = 309
        Me.Label13.Text = "Selisih"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label12.Location = New System.Drawing.Point(434, 454)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(96, 16)
        Me.Label12.TabIndex = 307
        Me.Label12.Text = "Jumlah Kredit"
        '
        'txtJlhKredit
        '
        Me.txtJlhKredit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJlhKredit.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtJlhKredit.Location = New System.Drawing.Point(536, 452)
        Me.txtJlhKredit.Name = "txtJlhKredit"
        Me.txtJlhKredit.Size = New System.Drawing.Size(197, 23)
        Me.txtJlhKredit.TabIndex = 306
        Me.txtJlhKredit.Text = "0"
        Me.txtJlhKredit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label11.Location = New System.Drawing.Point(434, 425)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(92, 16)
        Me.Label11.TabIndex = 305
        Me.Label11.Text = "Jumlah Debet"
        '
        'txtJlhDebet
        '
        Me.txtJlhDebet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtJlhDebet.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtJlhDebet.Location = New System.Drawing.Point(536, 423)
        Me.txtJlhDebet.Name = "txtJlhDebet"
        Me.txtJlhDebet.Size = New System.Drawing.Size(197, 23)
        Me.txtJlhDebet.TabIndex = 304
        Me.txtJlhDebet.Text = "0"
        Me.txtJlhDebet.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblSupplier
        '
        Me.lblSupplier.AutoSize = True
        Me.lblSupplier.Font = New System.Drawing.Font("Century", 9.75!)
        Me.lblSupplier.Location = New System.Drawing.Point(17, 70)
        Me.lblSupplier.Name = "lblSupplier"
        Me.lblSupplier.Size = New System.Drawing.Size(90, 16)
        Me.lblSupplier.TabIndex = 295
        Me.lblSupplier.Text = "Person/Nama"
        '
        'txtPerson
        '
        Me.txtPerson.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPerson.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtPerson.Location = New System.Drawing.Point(152, 67)
        Me.txtPerson.Name = "txtPerson"
        Me.txtPerson.Size = New System.Drawing.Size(227, 23)
        Me.txtPerson.TabIndex = 2
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label7.Location = New System.Drawing.Point(20, 504)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(70, 16)
        Me.Label7.TabIndex = 293
        Me.Label7.Text = "Username"
        '
        'txtUsername
        '
        Me.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtUsername.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtUsername.Location = New System.Drawing.Point(102, 503)
        Me.txtUsername.Name = "txtUsername"
        Me.txtUsername.ReadOnly = True
        Me.txtUsername.Size = New System.Drawing.Size(88, 23)
        Me.txtUsername.TabIndex = 292
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label6.Location = New System.Drawing.Point(20, 425)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(78, 16)
        Me.Label6.TabIndex = 290
        Me.Label6.Text = "Keterangan"
        '
        'txtKet
        '
        Me.txtKet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKet.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtKet.Location = New System.Drawing.Point(102, 424)
        Me.txtKet.Multiline = True
        Me.txtKet.Name = "txtKet"
        Me.txtKet.Size = New System.Drawing.Size(311, 73)
        Me.txtKet.TabIndex = 289
        '
        'lblNoPo
        '
        Me.lblNoPo.AutoSize = True
        Me.lblNoPo.Font = New System.Drawing.Font("Century", 9.75!)
        Me.lblNoPo.Location = New System.Drawing.Point(17, 43)
        Me.lblNoPo.Name = "lblNoPo"
        Me.lblNoPo.Size = New System.Drawing.Size(67, 16)
        Me.lblNoPo.TabIndex = 279
        Me.lblNoPo.Text = "No. Bukti"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label1.Location = New System.Drawing.Point(17, 17)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(61, 16)
        Me.Label1.TabIndex = 278
        Me.Label1.Text = "Tanggal "
        '
        'txtNoBukti
        '
        Me.txtNoBukti.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNoBukti.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtNoBukti.Location = New System.Drawing.Point(152, 41)
        Me.txtNoBukti.Name = "txtNoBukti"
        Me.txtNoBukti.Size = New System.Drawing.Size(227, 23)
        Me.txtNoBukti.TabIndex = 1
        '
        'txtTgl
        '
        Me.txtTgl.CustomFormat = "dd  MMMM  yyyy"
        Me.txtTgl.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtTgl.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtTgl.Location = New System.Drawing.Point(152, 15)
        Me.txtTgl.Name = "txtTgl"
        Me.txtTgl.Size = New System.Drawing.Size(227, 23)
        Me.txtTgl.TabIndex = 0
        '
        'ToolStrip1
        '
        Me.ToolStrip1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ToolStrip1.BackColor = System.Drawing.Color.Lavender
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.None
        Me.ToolStrip1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ToolStripSeparator2, Me.btnBatal, Me.ToolStripSeparator7, Me.btnPrint, Me.ToolStripSeparator3, Me.btnHapus, Me.ToolStripSeparator4, Me.btnSimpan, Me.ToolStripSeparator6, Me.btnBaru})
        Me.ToolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow
        Me.ToolStrip1.Location = New System.Drawing.Point(372, 33)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Size = New System.Drawing.Size(383, 25)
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
        'ToolStripSeparator7
        '
        Me.ToolStripSeparator7.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.ToolStripSeparator7.BackColor = System.Drawing.SystemColors.Window
        Me.ToolStripSeparator7.Name = "ToolStripSeparator7"
        Me.ToolStripSeparator7.Size = New System.Drawing.Size(6, 25)
        '
        'btnPrint
        '
        Me.btnPrint.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right
        Me.btnPrint.AutoSize = False
        Me.btnPrint.BackColor = System.Drawing.SystemColors.Window
        Me.btnPrint.Font = New System.Drawing.Font("Century", 9.75!)
        Me.btnPrint.Image = CType(resources.GetObject("btnPrint.Image"), System.Drawing.Image)
        Me.btnPrint.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(70, 22)
        Me.btnPrint.Text = "Print"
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
        Me.Panel2.Size = New System.Drawing.Size(761, 29)
        Me.Panel2.TabIndex = 17
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(8, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(101, 16)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "Journal Umum"
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.BackColor = System.Drawing.Color.FloralWhite
        Me.btnClose.BackgroundImage = CType(resources.GetObject("btnClose.BackgroundImage"), System.Drawing.Image)
        Me.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Location = New System.Drawing.Point(728, 1)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(31, 27)
        Me.btnClose.TabIndex = 14
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'frmTransaksiJournal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(761, 613)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "frmTransaksiJournal"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmTransaksiJournal"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Button5 As System.Windows.Forms.Button
    Friend WithEvents dtpTglUbah As System.Windows.Forms.DateTimePicker
    Friend WithEvents labelTglUbah As System.Windows.Forms.Label
    Friend WithEvents dgv As System.Windows.Forms.DataGridView
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents txtJlhKredit As System.Windows.Forms.TextBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtJlhDebet As System.Windows.Forms.TextBox
    Friend WithEvents lblSupplier As System.Windows.Forms.Label
    Friend WithEvents txtPerson As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtUsername As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtKet As System.Windows.Forms.TextBox
    Friend WithEvents lblNoPo As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtNoBukti As System.Windows.Forms.TextBox
    Friend WithEvents txtTgl As System.Windows.Forms.DateTimePicker
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents ToolStripSeparator2 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnBatal As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator7 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnPrint As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator3 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnHapus As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSimpan As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator4 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents btnBaru As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStripSeparator6 As System.Windows.Forms.ToolStripSeparator
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents txtSelisih As System.Windows.Forms.TextBox
    Friend WithEvents cNoAkun As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Nama As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Departemen As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Debet As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Kredit As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Column5 As System.Windows.Forms.DataGridViewTextBoxColumn
End Class
