<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateRef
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CreateRef))
        Me.tmW = New System.Windows.Forms.Timer(Me.components)
        Me.FormSkin1 = New QuickReference.FormSkin()
        Me.btnUpdate = New QuickReference.FlatButton()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.txtYear = New System.Windows.Forms.TextBox()
        Me.txtMonth = New System.Windows.Forms.TextBox()
        Me.txtDay = New System.Windows.Forms.TextBox()
        Me.txtUrl = New System.Windows.Forms.TextBox()
        Me.txtSiteName = New System.Windows.Forms.TextBox()
        Me.txtPageName = New System.Windows.Forms.TextBox()
        Me.txtFName = New System.Windows.Forms.TextBox()
        Me.txtLName = New System.Windows.Forms.TextBox()
        Me.txtYearPublic = New QuickReference.FlatComboBox()
        Me.FlatLabel7 = New QuickReference.FlatLabel()
        Me.FlatLabel8 = New QuickReference.FlatLabel()
        Me.FlatLabel5 = New QuickReference.FlatLabel()
        Me.FlatLabel6 = New QuickReference.FlatLabel()
        Me.FlatLabel3 = New QuickReference.FlatLabel()
        Me.FlatLabel4 = New QuickReference.FlatLabel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.txtInText = New System.Windows.Forms.TextBox()
        Me.txtResult = New System.Windows.Forms.TextBox()
        Me.FlatLabel2 = New QuickReference.FlatLabel()
        Me.FlatLabel1 = New QuickReference.FlatLabel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnCreate = New QuickReference.FlatButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtStatus = New QuickReference.FlatLabel()
        Me.p1 = New System.Windows.Forms.Panel()
        Me.txtUrlInput = New System.Windows.Forms.Label()
        Me.txtTitle = New System.Windows.Forms.Label()
        Me.FlatMini1 = New QuickReference.FlatMini()
        Me.lbClose = New System.Windows.Forms.Label()
        Me.FormSkin1.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.p1.SuspendLayout()
        Me.SuspendLayout()
        '
        'tmW
        '
        Me.tmW.Enabled = True
        Me.tmW.Interval = 2000
        '
        'FormSkin1
        '
        Me.FormSkin1.BackColor = System.Drawing.Color.White
        Me.FormSkin1.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(73, Byte), Integer))
        Me.FormSkin1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(58, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.FormSkin1.Controls.Add(Me.btnUpdate)
        Me.FormSkin1.Controls.Add(Me.Panel3)
        Me.FormSkin1.Controls.Add(Me.Panel2)
        Me.FormSkin1.Controls.Add(Me.btnCreate)
        Me.FormSkin1.Controls.Add(Me.Panel1)
        Me.FormSkin1.Controls.Add(Me.p1)
        Me.FormSkin1.Controls.Add(Me.FlatMini1)
        Me.FormSkin1.Controls.Add(Me.lbClose)
        Me.FormSkin1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.FormSkin1.FlatColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.FormSkin1.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.FormSkin1.HeaderColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.FormSkin1.HeaderMaximize = False
        Me.FormSkin1.Location = New System.Drawing.Point(0, 0)
        Me.FormSkin1.Name = "FormSkin1"
        Me.FormSkin1.Size = New System.Drawing.Size(691, 201)
        Me.FormSkin1.TabIndex = 0
        Me.FormSkin1.Text = "Create Reference"
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.Transparent
        Me.btnUpdate.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUpdate.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.btnUpdate.Location = New System.Drawing.Point(25, 641)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Rounded = False
        Me.btnUpdate.Size = New System.Drawing.Size(641, 33)
        Me.btnUpdate.TabIndex = 17
        Me.btnUpdate.Text = "Update Reference"
        Me.btnUpdate.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.DimGray
        Me.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel3.Controls.Add(Me.txtYear)
        Me.Panel3.Controls.Add(Me.txtMonth)
        Me.Panel3.Controls.Add(Me.txtDay)
        Me.Panel3.Controls.Add(Me.txtUrl)
        Me.Panel3.Controls.Add(Me.txtSiteName)
        Me.Panel3.Controls.Add(Me.txtPageName)
        Me.Panel3.Controls.Add(Me.txtFName)
        Me.Panel3.Controls.Add(Me.txtLName)
        Me.Panel3.Controls.Add(Me.txtYearPublic)
        Me.Panel3.Controls.Add(Me.FlatLabel7)
        Me.Panel3.Controls.Add(Me.FlatLabel8)
        Me.Panel3.Controls.Add(Me.FlatLabel5)
        Me.Panel3.Controls.Add(Me.FlatLabel6)
        Me.Panel3.Controls.Add(Me.FlatLabel3)
        Me.Panel3.Controls.Add(Me.FlatLabel4)
        Me.Panel3.Controls.Add(Me.Label1)
        Me.Panel3.Location = New System.Drawing.Point(25, 365)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(641, 270)
        Me.Panel3.TabIndex = 26
        '
        'txtYear
        '
        Me.txtYear.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtYear.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtYear.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtYear.ForeColor = System.Drawing.Color.Silver
        Me.txtYear.Location = New System.Drawing.Point(505, 220)
        Me.txtYear.MaxLength = 5000
        Me.txtYear.Name = "txtYear"
        Me.txtYear.Size = New System.Drawing.Size(108, 22)
        Me.txtYear.TabIndex = 24
        '
        'txtMonth
        '
        Me.txtMonth.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtMonth.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtMonth.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtMonth.ForeColor = System.Drawing.Color.Silver
        Me.txtMonth.Location = New System.Drawing.Point(321, 220)
        Me.txtMonth.MaxLength = 5000
        Me.txtMonth.Name = "txtMonth"
        Me.txtMonth.Size = New System.Drawing.Size(178, 22)
        Me.txtMonth.TabIndex = 23
        '
        'txtDay
        '
        Me.txtDay.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtDay.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtDay.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtDay.ForeColor = System.Drawing.Color.Silver
        Me.txtDay.Location = New System.Drawing.Point(137, 220)
        Me.txtDay.MaxLength = 5000
        Me.txtDay.Name = "txtDay"
        Me.txtDay.Size = New System.Drawing.Size(178, 22)
        Me.txtDay.TabIndex = 22
        '
        'txtUrl
        '
        Me.txtUrl.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtUrl.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtUrl.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtUrl.ForeColor = System.Drawing.Color.Silver
        Me.txtUrl.Location = New System.Drawing.Point(137, 185)
        Me.txtUrl.MaxLength = 5000
        Me.txtUrl.Name = "txtUrl"
        Me.txtUrl.Size = New System.Drawing.Size(476, 22)
        Me.txtUrl.TabIndex = 21
        '
        'txtSiteName
        '
        Me.txtSiteName.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtSiteName.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtSiteName.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtSiteName.ForeColor = System.Drawing.Color.Silver
        Me.txtSiteName.Location = New System.Drawing.Point(137, 115)
        Me.txtSiteName.MaxLength = 5000
        Me.txtSiteName.Name = "txtSiteName"
        Me.txtSiteName.Size = New System.Drawing.Size(476, 22)
        Me.txtSiteName.TabIndex = 20
        '
        'txtPageName
        '
        Me.txtPageName.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtPageName.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtPageName.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtPageName.ForeColor = System.Drawing.Color.Silver
        Me.txtPageName.Location = New System.Drawing.Point(137, 82)
        Me.txtPageName.MaxLength = 5000
        Me.txtPageName.Name = "txtPageName"
        Me.txtPageName.Size = New System.Drawing.Size(476, 22)
        Me.txtPageName.TabIndex = 19
        '
        'txtFName
        '
        Me.txtFName.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtFName.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtFName.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtFName.ForeColor = System.Drawing.Color.Silver
        Me.txtFName.Location = New System.Drawing.Point(137, 42)
        Me.txtFName.MaxLength = 5000
        Me.txtFName.Name = "txtFName"
        Me.txtFName.Size = New System.Drawing.Size(264, 22)
        Me.txtFName.TabIndex = 18
        '
        'txtLName
        '
        Me.txtLName.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtLName.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtLName.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtLName.ForeColor = System.Drawing.Color.Silver
        Me.txtLName.Location = New System.Drawing.Point(407, 42)
        Me.txtLName.MaxLength = 5000
        Me.txtLName.Name = "txtLName"
        Me.txtLName.Size = New System.Drawing.Size(206, 22)
        Me.txtLName.TabIndex = 17
        '
        'txtYearPublic
        '
        Me.txtYearPublic.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(48, Byte), Integer))
        Me.txtYearPublic.Cursor = System.Windows.Forms.Cursors.Hand
        Me.txtYearPublic.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.txtYearPublic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.txtYearPublic.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.txtYearPublic.ForeColor = System.Drawing.Color.White
        Me.txtYearPublic.FormattingEnabled = True
        Me.txtYearPublic.HoverColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.txtYearPublic.ItemHeight = 18
        Me.txtYearPublic.Location = New System.Drawing.Point(137, 148)
        Me.txtYearPublic.Name = "txtYearPublic"
        Me.txtYearPublic.Size = New System.Drawing.Size(476, 24)
        Me.txtYearPublic.TabIndex = 13
        '
        'FlatLabel7
        '
        Me.FlatLabel7.AutoSize = True
        Me.FlatLabel7.BackColor = System.Drawing.Color.Transparent
        Me.FlatLabel7.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlatLabel7.ForeColor = System.Drawing.Color.White
        Me.FlatLabel7.Location = New System.Drawing.Point(14, 223)
        Me.FlatLabel7.Name = "FlatLabel7"
        Me.FlatLabel7.Size = New System.Drawing.Size(80, 17)
        Me.FlatLabel7.TabIndex = 11
        Me.FlatLabel7.Text = "Access date:"
        '
        'FlatLabel8
        '
        Me.FlatLabel8.AutoSize = True
        Me.FlatLabel8.BackColor = System.Drawing.Color.Transparent
        Me.FlatLabel8.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlatLabel8.ForeColor = System.Drawing.Color.White
        Me.FlatLabel8.Location = New System.Drawing.Point(14, 188)
        Me.FlatLabel8.Name = "FlatLabel8"
        Me.FlatLabel8.Size = New System.Drawing.Size(34, 17)
        Me.FlatLabel8.TabIndex = 9
        Me.FlatLabel8.Text = "URL:"
        '
        'FlatLabel5
        '
        Me.FlatLabel5.AutoSize = True
        Me.FlatLabel5.BackColor = System.Drawing.Color.Transparent
        Me.FlatLabel5.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlatLabel5.ForeColor = System.Drawing.Color.White
        Me.FlatLabel5.Location = New System.Drawing.Point(14, 153)
        Me.FlatLabel5.Name = "FlatLabel5"
        Me.FlatLabel5.Size = New System.Drawing.Size(97, 17)
        Me.FlatLabel5.TabIndex = 7
        Me.FlatLabel5.Text = "Year published:"
        '
        'FlatLabel6
        '
        Me.FlatLabel6.AutoSize = True
        Me.FlatLabel6.BackColor = System.Drawing.Color.Transparent
        Me.FlatLabel6.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlatLabel6.ForeColor = System.Drawing.Color.White
        Me.FlatLabel6.Location = New System.Drawing.Point(14, 118)
        Me.FlatLabel6.Name = "FlatLabel6"
        Me.FlatLabel6.Size = New System.Drawing.Size(93, 17)
        Me.FlatLabel6.TabIndex = 5
        Me.FlatLabel6.Text = "Website name:"
        '
        'FlatLabel3
        '
        Me.FlatLabel3.AutoSize = True
        Me.FlatLabel3.BackColor = System.Drawing.Color.Transparent
        Me.FlatLabel3.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlatLabel3.ForeColor = System.Drawing.Color.White
        Me.FlatLabel3.Location = New System.Drawing.Point(14, 45)
        Me.FlatLabel3.Name = "FlatLabel3"
        Me.FlatLabel3.Size = New System.Drawing.Size(50, 17)
        Me.FlatLabel3.TabIndex = 3
        Me.FlatLabel3.Text = "Author:"
        '
        'FlatLabel4
        '
        Me.FlatLabel4.AutoSize = True
        Me.FlatLabel4.BackColor = System.Drawing.Color.Transparent
        Me.FlatLabel4.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlatLabel4.ForeColor = System.Drawing.Color.White
        Me.FlatLabel4.Location = New System.Drawing.Point(14, 82)
        Me.FlatLabel4.Name = "FlatLabel4"
        Me.FlatLabel4.Size = New System.Drawing.Size(65, 17)
        Me.FlatLabel4.TabIndex = 1
        Me.FlatLabel4.Text = "Page title:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.LightSkyBlue
        Me.Label1.Location = New System.Drawing.Point(11, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(157, 26)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Web Information"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.DimGray
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.txtInText)
        Me.Panel2.Controls.Add(Me.txtResult)
        Me.Panel2.Controls.Add(Me.FlatLabel2)
        Me.Panel2.Controls.Add(Me.FlatLabel1)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Location = New System.Drawing.Point(25, 210)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(641, 127)
        Me.Panel2.TabIndex = 25
        '
        'txtInText
        '
        Me.txtInText.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtInText.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtInText.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtInText.ForeColor = System.Drawing.Color.Silver
        Me.txtInText.Location = New System.Drawing.Point(137, 80)
        Me.txtInText.MaxLength = 5000
        Me.txtInText.Name = "txtInText"
        Me.txtInText.ReadOnly = True
        Me.txtInText.Size = New System.Drawing.Size(476, 22)
        Me.txtInText.TabIndex = 8
        '
        'txtResult
        '
        Me.txtResult.BackColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.txtResult.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txtResult.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.txtResult.ForeColor = System.Drawing.Color.Silver
        Me.txtResult.Location = New System.Drawing.Point(137, 45)
        Me.txtResult.MaxLength = 5000
        Me.txtResult.Name = "txtResult"
        Me.txtResult.ReadOnly = True
        Me.txtResult.Size = New System.Drawing.Size(476, 22)
        Me.txtResult.TabIndex = 7
        '
        'FlatLabel2
        '
        Me.FlatLabel2.AutoSize = True
        Me.FlatLabel2.BackColor = System.Drawing.Color.Transparent
        Me.FlatLabel2.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlatLabel2.ForeColor = System.Drawing.Color.White
        Me.FlatLabel2.Location = New System.Drawing.Point(14, 83)
        Me.FlatLabel2.Name = "FlatLabel2"
        Me.FlatLabel2.Size = New System.Drawing.Size(46, 17)
        Me.FlatLabel2.TabIndex = 3
        Me.FlatLabel2.Text = "In-Text"
        '
        'FlatLabel1
        '
        Me.FlatLabel1.AutoSize = True
        Me.FlatLabel1.BackColor = System.Drawing.Color.Transparent
        Me.FlatLabel1.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FlatLabel1.ForeColor = System.Drawing.Color.White
        Me.FlatLabel1.Location = New System.Drawing.Point(14, 48)
        Me.FlatLabel1.Name = "FlatLabel1"
        Me.FlatLabel1.Size = New System.Drawing.Size(66, 17)
        Me.FlatLabel1.TabIndex = 1
        Me.FlatLabel1.Text = "Reference"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Calibri", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.LightSkyBlue
        Me.Label2.Location = New System.Drawing.Point(11, 10)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 26)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Cite Source"
        '
        'btnCreate
        '
        Me.btnCreate.BackColor = System.Drawing.Color.Transparent
        Me.btnCreate.BaseColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(168, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.btnCreate.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCreate.Enabled = False
        Me.btnCreate.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnCreate.Location = New System.Drawing.Point(598, 141)
        Me.btnCreate.Name = "btnCreate"
        Me.btnCreate.Rounded = False
        Me.btnCreate.Size = New System.Drawing.Size(68, 35)
        Me.btnCreate.TabIndex = 24
        Me.btnCreate.Text = "Edit Cite"
        Me.btnCreate.TextColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer), CType(CType(243, Byte), Integer))
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.DimGray
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.txtStatus)
        Me.Panel1.Location = New System.Drawing.Point(25, 141)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(567, 35)
        Me.Panel1.TabIndex = 24
        '
        'txtStatus
        '
        Me.txtStatus.AutoSize = True
        Me.txtStatus.BackColor = System.Drawing.Color.Transparent
        Me.txtStatus.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtStatus.ForeColor = System.Drawing.Color.White
        Me.txtStatus.Location = New System.Drawing.Point(13, 5)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(287, 21)
        Me.txtStatus.TabIndex = 23
        Me.txtStatus.Text = "Status: Getting information...Please wait!"
        '
        'p1
        '
        Me.p1.BackColor = System.Drawing.Color.DimGray
        Me.p1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.p1.Controls.Add(Me.txtUrlInput)
        Me.p1.Controls.Add(Me.txtTitle)
        Me.p1.Location = New System.Drawing.Point(25, 64)
        Me.p1.Name = "p1"
        Me.p1.Size = New System.Drawing.Size(641, 71)
        Me.p1.TabIndex = 14
        '
        'txtUrlInput
        '
        Me.txtUrlInput.AutoSize = True
        Me.txtUrlInput.Font = New System.Drawing.Font("Calibri", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUrlInput.ForeColor = System.Drawing.Color.White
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
        Me.txtTitle.ForeColor = System.Drawing.Color.LightSkyBlue
        Me.txtTitle.Location = New System.Drawing.Point(12, 10)
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New System.Drawing.Size(145, 26)
        Me.txtTitle.TabIndex = 0
        Me.txtTitle.Text = "Title of Website"
        '
        'FlatMini1
        '
        Me.FlatMini1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FlatMini1.BackColor = System.Drawing.Color.White
        Me.FlatMini1.BaseColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(47, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.FlatMini1.Font = New System.Drawing.Font("Marlett", 12.0!)
        Me.FlatMini1.Location = New System.Drawing.Point(648, 0)
        Me.FlatMini1.Name = "FlatMini1"
        Me.FlatMini1.Size = New System.Drawing.Size(18, 18)
        Me.FlatMini1.TabIndex = 13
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
        Me.lbClose.Location = New System.Drawing.Point(673, -1)
        Me.lbClose.Name = "lbClose"
        Me.lbClose.Size = New System.Drawing.Size(19, 21)
        Me.lbClose.TabIndex = 12
        Me.lbClose.Text = "x"
        '
        'CreateRef
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(691, 201)
        Me.Controls.Add(Me.FormSkin1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "CreateRef"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Create Reference"
        Me.TopMost = True
        Me.TransparencyKey = System.Drawing.Color.Fuchsia
        Me.FormSkin1.ResumeLayout(False)
        Me.FormSkin1.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.p1.ResumeLayout(False)
        Me.p1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents FormSkin1 As FormSkin
    Friend WithEvents lbClose As Label
    Friend WithEvents FlatMini1 As FlatMini
    Friend WithEvents txtStatus As FlatLabel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnCreate As FlatButton
    Friend WithEvents Panel2 As Panel
    Friend WithEvents FlatLabel1 As FlatLabel
    Friend WithEvents Label2 As Label
    Friend WithEvents FlatLabel2 As FlatLabel
    Friend WithEvents p1 As Panel
    Friend WithEvents txtUrlInput As Label
    Friend WithEvents txtTitle As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents FlatLabel3 As FlatLabel
    Friend WithEvents FlatLabel4 As FlatLabel
    Friend WithEvents Label1 As Label
    Friend WithEvents FlatLabel7 As FlatLabel
    Friend WithEvents FlatLabel8 As FlatLabel
    Friend WithEvents FlatLabel5 As FlatLabel
    Friend WithEvents FlatLabel6 As FlatLabel
    Friend WithEvents txtYearPublic As FlatComboBox
    Friend WithEvents btnUpdate As FlatButton
    Friend WithEvents tmW As Timer
    Friend WithEvents txtFName As TextBox
    Friend WithEvents txtLName As TextBox
    Friend WithEvents txtYear As TextBox
    Friend WithEvents txtMonth As TextBox
    Friend WithEvents txtDay As TextBox
    Friend WithEvents txtUrl As TextBox
    Friend WithEvents txtSiteName As TextBox
    Friend WithEvents txtPageName As TextBox
    Friend WithEvents txtInText As TextBox
    Friend WithEvents txtResult As TextBox
End Class
