<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateRefLists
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CreateRefLists))
        Me.frmSkin = New QuickReference.FormSkin()
        Me.txtResult = New System.Windows.Forms.TextBox()
        Me.p1 = New System.Windows.Forms.Panel()
        Me.btnShow = New QuickReference.FlatButton()
        Me.txtStatus = New QuickReference.FlatLabel()
        Me.txtInfo = New QuickReference.FlatLabel()
        Me.FlatMini1 = New QuickReference.FlatMini()
        Me.lbClose = New System.Windows.Forms.Label()
        Me.tm1 = New System.Windows.Forms.Timer(Me.components)
        Me.frmSkin.SuspendLayout()
        Me.p1.SuspendLayout()
        Me.SuspendLayout()
        '
        'frmSkin
        '
        Me.frmSkin.BackColor = System.Drawing.Color.White
        Me.frmSkin.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.frmSkin.BorderColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.frmSkin.Controls.Add(Me.txtResult)
        Me.frmSkin.Controls.Add(Me.p1)
        Me.frmSkin.Controls.Add(Me.FlatMini1)
        Me.frmSkin.Controls.Add(Me.lbClose)
        Me.frmSkin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmSkin.FlatColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.frmSkin.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.frmSkin.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.frmSkin.HeaderMaximize = False
        Me.frmSkin.Location = New System.Drawing.Point(0, 0)
        Me.frmSkin.Name = "frmSkin"
        Me.frmSkin.Size = New System.Drawing.Size(700, 375)
        Me.frmSkin.TabIndex = 0
        Me.frmSkin.Text = "Create Reference Lists"
        '
        'txtResult
        '
        Me.txtResult.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtResult.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtResult.Enabled = False
        Me.txtResult.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtResult.ForeColor = System.Drawing.Color.Silver
        Me.txtResult.Location = New System.Drawing.Point(33, 145)
        Me.txtResult.MaxLength = 5000
        Me.txtResult.Multiline = True
        Me.txtResult.Name = "txtResult"
        Me.txtResult.ReadOnly = True
        Me.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Both
        Me.txtResult.Size = New System.Drawing.Size(641, 218)
        Me.txtResult.TabIndex = 17
        '
        'p1
        '
        Me.p1.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.p1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.p1.Controls.Add(Me.btnShow)
        Me.p1.Controls.Add(Me.txtStatus)
        Me.p1.Controls.Add(Me.txtInfo)
        Me.p1.Location = New System.Drawing.Point(33, 68)
        Me.p1.Name = "p1"
        Me.p1.Size = New System.Drawing.Size(641, 71)
        Me.p1.TabIndex = 16
        '
        'btnShow
        '
        Me.btnShow.BackColor = System.Drawing.Color.Transparent
        Me.btnShow.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnShow.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnShow.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShow.Location = New System.Drawing.Point(545, 3)
        Me.btnShow.Name = "btnShow"
        Me.btnShow.Rounded = False
        Me.btnShow.Size = New System.Drawing.Size(91, 63)
        Me.btnShow.TabIndex = 26
        Me.btnShow.Text = "Show Error URL"
        Me.btnShow.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnShow.Visible = False
        '
        'txtStatus
        '
        Me.txtStatus.AutoSize = True
        Me.txtStatus.BackColor = System.Drawing.Color.Transparent
        Me.txtStatus.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStatus.ForeColor = System.Drawing.Color.White
        Me.txtStatus.Location = New System.Drawing.Point(15, 37)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(136, 21)
        Me.txtStatus.TabIndex = 25
        Me.txtStatus.Text = "Status: Preparing..."
        '
        'txtInfo
        '
        Me.txtInfo.AutoSize = True
        Me.txtInfo.BackColor = System.Drawing.Color.Transparent
        Me.txtInfo.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInfo.ForeColor = System.Drawing.Color.White
        Me.txtInfo.Location = New System.Drawing.Point(16, 11)
        Me.txtInfo.Name = "txtInfo"
        Me.txtInfo.Size = New System.Drawing.Size(108, 21)
        Me.txtInfo.TabIndex = 24
        Me.txtInfo.Text = "Information: ..."
        '
        'FlatMini1
        '
        Me.FlatMini1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FlatMini1.BackColor = System.Drawing.Color.White
        Me.FlatMini1.BaseColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.FlatMini1.Font = New System.Drawing.Font("Marlett", 12.0!)
        Me.FlatMini1.Location = New System.Drawing.Point(656, -1)
        Me.FlatMini1.Name = "FlatMini1"
        Me.FlatMini1.Size = New System.Drawing.Size(18, 18)
        Me.FlatMini1.TabIndex = 15
        Me.FlatMini1.Text = "FlatMini1"
        Me.FlatMini1.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'lbClose
        '
        Me.lbClose.AutoSize = True
        Me.lbClose.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.lbClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lbClose.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbClose.ForeColor = System.Drawing.Color.White
        Me.lbClose.Location = New System.Drawing.Point(681, -2)
        Me.lbClose.Name = "lbClose"
        Me.lbClose.Size = New System.Drawing.Size(19, 21)
        Me.lbClose.TabIndex = 14
        Me.lbClose.Text = "x"
        '
        'tm1
        '
        Me.tm1.Enabled = True
        Me.tm1.Interval = 2000
        '
        'CreateRefLists
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(700, 375)
        Me.Controls.Add(Me.frmSkin)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CreateRefLists"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Create Reference Lists"
        Me.TransparencyKey = System.Drawing.Color.Fuchsia
        Me.frmSkin.ResumeLayout(False)
        Me.frmSkin.PerformLayout()
        Me.p1.ResumeLayout(False)
        Me.p1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents frmSkin As FormSkin
    Friend WithEvents FlatMini1 As FlatMini
    Friend WithEvents lbClose As Label
    Friend WithEvents p1 As Panel
    Friend WithEvents txtInfo As FlatLabel
    Friend WithEvents txtStatus As FlatLabel
    Friend WithEvents btnShow As FlatButton
    Friend WithEvents txtResult As TextBox
    Friend WithEvents tm1 As Timer
End Class
