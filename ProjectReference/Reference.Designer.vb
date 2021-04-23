<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Reference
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Reference))
        Me.panel1 = New System.Windows.Forms.Panel()
        Me.btnCreate = New System.Windows.Forms.Button()
        Me.txtStatus = New System.Windows.Forms.Label()
        Me.p1 = New System.Windows.Forms.Panel()
        Me.txtUrlInput = New System.Windows.Forms.Label()
        Me.txtTitle = New System.Windows.Forms.Label()
        Me.p2 = New System.Windows.Forms.Panel()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtYearPublic = New System.Windows.Forms.ComboBox()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtYear = New System.Windows.Forms.TextBox()
        Me.txtMonth = New System.Windows.Forms.TextBox()
        Me.txtDay = New System.Windows.Forms.TextBox()
        Me.txtLName = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtUrl = New System.Windows.Forms.TextBox()
        Me.txtSiteName = New System.Windows.Forms.TextBox()
        Me.txtFName = New System.Windows.Forms.TextBox()
        Me.txtPageName = New System.Windows.Forms.TextBox()
        Me.tmW = New System.Windows.Forms.Timer(Me.components)
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.grbref = New System.Windows.Forms.GroupBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtResult = New System.Windows.Forms.TextBox()
        Me.txtInText = New System.Windows.Forms.TextBox()
        Me.panel1.SuspendLayout()
        Me.p1.SuspendLayout()
        Me.p2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.grbref.SuspendLayout()
        Me.SuspendLayout()
        '
        'panel1
        '
        Me.panel1.BackColor = System.Drawing.Color.White
        Me.panel1.Controls.Add(Me.btnCreate)
        Me.panel1.Controls.Add(Me.txtStatus)
        Me.panel1.Controls.Add(Me.p1)
        Me.panel1.Location = New System.Drawing.Point(15, 15)
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New System.Drawing.Size(877, 128)
        Me.panel1.TabIndex = 22
        '
        'btnCreate
        '
        Me.btnCreate.BackColor = System.Drawing.Color.White
        Me.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCreate.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCreate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnCreate.Location = New System.Drawing.Point(702, 89)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.Size = New System.Drawing.Size(147, 32)
        Me.btnCreate.TabIndex = 24
        Me.btnCreate.Text = "&Edit Reference"
        Me.btnCreate.UseVisualStyleBackColor = False
        Me.btnCreate.Visible = False
        '
        'txtStatus
        '
        Me.txtStatus.AutoSize = True
        Me.txtStatus.Font = New System.Drawing.Font("Calibri", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStatus.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtStatus.Location = New System.Drawing.Point(30, 93)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(326, 23)
        Me.txtStatus.TabIndex = 21
        Me.txtStatus.Text = "Status: Getting information...Please wait!"
        '
        'p1
        '
        Me.p1.BackColor = System.Drawing.Color.White
        Me.p1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.p1.Controls.Add(Me.txtUrlInput)
        Me.p1.Controls.Add(Me.txtTitle)
        Me.p1.Location = New System.Drawing.Point(30, 15)
        Me.p1.Name = "p1"
        Me.p1.Size = New System.Drawing.Size(819, 66)
        Me.p1.TabIndex = 20
        '
        'txtUrlInput
        '
        Me.txtUrlInput.AutoSize = True
        Me.txtUrlInput.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUrlInput.Location = New System.Drawing.Point(13, 36)
        Me.txtUrlInput.Name = "txtUrlInput"
        Me.txtUrlInput.Size = New System.Drawing.Size(219, 19)
        Me.txtUrlInput.TabIndex = 1
        Me.txtUrlInput.Text = "https://translate.google.com.vn/"
        '
        'txtTitle
        '
        Me.txtTitle.AutoSize = True
        Me.txtTitle.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTitle.ForeColor = System.Drawing.Color.MediumBlue
        Me.txtTitle.Location = New System.Drawing.Point(12, 10)
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(145, 26)
        Me.txtTitle.TabIndex = 0
        Me.txtTitle.Text = "Title of Website"
        '
        'p2
        '
        Me.p2.BackColor = System.Drawing.Color.White
        Me.p2.Controls.Add(Me.GroupBox1)
        Me.p2.Location = New System.Drawing.Point(15, 280)
        Me.p2.Name = "p2"
        Me.p2.Size = New System.Drawing.Size(877, 308)
        Me.p2.TabIndex = 23
        Me.p2.Visible = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtYearPublic)
        Me.GroupBox1.Controls.Add(Me.btnUpdate)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.txtYear)
        Me.GroupBox1.Controls.Add(Me.txtMonth)
        Me.GroupBox1.Controls.Add(Me.txtDay)
        Me.GroupBox1.Controls.Add(Me.txtLName)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtUrl)
        Me.GroupBox1.Controls.Add(Me.txtSiteName)
        Me.GroupBox1.Controls.Add(Me.txtFName)
        Me.GroupBox1.Controls.Add(Me.txtPageName)
        Me.GroupBox1.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(30, 16)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(828, 284)
        Me.GroupBox1.TabIndex = 40
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Web Information"
        '
        'txtYearPublic
        '
        Me.txtYearPublic.FormattingEnabled = True
        Me.txtYearPublic.Location = New System.Drawing.Point(173, 154)
        Me.txtYearPublic.Name = "txtYearPublic"
        Me.txtYearPublic.Size = New System.Drawing.Size(646, 27)
        Me.txtYearPublic.TabIndex = 38
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.White
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Calibri", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnUpdate.Location = New System.Drawing.Point(663, 198)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(156, 70)
        Me.btnUpdate.TabIndex = 25
        Me.btnUpdate.Text = "&Update Reference"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(23, 247)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(92, 19)
        Me.Label3.TabIndex = 37
        Me.Label3.Text = "Access date:"
        '
        'txtYear
        '
        Me.txtYear.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtYear.Location = New System.Drawing.Point(499, 242)
        Me.txtYear.Name = "txtYear"
        Me.txtYear.Size = New System.Drawing.Size(147, 27)
        Me.txtYear.TabIndex = 36
        '
        'txtMonth
        '
        Me.txtMonth.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMonth.Location = New System.Drawing.Point(311, 242)
        Me.txtMonth.Name = "txtMonth"
        Me.txtMonth.Size = New System.Drawing.Size(182, 27)
        Me.txtMonth.TabIndex = 35
        '
        'txtDay
        '
        Me.txtDay.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDay.Location = New System.Drawing.Point(173, 242)
        Me.txtDay.Name = "txtDay"
        Me.txtDay.Size = New System.Drawing.Size(132, 27)
        Me.txtDay.TabIndex = 34
        '
        'txtLName
        '
        Me.txtLName.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLName.Location = New System.Drawing.Point(499, 63)
        Me.txtLName.Name = "txtLName"
        Me.txtLName.Size = New System.Drawing.Size(320, 27)
        Me.txtLName.TabIndex = 33
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(23, 203)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(39, 19)
        Me.Label6.TabIndex = 32
        Me.Label6.Text = "URL:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(23, 157)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(113, 19)
        Me.Label5.TabIndex = 31
        Me.Label5.Text = "Year published:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(23, 112)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(110, 19)
        Me.Label4.TabIndex = 30
        Me.Label4.Text = "Website name:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(23, 68)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(62, 19)
        Me.Label2.TabIndex = 29
        Me.Label2.Text = "Author:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(23, 27)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(77, 19)
        Me.Label1.TabIndex = 28
        Me.Label1.Text = "Page title:"
        '
        'txtUrl
        '
        Me.txtUrl.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUrl.Location = New System.Drawing.Point(173, 198)
        Me.txtUrl.Name = "txtUrl"
        Me.txtUrl.Size = New System.Drawing.Size(473, 27)
        Me.txtUrl.TabIndex = 27
        '
        'txtSiteName
        '
        Me.txtSiteName.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSiteName.Location = New System.Drawing.Point(173, 107)
        Me.txtSiteName.Name = "txtSiteName"
        Me.txtSiteName.Size = New System.Drawing.Size(646, 27)
        Me.txtSiteName.TabIndex = 25
        '
        'txtFName
        '
        Me.txtFName.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFName.Location = New System.Drawing.Point(173, 63)
        Me.txtFName.Name = "txtFName"
        Me.txtFName.Size = New System.Drawing.Size(320, 27)
        Me.txtFName.TabIndex = 24
        '
        'txtPageName
        '
        Me.txtPageName.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPageName.Location = New System.Drawing.Point(173, 23)
        Me.txtPageName.Name = "txtPageName"
        Me.txtPageName.Size = New System.Drawing.Size(646, 27)
        Me.txtPageName.TabIndex = 23
        '
        'tmW
        '
        Me.tmW.Enabled = True
        Me.tmW.Interval = 2000
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.grbref)
        Me.Panel2.Location = New System.Drawing.Point(15, 154)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(877, 110)
        Me.Panel2.TabIndex = 30
        '
        'grbref
        '
        Me.grbref.Controls.Add(Me.Label10)
        Me.grbref.Controls.Add(Me.Label9)
        Me.grbref.Controls.Add(Me.txtResult)
        Me.grbref.Controls.Add(Me.txtInText)
        Me.grbref.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grbref.Location = New System.Drawing.Point(30, 11)
        Me.grbref.Name = "grbref"
        Me.grbref.Size = New System.Drawing.Size(819, 90)
        Me.grbref.TabIndex = 29
        Me.grbref.TabStop = False
        Me.grbref.Text = "Reference"
        Me.grbref.Visible = False
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(7, 52)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(58, 19)
        Me.Label10.TabIndex = 27
        Me.Label10.Text = "In-text:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(7, 22)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(140, 19)
        Me.Label9.TabIndex = 26
        Me.Label9.Text = "Harvard Reference:"
        '
        'txtResult
        '
        Me.txtResult.BackColor = System.Drawing.Color.White
        Me.txtResult.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtResult.Location = New System.Drawing.Point(157, 19)
        Me.txtResult.Name = "txtResult"
        Me.txtResult.ReadOnly = True
        Me.txtResult.Size = New System.Drawing.Size(646, 27)
        Me.txtResult.TabIndex = 24
        '
        'txtInText
        '
        Me.txtInText.BackColor = System.Drawing.Color.White
        Me.txtInText.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtInText.Location = New System.Drawing.Point(157, 52)
        Me.txtInText.Name = "txtInText"
        Me.txtInText.ReadOnly = True
        Me.txtInText.Size = New System.Drawing.Size(646, 27)
        Me.txtInText.TabIndex = 25
        '
        'Reference
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(904, 613)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.p2)
        Me.Controls.Add(Me.panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Reference"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Create Reference"
        Me.panel1.ResumeLayout(False)
        Me.panel1.PerformLayout()
        Me.p1.ResumeLayout(False)
        Me.p1.PerformLayout()
        Me.p2.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.grbref.ResumeLayout(False)
        Me.grbref.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents panel1 As Panel
    Friend WithEvents p1 As Panel
    Friend WithEvents txtUrlInput As Label
    Friend WithEvents txtTitle As Label
    Friend WithEvents p2 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents txtYear As TextBox
    Friend WithEvents txtMonth As TextBox
    Friend WithEvents txtDay As TextBox
    Friend WithEvents txtLName As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtUrl As TextBox
    Friend WithEvents txtFName As TextBox
    Friend WithEvents txtSiteName As TextBox
    Friend WithEvents txtStatus As Label
    Friend WithEvents btnCreate As Button
    Friend WithEvents tmW As Timer
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents btnUpdate As Button
    Friend WithEvents txtYearPublic As ComboBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents grbref As GroupBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtResult As TextBox
    Friend WithEvents txtInText As TextBox
    Friend WithEvents txtPageName As TextBox
End Class
