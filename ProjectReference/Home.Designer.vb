<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Home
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Home))
        Me.FormSkin1 = New QuickReference.FormSkin()
        Me.txtStatus = New QuickReference.FlatStatusBar()
        Me.FlatTabControl1 = New QuickReference.FlatTabControl()
        Me.tab1 = New System.Windows.Forms.TabPage()
        Me.txtInput = New System.Windows.Forms.TextBox()
        Me.btnResult = New QuickReference.FlatButton()
        Me.btnSearch = New QuickReference.FlatButton()
        Me.tab2 = New System.Windows.Forms.TabPage()
        Me.txtInput2 = New System.Windows.Forms.TextBox()
        Me.btnCreate = New QuickReference.FlatButton()
        Me.tab3 = New System.Windows.Forms.TabPage()
        Me.btnReload = New QuickReference.FlatButton()
        Me.btnDelete = New QuickReference.FlatButton()
        Me.txtHistory = New System.Windows.Forms.TextBox()
        Me.tab4 = New System.Windows.Forms.TabPage()
        Me.txtIntro = New System.Windows.Forms.TextBox()
        Me.lbNameVer = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.FlatMini1 = New QuickReference.FlatMini()
        Me.FlatClose1 = New QuickReference.FlatClose()
        Me.FormSkin1.SuspendLayout()
        Me.FlatTabControl1.SuspendLayout()
        Me.tab1.SuspendLayout()
        Me.tab2.SuspendLayout()
        Me.tab3.SuspendLayout()
        Me.tab4.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'FormSkin1
        '
        Me.FormSkin1.BackColor = System.Drawing.Color.White
        Me.FormSkin1.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.FormSkin1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.FormSkin1.Controls.Add(Me.txtStatus)
        Me.FormSkin1.Controls.Add(Me.FlatTabControl1)
        Me.FormSkin1.Controls.Add(Me.FlatMini1)
        Me.FormSkin1.Controls.Add(Me.FlatClose1)
        Me.FormSkin1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FormSkin1.FlatColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.FormSkin1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormSkin1.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.FormSkin1.HeaderMaximize = False
        Me.FormSkin1.Location = New System.Drawing.Point(0, 0)
        Me.FormSkin1.Name = "FormSkin1"
        Me.FormSkin1.Size = New System.Drawing.Size(799, 359)
        Me.FormSkin1.TabIndex = 0
        Me.FormSkin1.Text = "Quick Reference"
        '
        'txtStatus
        '
        Me.txtStatus.BaseColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtStatus.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.txtStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStatus.ForeColor = System.Drawing.Color.White
        Me.txtStatus.Location = New System.Drawing.Point(0, 338)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.RectColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.txtStatus.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.txtStatus.ShowTimeDate = False
        Me.txtStatus.Size = New System.Drawing.Size(799, 21)
        Me.txtStatus.TabIndex = 6
        Me.txtStatus.Text = "Status: No action"
        Me.txtStatus.TextColor = System.Drawing.Color.White
        '
        'FlatTabControl1
        '
        Me.FlatTabControl1.ActiveColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.FlatTabControl1.BaseColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.FlatTabControl1.Controls.Add(Me.tab1)
        Me.FlatTabControl1.Controls.Add(Me.tab2)
        Me.FlatTabControl1.Controls.Add(Me.tab3)
        Me.FlatTabControl1.Controls.Add(Me.tab4)
        Me.FlatTabControl1.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlatTabControl1.ItemSize = New System.Drawing.Size(160, 40)
        Me.FlatTabControl1.Location = New System.Drawing.Point(12, 62)
        Me.FlatTabControl1.Name = "FlatTabControl1"
        Me.FlatTabControl1.SelectedIndex = 0
        Me.FlatTabControl1.Size = New System.Drawing.Size(775, 270)
        Me.FlatTabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
        Me.FlatTabControl1.TabIndex = 2
        '
        'tab1
        '
        Me.tab1.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.tab1.Controls.Add(Me.txtInput)
        Me.tab1.Controls.Add(Me.btnResult)
        Me.tab1.Controls.Add(Me.btnSearch)
        Me.tab1.Location = New System.Drawing.Point(4, 44)
        Me.tab1.Name = "tab1"
        Me.tab1.Padding = New System.Windows.Forms.Padding(3)
        Me.tab1.Size = New System.Drawing.Size(767, 222)
        Me.tab1.TabIndex = 0
        Me.tab1.Text = "Search Reference"
        '
        'txtInput
        '
        Me.txtInput.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtInput.Font = New System.Drawing.Font("Segoe UI", 15.75!)
        Me.txtInput.ForeColor = System.Drawing.Color.Silver
        Me.txtInput.Location = New System.Drawing.Point(6, 6)
        Me.txtInput.MaxLength = 5000
        Me.txtInput.Multiline = True
        Me.txtInput.Name = "txtInput"
        Me.txtInput.Size = New System.Drawing.Size(753, 169)
        Me.txtInput.TabIndex = 5
        Me.txtInput.Text = "Past Content here"
        '
        'btnResult
        '
        Me.btnResult.BackColor = System.Drawing.Color.Transparent
        Me.btnResult.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnResult.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnResult.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnResult.Location = New System.Drawing.Point(518, 181)
        Me.btnResult.Name = "btnResult"
        Me.btnResult.Rounded = False
        Me.btnResult.Size = New System.Drawing.Size(128, 35)
        Me.btnResult.TabIndex = 4
        Me.btnResult.Text = "View results"
        Me.btnResult.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnResult.Visible = False
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.Transparent
        Me.btnSearch.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnSearch.Location = New System.Drawing.Point(652, 181)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Rounded = False
        Me.btnSearch.Size = New System.Drawing.Size(107, 35)
        Me.btnSearch.TabIndex = 3
        Me.btnSearch.Text = "Search"
        Me.btnSearch.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'tab2
        '
        Me.tab2.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.tab2.Controls.Add(Me.txtInput2)
        Me.tab2.Controls.Add(Me.btnCreate)
        Me.tab2.Location = New System.Drawing.Point(4, 44)
        Me.tab2.Name = "tab2"
        Me.tab2.Padding = New System.Windows.Forms.Padding(3)
        Me.tab2.Size = New System.Drawing.Size(767, 222)
        Me.tab2.TabIndex = 1
        Me.tab2.Text = "Create Reference"
        '
        'txtInput2
        '
        Me.txtInput2.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtInput2.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtInput2.Font = New System.Drawing.Font("Segoe UI", 15.75!)
        Me.txtInput2.ForeColor = System.Drawing.Color.Silver
        Me.txtInput2.Location = New System.Drawing.Point(6, 6)
        Me.txtInput2.MaxLength = 32000
        Me.txtInput2.Multiline = True
        Me.txtInput2.Name = "txtInput2"
        Me.txtInput2.Size = New System.Drawing.Size(753, 169)
        Me.txtInput2.TabIndex = 6
        Me.txtInput2.Text = "Past URL or List URL here"
        '
        'btnCreate
        '
        Me.btnCreate.BackColor = System.Drawing.Color.Transparent
        Me.btnCreate.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnCreate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCreate.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnCreate.Location = New System.Drawing.Point(652, 181)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.Rounded = False
        Me.btnCreate.Size = New System.Drawing.Size(107, 35)
        Me.btnCreate.TabIndex = 4
        Me.btnCreate.Text = "Create"
        Me.btnCreate.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'tab3
        '
        Me.tab3.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.tab3.Controls.Add(Me.btnReload)
        Me.tab3.Controls.Add(Me.btnDelete)
        Me.tab3.Controls.Add(Me.txtHistory)
        Me.tab3.Location = New System.Drawing.Point(4, 44)
        Me.tab3.Name = "tab3"
        Me.tab3.Size = New System.Drawing.Size(767, 222)
        Me.tab3.TabIndex = 2
        Me.tab3.Text = "Reference History"
        '
        'btnReload
        '
        Me.btnReload.BackColor = System.Drawing.Color.Transparent
        Me.btnReload.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnReload.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReload.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnReload.Location = New System.Drawing.Point(539, 181)
        Me.btnReload.Name = "btnReload"
        Me.btnReload.Rounded = False
        Me.btnReload.Size = New System.Drawing.Size(107, 35)
        Me.btnReload.TabIndex = 9
        Me.btnReload.Text = "Refresh"
        Me.btnReload.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.Transparent
        Me.btnDelete.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnDelete.Location = New System.Drawing.Point(652, 181)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Rounded = False
        Me.btnDelete.Size = New System.Drawing.Size(107, 35)
        Me.btnDelete.TabIndex = 8
        Me.btnDelete.Text = "Clear History"
        Me.btnDelete.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'txtHistory
        '
        Me.txtHistory.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtHistory.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtHistory.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtHistory.ForeColor = System.Drawing.Color.Silver
        Me.txtHistory.Location = New System.Drawing.Point(6, 6)
        Me.txtHistory.MaxLength = 30000
        Me.txtHistory.Multiline = True
        Me.txtHistory.Name = "txtHistory"
        Me.txtHistory.ReadOnly = True
        Me.txtHistory.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtHistory.Size = New System.Drawing.Size(753, 169)
        Me.txtHistory.TabIndex = 7
        '
        'tab4
        '
        Me.tab4.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.tab4.Controls.Add(Me.txtIntro)
        Me.tab4.Controls.Add(Me.lbNameVer)
        Me.tab4.Controls.Add(Me.PictureBox1)
        Me.tab4.Location = New System.Drawing.Point(4, 44)
        Me.tab4.Name = "tab4"
        Me.tab4.Size = New System.Drawing.Size(767, 222)
        Me.tab4.TabIndex = 3
        Me.tab4.Text = "About Us"
        '
        'txtIntro
        '
        Me.txtIntro.BackColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.txtIntro.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtIntro.Font = New System.Drawing.Font("Segoe UI", 15.75!)
        Me.txtIntro.ForeColor = System.Drawing.Color.Silver
        Me.txtIntro.Location = New System.Drawing.Point(223, 70)
        Me.txtIntro.Multiline = True
        Me.txtIntro.Name = "txtIntro"
        Me.txtIntro.ReadOnly = True
        Me.txtIntro.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtIntro.Size = New System.Drawing.Size(524, 130)
        Me.txtIntro.TabIndex = 7
        Me.txtIntro.Text = "The tool was built to help students easily References websites."
        '
        'lbNameVer
        '
        Me.lbNameVer.AutoSize = True
        Me.lbNameVer.Font = New System.Drawing.Font("Segoe UI", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbNameVer.ForeColor = System.Drawing.Color.Silver
        Me.lbNameVer.Location = New System.Drawing.Point(215, 22)
        Me.lbNameVer.Name = "lbNameVer"
        Me.lbNameVer.Size = New System.Drawing.Size(261, 45)
        Me.lbNameVer.TabIndex = 6
        Me.lbNameVer.Text = "Quick Reference"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(37, 22)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(163, 178)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 5
        Me.PictureBox1.TabStop = False
        '
        'FlatMini1
        '
        Me.FlatMini1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FlatMini1.BackColor = System.Drawing.Color.White
        Me.FlatMini1.BaseColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.FlatMini1.Font = New System.Drawing.Font("Marlett", 12.0!)
        Me.FlatMini1.Location = New System.Drawing.Point(757, 0)
        Me.FlatMini1.Name = "FlatMini1"
        Me.FlatMini1.Size = New System.Drawing.Size(18, 18)
        Me.FlatMini1.TabIndex = 1
        Me.FlatMini1.Text = "FlatMini1"
        Me.FlatMini1.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'FlatClose1
        '
        Me.FlatClose1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FlatClose1.BackColor = System.Drawing.Color.White
        Me.FlatClose1.BaseColor = System.Drawing.Color.FromArgb(CType(CType(168, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.FlatClose1.Font = New System.Drawing.Font("Marlett", 10.0!)
        Me.FlatClose1.Location = New System.Drawing.Point(781, 0)
        Me.FlatClose1.Name = "FlatClose1"
        Me.FlatClose1.Size = New System.Drawing.Size(18, 18)
        Me.FlatClose1.TabIndex = 0
        Me.FlatClose1.Text = "FlatClose1"
        Me.FlatClose1.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'Home
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(799, 359)
        Me.Controls.Add(Me.FormSkin1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Home"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Home"
        Me.TransparencyKey = System.Drawing.Color.Fuchsia
        Me.FormSkin1.ResumeLayout(False)
        Me.FlatTabControl1.ResumeLayout(False)
        Me.tab1.ResumeLayout(False)
        Me.tab1.PerformLayout()
        Me.tab2.ResumeLayout(False)
        Me.tab2.PerformLayout()
        Me.tab3.ResumeLayout(False)
        Me.tab3.PerformLayout()
        Me.tab4.ResumeLayout(False)
        Me.tab4.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents FormSkin1 As FormSkin
    Friend WithEvents FlatClose1 As FlatClose
    Friend WithEvents FlatMini1 As FlatMini
    Friend WithEvents FlatTabControl1 As FlatTabControl
    Friend WithEvents tab1 As TabPage
    Friend WithEvents tab2 As TabPage
    Friend WithEvents tab3 As TabPage
    Friend WithEvents tab4 As TabPage
    Friend WithEvents txtStatus As FlatStatusBar
    Friend WithEvents btnResult As FlatButton
    Friend WithEvents btnSearch As FlatButton
    Friend WithEvents btnCreate As FlatButton
    Friend WithEvents txtInput As TextBox
    Friend WithEvents txtInput2 As TextBox
    Friend WithEvents txtIntro As TextBox
    Friend WithEvents lbNameVer As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtHistory As TextBox
    Friend WithEvents btnDelete As FlatButton
    Friend WithEvents btnReload As FlatButton
End Class
