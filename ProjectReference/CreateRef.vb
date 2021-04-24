Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports System.Text.RegularExpressions
Imports Newtonsoft.Json.Linq

Public Class CreateRef
    '' Dim query As String = "Một  vấn đề đáng lo ngại của đồng PI là dù đã hơn 1 năm từ khi ra mắt đến nay nó vẫn chưa công khai mã nguồn mở và vẫn chưa ai chứng minh được là nó có đào ra được PI hay không hay chỉ là các con số ảo khi mà khai thác PI chỉ cần click mà không tốn PIN hay dùng nhiều phần cứng để chạy. Ngoài ra, nó còn có nhiều rủi ro khác như chưa xuất hiện trên sàn giao dịch, v,v. Hơn nữa chúng còn khai thác rất nhiều thông tin người dùng mà người dùng thì thời ơ, cậy tin nên cung cấp hết cho PI Network mà không do dự."
    Dim domain As String = ""
    Dim currentTime As System.DateTime = System.DateTime.Now
    Dim currentYear As Integer = currentTime.Year
    Dim Path As String = Application.StartupPath & "\log.ref"
    Private Sub lbClose_Click(sender As Object, e As EventArgs) Handles lbClose.Click
        Me.Close()
    End Sub

    Private Sub getContent(path As String)
        Try
            If My.Computer.Network.IsAvailable Then
                tmW.Stop()
                getContentAsync(path)

                'Dim address As Uri = New Uri(path)
                'domain = address.Host

                'Dim request As HttpWebRequest
                'Dim response As HttpWebResponse = Nothing
                'Dim reader As StreamReader

                'request = DirectCast(WebRequest.Create("https://btecreferences.herokuapp.com/index.php?url=" + System.Net.WebUtility.UrlEncode(path)), HttpWebRequest)

                'response = DirectCast(request.GetResponse(), HttpWebResponse)
                'reader = New StreamReader(response.GetResponseStream(), Encoding.UTF8)

                'Dim rawresp As String
                'rawresp = reader.ReadToEnd()

                'Dim jResults As Object = JObject.Parse(rawresp)
                'txtPageName.Text = If(jResults("title") Is Nothing, "", jResults("title").ToString())
                'If txtPageName.Text.Trim.Equals("") Then
                '    txtTitle.Text = domain
                'End If

                'txtFName.Text = If(jResults("auhtor") Is Nothing, "", jResults("auhtor").ToString())
                ''Dim str As String
                'Dim strArr() As String = {}
                'Dim count As Integer
                'strArr = txtFName.Text.Split(" ")
                'txtLName.Clear()
                'If (strArr.Length > 1) Then
                '    txtFName.Text = strArr(0)
                '    For count = 1 To strArr.Length - 1
                '        txtLName.Text += " " + (strArr(count))
                '        txtLName.Text = txtLName.Text.Trim
                '    Next
                'Else
                '    txtFName.Text = strArr(0)
                'End If


                'txtYearPublic.Text = If(jResults("published_time") Is Nothing, currentYear.ToString, jResults("published_time").ToString())
                'If txtYearPublic.Text.Length = 0 Then
                '    txtYearPublic.SelectedIndex = txtYearPublic.FindStringExact(currentYear)
                'End If

                'txtUrl.Text = If(jResults("url") Is Nothing, "", jResults("url").ToString())
                ''ngay ket noi
                '' Dim currentTime As System.DateTime = System.DateTime.Now

                'txtYear.Text = currentTime.Year
                'txtMonth.Text = MonthName(currentTime.Month)
                'txtDay.Text = currentTime.Day

                '' MsgBox("http://" & address.Host)
                '' domain = If(jResults("domain") Is Nothing, address.Host, jResults("domain").Replace("www.", ""))
                'txtSiteName.Text = If(jResults("sitename") Is Nothing, domain, jResults("sitename").ToString())

                'If txtTitle.Text.Trim = "Title of Website" Or txtTitle.Text.Trim = domain Then
                '    If txtPageName.Text.Trim.Length > 0 Then
                '        txtTitle.Text = txtPageName.Text
                '    End If
                'End If
                'txtStatus.Text = "Status: Get the information!"
                'btnCreate.Visible = True
                ''Make reference
                'CreateReference()
                ''CreateReference()
            Else
                txtStatus.Text = ("Status: You DON'T HAVE internet connection...")
                Me.Close()
            End If
        Catch
            txtStatus.Text = ("Status: An error occurred, it seems that the URL you entered is not valid!")
        End Try
    End Sub

    Sub CreateReference()
        txtResult.Text = ""
        txtInText.Text = ""
        Dim pageName As String = ""
        Dim pageName_inText As String = ""
        If txtPageName.Text.Trim.Equals("") Then
            pageName = ""
        Else
            pageName = txtPageName.Text + ". "
        End If
        If txtPageName.Text.Trim.Equals("") Then
            pageName_inText = domain + ", "
        Else
            ' If txtSiteName.Text.Equals(domain) Then
            pageName_inText = txtPageName.Text + ", "
            '  Else
            ' pageName_inText = txtSiteName.Text + ", "
            'End If

        End If
        ' If txtYearPublic.Text.Trim.Equals("") Or txtYearPublic.Text.Trim.Equals("n.d") Then
        'YearPublic.Text = "n.d"
        ' End If
        'Phan xu ly
        If txtFName.Text.Trim.Equals("") And txtLName.Text.Trim.Equals("") Then
            Dim siteName As String = ""
            If txtSiteName.Text.Trim.Equals("") Then
                siteName = domain + ". "
                txtSiteName.Text = domain
            Else
                siteName = txtSiteName.Text + ". "
            End If
            txtResult.Text += siteName + txtYearPublic.Text + ". " + pageName + "[ONLINE] Available at: " + txtUrl.Text + ". [Accessed " + txtDay.Text + " " + txtMonth.Text + " " + txtYear.Text + "]."
            txtInText.Text += pageName_inText + txtYearPublic.Text
        ElseIf (txtFName.Text.Trim.Length > 0) And txtLName.Text.Trim.Equals("") And txtSiteName.Text.Trim.Equals("") Then
            Dim siteName As String = ""
            If txtSiteName.Text.Trim.Equals("") Then
                siteName = domain + ". "
                txtSiteName.Text = domain
            Else
                siteName = txtSiteName.Text + ". "
            End If
            txtResult.Text += siteName + txtYearPublic.Text + ". " + pageName + "[ONLINE] Available at: " + txtUrl.Text + " [Accessed " + txtDay.Text + " " + txtMonth.Text + " " + txtYear.Text + "]."
            txtInText.Text += pageName_inText + txtYearPublic.Text
        ElseIf txtFName.Text.Trim.Equals("") And (txtLName.Text.Trim.Length > 0) Then
            txtResult.Text += txtLName.Text + ", " + txtYearPublic.Text + ". " + pageName + "[ONLINE] Available at: " + txtUrl.Text + ". [Accessed " + txtDay.Text + " " + txtMonth.Text + " " + txtYear.Text + "]."
            txtInText.Text += txtLName.Text + ", " + txtYearPublic.Text
        ElseIf (txtFName.Text.Trim.Length > 0) And txtLName.Text.Trim.Equals("") Then
            Dim siteName As String = ""
            If txtSiteName.Text.Trim.Equals("") Then
                siteName = domain + ". "
                txtSiteName.Text = domain
            Else
                siteName = txtSiteName.Text + ". "
            End If
            txtResult.Text += siteName + txtYearPublic.Text + ". " + pageName + "[ONLINE] Available at: " + txtUrl.Text + ". [Accessed " + txtDay.Text + " " + txtMonth.Text + " " + txtYear.Text + "]."
            txtInText.Text += pageName_inText + txtYearPublic.Text
        Else
            Dim Fname As String = txtFName.Text.Substring(0, 1)
            Dim siteName As String = ""
            If txtSiteName.Text.Trim.Equals("") Then
                siteName = ""
                txtSiteName.Text = domain
            Else
                siteName = txtSiteName.Text + ". "
            End If
            txtResult.Text += txtLName.Text + ", " + Fname + "., " + txtYearPublic.Text + ". " + pageName + siteName + "[online] Available at: <" + txtUrl.Text + "> [Accessed " + txtDay.Text + " " + txtMonth.Text + " " + txtYear.Text + "]."
            txtInText.Text += txtLName.Text + ", " + txtYearPublic.Text
            'txtInText.Text += siteName.Replace(". ", ", ") + txtYearPublic.Text
        End If
        txtInText.Text = txtInText.Text.Replace(vbCr, "").Replace(vbLf, "").Trim
        txtResult.Text = txtResult.Text.Replace(vbCr, "").Replace(vbLf, "").Trim
        'save history
        ' saveRecent(txtResult.Text)
    End Sub
    'Sub saveRecent(ref As String)

    '    If System.IO.File.Exists(Path) Then
    '        Using writer As New StreamWriter(Path, True)
    '            writer.WriteLine(vbNewLine + "--------------" + vbNewLine + ref)
    '        End Using
    '    Else
    '        Dim fs As FileStream = File.Create(Path)
    '        fs.Close()
    '        Using writer As New StreamWriter(Path, True)
    '            writer.WriteLine(ref)
    '        End Using
    '    End If

    'End Sub

    Private Sub Reference_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'p2.Visible = False
        ' Panel1.Visible = True
        tmW.Start()


        For i As Integer = 1821 To currentYear
            txtYearPublic.Items.Add(i)
        Next
        txtYearPublic.Items.Add("n.d")
    End Sub

    Private Sub tmW_Tick(sender As Object, e As EventArgs) Handles tmW.Tick
        '356
        ' AccessTheWebAsync()
        getContent(txtUrlInput.Text)

    End Sub

    Public Shared Function encode(ByVal str As String) As String
        'supply True as the construction parameter to indicate
        'that you wanted the class to emit BOM (Byte Order Mark)
        'NOTE: this BOM value is the indicator of a UTF-8 string
        Dim utf8Encoding As New System.Text.UTF8Encoding(True)
        Dim encodedString() As Byte

        encodedString = utf8Encoding.GetBytes(str)

        Return utf8Encoding.GetString(encodedString)
    End Function
    Async Function getContentAsync(pathurl As String) As Task
        Using client As New HttpClient()
            Dim address As Uri = New Uri(pathurl)
            domain = address.Host
            Dim getStringTask As Task(Of String) =
            client.GetStringAsync("https://btecreferences.herokuapp.com/index.php?url=" + System.Net.WebUtility.UrlEncode(pathurl))
            Dim rawresp As String = (Await getStringTask)

            'MsgBox((urlContents))
            Dim jResults As Object = JObject.Parse(rawresp)
            txtPageName.Text = If(jResults("title") Is Nothing, "", jResults("title").ToString())
            txtPageName.Text = txtPageName.Text.Replace(vbCr, "").Replace(vbLf, "").Trim
            If txtPageName.Text.Trim.Equals("") Then
                txtTitle.Text = domain.Trim
            End If

            txtFName.Text = If(jResults("auhtor") Is Nothing, "", jResults("auhtor").ToString())
            'Dim str As String
            Dim strArr() As String = {}
            Dim count As Integer
            strArr = txtFName.Text.Split(" ")
            txtLName.Clear()
            If (strArr.Length > 1) Then
                txtFName.Text = strArr(0)
                For count = 1 To strArr.Length - 1
                    txtLName.Text += " " + (strArr(count))
                    txtLName.Text = txtLName.Text.Trim
                Next
            Else
                txtFName.Text = strArr(0)
            End If


            txtYearPublic.Text = If(jResults("published_time") Is Nothing, currentYear.ToString, jResults("published_time").ToString())
            If txtYearPublic.Text.Length = 0 Then
                txtYearPublic.SelectedIndex = txtYearPublic.FindStringExact(currentYear)
            End If

            txtUrl.Text = If(jResults("url") Is Nothing, "", jResults("url").ToString())
            'ngay ket noi
            ' Dim currentTime As System.DateTime = System.DateTime.Now

            txtYear.Text = currentTime.Year
            txtMonth.Text = MonthName(currentTime.Month)
            txtDay.Text = currentTime.Day

            ' MsgBox("http://" & address.Host)
            ' domain = If(jResults("domain") Is Nothing, address.Host, jResults("domain").Replace("www.", ""))
            txtSiteName.Text = If(jResults("sitename") Is Nothing, domain, jResults("sitename").ToString())
            txtSiteName.Text = txtSiteName.Text.Replace(vbCr, "").Replace(vbLf, "").Trim
            If txtTitle.Text.Trim = "Title of Website" Or txtTitle.Text.Trim = domain Then
                If txtPageName.Text.Trim.Length > 0 Then
                    txtTitle.Text = txtPageName.Text
                    txtTitle.Text = txtTitle.Text.Replace(vbCr, "").Replace(vbLf, "")
                End If
            End If
            txtStatus.Text = "Status: Get the information!"
            btnCreate.Visible = True
            'Make reference
            CreateReference()
            Me.Height = 356
            Me.CenterToScreen()
            btnCreate.Enabled = True
            'CreateReference()
            ' txtPageName.Text = encode(txtPageName.Text)
            ' txtSiteName.Text = encode(txtSiteName.Text)
        End Using

    End Function
    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        'p2.Visible = True
        'Me.StartPosition = FormStartPosition.CenterScreen
        'Me.Top += Me.Height - 597
        Me.Height = 691
        Me.CenterToScreen()
        ' panel1.Visible = False
        '   btnCreate.Visible = False
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        CreateReference()
        txtStatus.Text = "Status: Updated Reference!"
    End Sub

    Private Sub txtUrl_Click(sender As Object, e As EventArgs)
        Process.Start(txtUrl.Text.Trim)
    End Sub





    Private Sub txtInText_Click(sender As Object, e As EventArgs) Handles txtInText.Click
        Clipboard.Clear()
        Clipboard.SetText(txtInText.Text)
        txtInText.SelectAll()
        txtStatus.Text = "Status: Copied In-Text!"
    End Sub

    Private Sub txtUrlInput_Click(sender As Object, e As EventArgs) Handles txtUrlInput.Click
        Process.Start(txtUrlInput.Text.Trim)
    End Sub

    Private Sub txtResult_TextChanged(sender As Object, e As EventArgs) Handles txtResult.TextChanged

    End Sub

    Private Sub txtResult_Click(sender As Object, e As EventArgs) Handles txtResult.Click
        Clipboard.Clear()
        Clipboard.SetText(txtResult.Text)
        txtResult.SelectAll()
        txtStatus.Text = "Status: Copied Reference!"
    End Sub


End Class