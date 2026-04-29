<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPindahSaldo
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPindahSaldo))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.btnPindah = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbLR = New System.Windows.Forms.ComboBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtPeriode2 = New System.Windows.Forms.TextBox()
        Me.txtPeriode1 = New System.Windows.Forms.TextBox()
        Me.txtTgl4 = New System.Windows.Forms.DateTimePicker()
        Me.txtTgl3 = New System.Windows.Forms.DateTimePicker()
        Me.txtTgl2 = New System.Windows.Forms.DateTimePicker()
        Me.txtTgl1 = New System.Windows.Forms.DateTimePicker()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnClose = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.Window
        Me.Panel1.Controls.Add(Me.GroupBox1)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(683, 227)
        Me.Panel1.TabIndex = 36
        '
        'GroupBox1
        '
        Me.GroupBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GroupBox1.Controls.Add(Me.Button2)
        Me.GroupBox1.Controls.Add(Me.btnPindah)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.cmbLR)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtPeriode2)
        Me.GroupBox1.Controls.Add(Me.txtPeriode1)
        Me.GroupBox1.Controls.Add(Me.txtTgl4)
        Me.GroupBox1.Controls.Add(Me.txtTgl3)
        Me.GroupBox1.Controls.Add(Me.txtTgl2)
        Me.GroupBox1.Controls.Add(Me.txtTgl1)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.GroupBox1.Location = New System.Drawing.Point(11, 35)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(660, 181)
        Me.GroupBox1.TabIndex = 188
        Me.GroupBox1.TabStop = False
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(574, 143)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 27)
        Me.Button2.TabIndex = 340
        Me.Button2.Text = "Keluar"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'btnPindah
        '
        Me.btnPindah.Location = New System.Drawing.Point(493, 143)
        Me.btnPindah.Name = "btnPindah"
        Me.btnPindah.Size = New System.Drawing.Size(75, 27)
        Me.btnPindah.TabIndex = 339
        Me.btnPindah.Text = "Pindah"
        Me.btnPindah.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label7.Location = New System.Drawing.Point(13, 88)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(157, 16)
        Me.Label7.TabIndex = 338
        Me.Label7.Text = "Perkiraan Laba diTahan"
        '
        'cmbLR
        '
        Me.cmbLR.Font = New System.Drawing.Font("Century", 9.75!)
        Me.cmbLR.FormattingEnabled = True
        Me.cmbLR.Items.AddRange(New Object() {"Balance Sheet", "Income Statement", "Retained Earnings"})
        Me.cmbLR.Location = New System.Drawing.Point(209, 85)
        Me.cmbLR.Name = "cmbLR"
        Me.cmbLR.Size = New System.Drawing.Size(312, 24)
        Me.cmbLR.TabIndex = 337
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label5.Location = New System.Drawing.Point(439, 51)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(25, 16)
        Me.Label5.TabIndex = 336
        Me.Label5.Text = "s/d"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label4.Location = New System.Drawing.Point(439, 22)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(25, 16)
        Me.Label4.TabIndex = 335
        Me.Label4.Text = "s/d"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label3.Location = New System.Drawing.Point(42, 53)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(128, 16)
        Me.Label3.TabIndex = 334
        Me.Label3.Text = "Periode Selanjutnya"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label1.Location = New System.Drawing.Point(57, 22)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(113, 16)
        Me.Label1.TabIndex = 333
        Me.Label1.Text = "Periode Sekarang"
        '
        'txtPeriode2
        '
        Me.txtPeriode2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPeriode2.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtPeriode2.Location = New System.Drawing.Point(209, 46)
        Me.txtPeriode2.Name = "txtPeriode2"
        Me.txtPeriode2.ReadOnly = True
        Me.txtPeriode2.Size = New System.Drawing.Size(38, 23)
        Me.txtPeriode2.TabIndex = 332
        '
        'txtPeriode1
        '
        Me.txtPeriode1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPeriode1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtPeriode1.Location = New System.Drawing.Point(209, 17)
        Me.txtPeriode1.Name = "txtPeriode1"
        Me.txtPeriode1.ReadOnly = True
        Me.txtPeriode1.Size = New System.Drawing.Size(38, 23)
        Me.txtPeriode1.TabIndex = 331
        '
        'txtTgl4
        '
        Me.txtTgl4.CustomFormat = "dd  MMMM  yyyy"
        Me.txtTgl4.Enabled = False
        Me.txtTgl4.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtTgl4.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtTgl4.Location = New System.Drawing.Point(470, 46)
        Me.txtTgl4.Name = "txtTgl4"
        Me.txtTgl4.Size = New System.Drawing.Size(179, 23)
        Me.txtTgl4.TabIndex = 330
        '
        'txtTgl3
        '
        Me.txtTgl3.CustomFormat = "dd  MMMM  yyyy"
        Me.txtTgl3.Enabled = False
        Me.txtTgl3.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtTgl3.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtTgl3.Location = New System.Drawing.Point(254, 46)
        Me.txtTgl3.Name = "txtTgl3"
        Me.txtTgl3.Size = New System.Drawing.Size(179, 23)
        Me.txtTgl3.TabIndex = 329
        '
        'txtTgl2
        '
        Me.txtTgl2.CustomFormat = "dd  MMMM  yyyy"
        Me.txtTgl2.Enabled = False
        Me.txtTgl2.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtTgl2.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtTgl2.Location = New System.Drawing.Point(470, 17)
        Me.txtTgl2.Name = "txtTgl2"
        Me.txtTgl2.Size = New System.Drawing.Size(179, 23)
        Me.txtTgl2.TabIndex = 328
        '
        'txtTgl1
        '
        Me.txtTgl1.CustomFormat = "dd  MMMM  yyyy"
        Me.txtTgl1.Enabled = False
        Me.txtTgl1.Font = New System.Drawing.Font("Century", 9.75!)
        Me.txtTgl1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.txtTgl1.Location = New System.Drawing.Point(254, 17)
        Me.txtTgl1.Name = "txtTgl1"
        Me.txtTgl1.Size = New System.Drawing.Size(179, 23)
        Me.txtTgl1.TabIndex = 327
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FloralWhite
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.btnClose)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(683, 29)
        Me.Panel2.TabIndex = 17
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Century", 9.75!)
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(8, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(87, 16)
        Me.Label2.TabIndex = 25
        Me.Label2.Text = "Pindah Saldo"
        '
        'btnClose
        '
        Me.btnClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnClose.BackColor = System.Drawing.Color.FloralWhite
        Me.btnClose.BackgroundImage = CType(resources.GetObject("btnClose.BackgroundImage"), System.Drawing.Image)
        Me.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClose.Location = New System.Drawing.Point(650, 1)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(31, 27)
        Me.btnClose.TabIndex = 14
        Me.btnClose.UseVisualStyleBackColor = False
        '
        'frmPindahSaldo
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(683, 227)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "frmPindahSaldo"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmPindahSaldo"
        Me.Panel1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnClose As System.Windows.Forms.Button
    Friend WithEvents txtTgl4 As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtTgl3 As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtTgl2 As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtTgl1 As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtPeriode2 As System.Windows.Forms.TextBox
    Friend WithEvents txtPeriode1 As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmbLR As System.Windows.Forms.ComboBox
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents btnPindah As System.Windows.Forms.Button
End Class
