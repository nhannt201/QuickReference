<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ScreenIntro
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ScreenIntro))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.pn1 = New System.Windows.Forms.Panel()
        Me.lbStatus = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtIntro = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.tm1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pn1.SuspendLayout()
        Me.SuspendLayout()
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(46, 25)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(110, 132)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'pn1
        '
        Me.pn1.BackColor = System.Drawing.Color.White
        Me.pn1.Controls.Add(Me.lbStatus)
        Me.pn1.Controls.Add(Me.Label2)
        Me.pn1.Controls.Add(Me.txtIntro)
        Me.pn1.Controls.Add(Me.Label1)
        Me.pn1.Controls.Add(Me.PictureBox1)
        Me.pn1.Location = New System.Drawing.Point(11, 8)
        Me.pn1.Name = "pn1"
        Me.pn1.Size = New System.Drawing.Size(576, 177)
        Me.pn1.TabIndex = 1
        '
        'lbStatus
        '
        Me.lbStatus.AutoSize = True
        Me.lbStatus.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbStatus.ForeColor = System.Drawing.Color.Black
        Me.lbStatus.Location = New System.Drawing.Point(376, 152)
        Me.lbStatus.Name = "lbStatus"
        Me.lbStatus.Size = New System.Drawing.Size(140, 19)
        Me.lbStatus.TabIndex = 5
        Me.lbStatus.Text = "Status: Initializing ..."
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.75!)
        Me.Label2.Location = New System.Drawing.Point(174, 142)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(188, 17)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Copyright ©  2021 SUN Studio"
        '
        'txtIntro
        '
        Me.txtIntro.BackColor = System.Drawing.Color.White
        Me.txtIntro.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtIntro.Enabled = False
        Me.txtIntro.Font = New System.Drawing.Font("Segoe UI", 14.25!)
        Me.txtIntro.Location = New System.Drawing.Point(170, 73)
        Me.txtIntro.Multiline = True
        Me.txtIntro.Name = "txtIntro"
        Me.txtIntro.ReadOnly = True
        Me.txtIntro.Size = New System.Drawing.Size(374, 84)
        Me.txtIntro.TabIndex = 3
        Me.txtIntro.Text = "The tool was built to help students easily References websites."
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(162, 25)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(288, 47)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Quick Reference"
        '
        'tm1
        '
        Me.tm1.Enabled = True
        Me.tm1.Interval = 2000
        '
        'ScreenIntro
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(600, 197)
        Me.Controls.Add(Me.pn1)
        Me.ForeColor = System.Drawing.SystemColors.ControlText
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ScreenIntro"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Screen Intro"
        Me.TransparencyKey = System.Drawing.Color.Fuchsia
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pn1.ResumeLayout(False)
        Me.pn1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents pn1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents txtIntro As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents tm1 As Timer
    Friend WithEvents lbStatus As Label
End Class
