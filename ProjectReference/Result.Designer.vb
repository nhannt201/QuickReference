<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ResultSearch
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ResultSearch))
        Me.frmSkin = New QuickReference.FormSkin()
        Me.lbClose = New System.Windows.Forms.Label()
        Me.btnR5 = New QuickReference.FlatButton()
        Me.p5 = New System.Windows.Forms.Panel()
        Me.txtUrl5 = New System.Windows.Forms.Label()
        Me.txtTitle5 = New System.Windows.Forms.Label()
        Me.btnR4 = New QuickReference.FlatButton()
        Me.p4 = New System.Windows.Forms.Panel()
        Me.txtUrl4 = New System.Windows.Forms.Label()
        Me.txtTitle4 = New System.Windows.Forms.Label()
        Me.btnR3 = New QuickReference.FlatButton()
        Me.p3 = New System.Windows.Forms.Panel()
        Me.txtUrl3 = New System.Windows.Forms.Label()
        Me.txtTitle3 = New System.Windows.Forms.Label()
        Me.btnR2 = New QuickReference.FlatButton()
        Me.p2 = New System.Windows.Forms.Panel()
        Me.txtUrl2 = New System.Windows.Forms.Label()
        Me.txtTitle2 = New System.Windows.Forms.Label()
        Me.btnR1 = New QuickReference.FlatButton()
        Me.p1 = New System.Windows.Forms.Panel()
        Me.txtUrl1 = New System.Windows.Forms.Label()
        Me.txtTitle1 = New System.Windows.Forms.Label()
        Me.frmSkin.SuspendLayout()
        Me.p5.SuspendLayout()
        Me.p4.SuspendLayout()
        Me.p3.SuspendLayout()
        Me.p2.SuspendLayout()
        Me.p1.SuspendLayout()
        Me.SuspendLayout()
        '
        'frmSkin
        '
        Me.frmSkin.BackColor = System.Drawing.Color.White
        Me.frmSkin.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.frmSkin.BorderColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.frmSkin.Controls.Add(Me.lbClose)
        Me.frmSkin.Controls.Add(Me.btnR5)
        Me.frmSkin.Controls.Add(Me.p5)
        Me.frmSkin.Controls.Add(Me.btnR4)
        Me.frmSkin.Controls.Add(Me.p4)
        Me.frmSkin.Controls.Add(Me.btnR3)
        Me.frmSkin.Controls.Add(Me.p3)
        Me.frmSkin.Controls.Add(Me.btnR2)
        Me.frmSkin.Controls.Add(Me.p2)
        Me.frmSkin.Controls.Add(Me.btnR1)
        Me.frmSkin.Controls.Add(Me.p1)
        Me.frmSkin.Dock = System.Windows.Forms.DockStyle.Fill
        Me.frmSkin.FlatColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.frmSkin.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.frmSkin.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.frmSkin.HeaderMaximize = False
        Me.frmSkin.Location = New System.Drawing.Point(0, 0)
        Me.frmSkin.Name = "frmSkin"
        Me.frmSkin.Size = New System.Drawing.Size(651, 500)
        Me.frmSkin.TabIndex = 0
        Me.frmSkin.Text = "Search Reference Results"
        '
        'lbClose
        '
        Me.lbClose.AutoSize = True
        Me.lbClose.BackColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.lbClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.lbClose.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbClose.ForeColor = System.Drawing.Color.White
        Me.lbClose.Location = New System.Drawing.Point(633, -3)
        Me.lbClose.Name = "lbClose"
        Me.lbClose.Size = New System.Drawing.Size(19, 21)
        Me.lbClose.TabIndex = 11
        Me.lbClose.Text = "x"
        '
        'btnR5
        '
        Me.btnR5.BackColor = System.Drawing.Color.Transparent
        Me.btnR5.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnR5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnR5.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnR5.Location = New System.Drawing.Point(522, 412)
        Me.btnR5.Name = "btnR5"
        Me.btnR5.Rounded = False
        Me.btnR5.Size = New System.Drawing.Size(106, 66)
        Me.btnR5.TabIndex = 10
        Me.btnR5.Text = "Reference"
        Me.btnR5.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'p5
        '
        Me.p5.BackColor = System.Drawing.Color.DimGray
        Me.p5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.p5.Controls.Add(Me.txtUrl5)
        Me.p5.Controls.Add(Me.txtTitle5)
        Me.p5.Location = New System.Drawing.Point(22, 412)
        Me.p5.Name = "p5"
        Me.p5.Size = New System.Drawing.Size(481, 66)
        Me.p5.TabIndex = 9
        '
        'txtUrl5
        '
        Me.txtUrl5.AutoSize = True
        Me.txtUrl5.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUrl5.ForeColor = System.Drawing.Color.White
        Me.txtUrl5.Location = New System.Drawing.Point(13, 36)
        Me.txtUrl5.Name = "txtUrl5"
        Me.txtUrl5.Size = New System.Drawing.Size(219, 19)
        Me.txtUrl5.TabIndex = 1
        Me.txtUrl5.Text = "https://translate.google.com.vn/"
        '
        'txtTitle5
        '
        Me.txtTitle5.AutoSize = True
        Me.txtTitle5.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTitle5.ForeColor = System.Drawing.Color.LightSkyBlue
        Me.txtTitle5.Location = New System.Drawing.Point(12, 10)
        Me.txtTitle5.Name = "txtTitle5"
        Me.txtTitle5.Size = New System.Drawing.Size(145, 26)
        Me.txtTitle5.TabIndex = 0
        Me.txtTitle5.Text = "Title of Website"
        '
        'btnR4
        '
        Me.btnR4.BackColor = System.Drawing.Color.Transparent
        Me.btnR4.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnR4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnR4.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnR4.Location = New System.Drawing.Point(522, 326)
        Me.btnR4.Name = "btnR4"
        Me.btnR4.Rounded = False
        Me.btnR4.Size = New System.Drawing.Size(106, 66)
        Me.btnR4.TabIndex = 8
        Me.btnR4.Text = "Reference"
        Me.btnR4.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'p4
        '
        Me.p4.BackColor = System.Drawing.Color.DimGray
        Me.p4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.p4.Controls.Add(Me.txtUrl4)
        Me.p4.Controls.Add(Me.txtTitle4)
        Me.p4.Location = New System.Drawing.Point(22, 326)
        Me.p4.Name = "p4"
        Me.p4.Size = New System.Drawing.Size(481, 66)
        Me.p4.TabIndex = 7
        '
        'txtUrl4
        '
        Me.txtUrl4.AutoSize = True
        Me.txtUrl4.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUrl4.ForeColor = System.Drawing.Color.White
        Me.txtUrl4.Location = New System.Drawing.Point(13, 36)
        Me.txtUrl4.Name = "txtUrl4"
        Me.txtUrl4.Size = New System.Drawing.Size(219, 19)
        Me.txtUrl4.TabIndex = 1
        Me.txtUrl4.Text = "https://translate.google.com.vn/"
        '
        'txtTitle4
        '
        Me.txtTitle4.AutoSize = True
        Me.txtTitle4.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTitle4.ForeColor = System.Drawing.Color.LightSkyBlue
        Me.txtTitle4.Location = New System.Drawing.Point(12, 10)
        Me.txtTitle4.Name = "txtTitle4"
        Me.txtTitle4.Size = New System.Drawing.Size(145, 26)
        Me.txtTitle4.TabIndex = 0
        Me.txtTitle4.Text = "Title of Website"
        '
        'btnR3
        '
        Me.btnR3.BackColor = System.Drawing.Color.Transparent
        Me.btnR3.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnR3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnR3.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnR3.Location = New System.Drawing.Point(522, 239)
        Me.btnR3.Name = "btnR3"
        Me.btnR3.Rounded = False
        Me.btnR3.Size = New System.Drawing.Size(106, 66)
        Me.btnR3.TabIndex = 6
        Me.btnR3.Text = "Reference"
        Me.btnR3.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'p3
        '
        Me.p3.BackColor = System.Drawing.Color.DimGray
        Me.p3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.p3.Controls.Add(Me.txtUrl3)
        Me.p3.Controls.Add(Me.txtTitle3)
        Me.p3.Location = New System.Drawing.Point(22, 239)
        Me.p3.Name = "p3"
        Me.p3.Size = New System.Drawing.Size(481, 66)
        Me.p3.TabIndex = 5
        '
        'txtUrl3
        '
        Me.txtUrl3.AutoSize = True
        Me.txtUrl3.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUrl3.ForeColor = System.Drawing.Color.White
        Me.txtUrl3.Location = New System.Drawing.Point(13, 36)
        Me.txtUrl3.Name = "txtUrl3"
        Me.txtUrl3.Size = New System.Drawing.Size(219, 19)
        Me.txtUrl3.TabIndex = 1
        Me.txtUrl3.Text = "https://translate.google.com.vn/"
        '
        'txtTitle3
        '
        Me.txtTitle3.AutoSize = True
        Me.txtTitle3.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTitle3.ForeColor = System.Drawing.Color.LightSkyBlue
        Me.txtTitle3.Location = New System.Drawing.Point(12, 10)
        Me.txtTitle3.Name = "txtTitle3"
        Me.txtTitle3.Size = New System.Drawing.Size(145, 26)
        Me.txtTitle3.TabIndex = 0
        Me.txtTitle3.Text = "Title of Website"
        '
        'btnR2
        '
        Me.btnR2.BackColor = System.Drawing.Color.Transparent
        Me.btnR2.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnR2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnR2.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnR2.Location = New System.Drawing.Point(522, 152)
        Me.btnR2.Name = "btnR2"
        Me.btnR2.Rounded = False
        Me.btnR2.Size = New System.Drawing.Size(106, 66)
        Me.btnR2.TabIndex = 4
        Me.btnR2.Text = "Reference"
        Me.btnR2.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'p2
        '
        Me.p2.BackColor = System.Drawing.Color.DimGray
        Me.p2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.p2.Controls.Add(Me.txtUrl2)
        Me.p2.Controls.Add(Me.txtTitle2)
        Me.p2.Location = New System.Drawing.Point(22, 152)
        Me.p2.Name = "p2"
        Me.p2.Size = New System.Drawing.Size(481, 66)
        Me.p2.TabIndex = 3
        '
        'txtUrl2
        '
        Me.txtUrl2.AutoSize = True
        Me.txtUrl2.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUrl2.ForeColor = System.Drawing.Color.White
        Me.txtUrl2.Location = New System.Drawing.Point(13, 36)
        Me.txtUrl2.Name = "txtUrl2"
        Me.txtUrl2.Size = New System.Drawing.Size(219, 19)
        Me.txtUrl2.TabIndex = 1
        Me.txtUrl2.Text = "https://translate.google.com.vn/"
        '
        'txtTitle2
        '
        Me.txtTitle2.AutoSize = True
        Me.txtTitle2.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTitle2.ForeColor = System.Drawing.Color.LightSkyBlue
        Me.txtTitle2.Location = New System.Drawing.Point(12, 10)
        Me.txtTitle2.Name = "txtTitle2"
        Me.txtTitle2.Size = New System.Drawing.Size(145, 26)
        Me.txtTitle2.TabIndex = 0
        Me.txtTitle2.Text = "Title of Website"
        '
        'btnR1
        '
        Me.btnR1.BackColor = System.Drawing.Color.Transparent
        Me.btnR1.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnR1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnR1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnR1.Location = New System.Drawing.Point(522, 65)
        Me.btnR1.Name = "btnR1"
        Me.btnR1.Rounded = False
        Me.btnR1.Size = New System.Drawing.Size(106, 66)
        Me.btnR1.TabIndex = 2
        Me.btnR1.Text = "Reference"
        Me.btnR1.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'p1
        '
        Me.p1.BackColor = System.Drawing.Color.DimGray
        Me.p1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.p1.Controls.Add(Me.txtUrl1)
        Me.p1.Controls.Add(Me.txtTitle1)
        Me.p1.Location = New System.Drawing.Point(22, 65)
        Me.p1.Name = "p1"
        Me.p1.Size = New System.Drawing.Size(481, 66)
        Me.p1.TabIndex = 1
        '
        'txtUrl1
        '
        Me.txtUrl1.AutoSize = True
        Me.txtUrl1.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUrl1.ForeColor = System.Drawing.Color.White
        Me.txtUrl1.Location = New System.Drawing.Point(13, 36)
        Me.txtUrl1.Name = "txtUrl1"
        Me.txtUrl1.Size = New System.Drawing.Size(219, 19)
        Me.txtUrl1.TabIndex = 1
        Me.txtUrl1.Text = "https://translate.google.com.vn/"
        '
        'txtTitle1
        '
        Me.txtTitle1.AutoSize = True
        Me.txtTitle1.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTitle1.ForeColor = System.Drawing.Color.LightSkyBlue
        Me.txtTitle1.Location = New System.Drawing.Point(12, 10)
        Me.txtTitle1.Name = "txtTitle1"
        Me.txtTitle1.Size = New System.Drawing.Size(145, 26)
        Me.txtTitle1.TabIndex = 0
        Me.txtTitle1.Text = "Title of Website"
        '
        'ResultSearch
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(651, 500)
        Me.Controls.Add(Me.frmSkin)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ResultSearch"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Search Results"
        Me.TransparencyKey = System.Drawing.Color.Fuchsia
        Me.frmSkin.ResumeLayout(False)
        Me.frmSkin.PerformLayout()
        Me.p5.ResumeLayout(False)
        Me.p5.PerformLayout()
        Me.p4.ResumeLayout(False)
        Me.p4.PerformLayout()
        Me.p3.ResumeLayout(False)
        Me.p3.PerformLayout()
        Me.p2.ResumeLayout(False)
        Me.p2.PerformLayout()
        Me.p1.ResumeLayout(False)
        Me.p1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents frmSkin As FormSkin
    Friend WithEvents btnR1 As FlatButton
    Friend WithEvents p1 As Panel
    Friend WithEvents txtUrl1 As Label
    Friend WithEvents txtTitle1 As Label
    Friend WithEvents btnR4 As FlatButton
    Friend WithEvents p4 As Panel
    Friend WithEvents txtUrl4 As Label
    Friend WithEvents txtTitle4 As Label
    Friend WithEvents btnR3 As FlatButton
    Friend WithEvents p3 As Panel
    Friend WithEvents txtUrl3 As Label
    Friend WithEvents txtTitle3 As Label
    Friend WithEvents btnR2 As FlatButton
    Friend WithEvents p2 As Panel
    Friend WithEvents txtUrl2 As Label
    Friend WithEvents txtTitle2 As Label
    Friend WithEvents btnR5 As FlatButton
    Friend WithEvents p5 As Panel
    Friend WithEvents txtUrl5 As Label
    Friend WithEvents txtTitle5 As Label
    Friend WithEvents lbClose As Label
End Class
