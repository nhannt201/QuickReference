Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Text
Imports System.Web
Imports Google.Apis.Services
Imports Newtonsoft.Json.Linq
Public Class CreateRefLists
    Public lstURL As New TextBox
    Public resRef As New TextBox
    Public lstErrURL As New TextBox
    Dim num_now As Integer = 0
    Dim numline As Integer = 0
    Dim currentTime As System.DateTime = System.DateTime.Now
    Dim currentYear As Integer = currentTime.Year
    Private Sub lbClose_Click(sender As Object, e As EventArgs) Handles lbClose.Click
        Me.Close()
    End Sub

    Private Sub CreateRefLists_Load(sender As Object, e As EventArgs) Handles Me.Load
        numline = lstURL.Lines.Length
        lstErrURL.Multiline = True
        resRef.Multiline = True
    End Sub

    Dim domain As String = ""
    Dim PageName As String = ""
    Dim Title As String = ""
    Dim FName As String = ""
    Dim LName As String = ""
    Dim YearPublic As String = ""
    Dim URL As String = ""
    Dim Year As String = ""
    Dim Month As String = ""
    Dim Day As String = ""
    Dim SiteName As String = ""

    Dim count_cl As Integer = 0
    Sub processRef()
        If num_now >= lstURL.Lines.Length Then
            ' MsgBox("Completed!")
            txtStatus.Text = "Status: Finished referencing " + count_cl.ToString + "/" + numline.ToString + " URLs. Error URL: " + (numline - count_cl).ToString
            If (numline - count_cl) > 0 Then
                btnShow.Visible = True
            End If
            txtResult.Enabled = True
            tm1.Stop()
        Else
            getContent(lstURL.Lines(num_now).Trim)
            txtStatus.Text = "Referencing URL: " + lstURL.Lines(num_now).Trim
            txtInfo.Text = "Information: " + numline.ToString + " URL need references. Completed " + count_cl.ToString + "/" + numline.ToString + " URLs."
            Me.Text = "Create Reference Lists: " + count_cl.ToString + "/" + numline.ToString
            'frmSkin.Text = Me.Text
            num_now += 1
            'processRef()
        End If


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
    ' Three things to note about writing an Async Function:
    '  - The function has an Async modifier.
    '  - Its return type is Task or Task(Of T). (See "Return Types" section.)
    '  - As a matter of convention, its name ends in "Async".
    Async Function getContentAsync(pathurl As String) As Task
        Using client As New HttpClient()
            Dim address As Uri = New Uri(pathurl)
            domain = address.Host
            Dim getStringTask As Task(Of String) =
            client.GetStringAsync("https://btecreferences.herokuapp.com/index.php?url=" + System.Net.WebUtility.UrlEncode(pathurl.Trim))

            Dim rawresp As String = Await getStringTask

            Dim jResults As Object = JObject.Parse(rawresp)
            PageName = If(jResults("title") Is Nothing, "", jResults("title").ToString())
            ' If PageName.Trim.Equals("") Then
            'If Title.Length > 0 Then
            'PageName = Title
            'End If
            'End If

            FName = If(jResults("auhtor") Is Nothing, "", jResults("auhtor").ToString())
            'Dim str As String
            Dim strArr() As String = {}
            Dim count As Integer
            strArr = FName.Split(" ")
            LName = ""
            If (strArr.Length > 1) Then
                FName = strArr(0)
                For count = 1 To strArr.Length - 1
                    LName += " " + (strArr(count))
                    LName = LName.Trim
                Next
            Else
                FName = strArr(0)
            End If


            YearPublic = If(jResults("published_time") Is Nothing, currentYear, jResults("published_time").ToString())
            URL = If(jResults("url") Is Nothing, "", jResults("url").ToString())
            'ngay ket noi

            Year = currentTime.Year
            Month = MonthName(currentTime.Month)
            Day = currentTime.Day

            ' MsgBox("http://" & address.Host)
            ' domain = If(jResults("domain") Is Nothing, address.Host, jResults("domain").Replace("www.", ""))
            SiteName = If(jResults("sitename") Is Nothing, domain, jResults("sitename").ToString())


            txtStatus.Text = "Status: Get the information!"
            ' btnCreate.Visible = True
            'Make reference
            CreateReference()
            count_cl += 1
        End Using

    End Function
    Private Sub getContent(path As String)
        Try
            If My.Computer.Network.IsAvailable Then
                getContentAsync(path)
                'Dim address As Uri = New Uri(path)
                'domain = address.Host
                'Dim request As HttpWebRequest
                'Dim response As HttpWebResponse = Nothing
                'Dim reader As StreamReader

                'request = DirectCast(WebRequest.Create("https://btecreferences.herokuapp.com/index.php?url=" + System.Net.WebUtility.UrlEncode(path.Trim)), HttpWebRequest)

                'response = DirectCast(request.GetResponse(), HttpWebResponse)
                'reader = New StreamReader(response.GetResponseStream(), Encoding.UTF8)

                'Dim rawresp As String
                'rawresp = reader.ReadToEnd()

                'Dim jResults As Object = JObject.Parse(rawresp)
                'PageName = If(jResults("title") Is Nothing, "", jResults("title").ToString())
                '' If PageName.Trim.Equals("") Then
                ''If Title.Length > 0 Then
                ''PageName = Title
                ''End If
                ''End If

                'FName = If(jResults("auhtor") Is Nothing, "", jResults("auhtor").ToString())
                ''Dim str As String
                'Dim strArr() As String = {}
                'Dim count As Integer
                'strArr = FName.Split(" ")
                'LName = ""
                'If (strArr.Length > 1) Then
                '    FName = strArr(0)
                '    For count = 1 To strArr.Length - 1
                '        LName += " " + (strArr(count))
                '        LName = LName.Trim
                '    Next
                'Else
                '    FName = strArr(0)
                'End If


                'YearPublic = If(jResults("published_time") Is Nothing, currentYear, jResults("published_time").ToString())
                'URL = If(jResults("url") Is Nothing, "", jResults("url").ToString())
                ''ngay ket noi

                'Year = currentTime.Year
                'Month = MonthName(currentTime.Month)
                'Day = currentTime.Day

                '' MsgBox("http://" & address.Host)
                '' domain = If(jResults("domain") Is Nothing, address.Host, jResults("domain").Replace("www.", ""))
                'SiteName = If(jResults("sitename") Is Nothing, domain, jResults("sitename").ToString())


                'txtStatus.Text = "Status: Get the information!"
                '' btnCreate.Visible = True
                ''Make reference
                'CreateReference()
                'count_cl += 1
            Else
                tm1.Stop()
                txtStatus.Text = "Reference stopped!"
                txtStatus.Text = ("You DON'T HAVE internet connection...")
                Me.Close()
            End If
        Catch
            lstErrURL.Text += path + vbNewLine
            '  MsgBox("An error occurred, it seems that the URL you entered is not valid!")
        End Try
    End Sub

    Sub CreateReference()
        Dim siteName2 As String = ""
        Dim pageName2 As String = ""
        If PageName.Trim.Equals("") Then
            pageName2 = ""
        Else
            pageName2 = PageName + ". "
        End If
        If YearPublic.Trim.Length = 0 Then
            YearPublic = currentYear
        End If
        'Phan xu ly
        If FName.Trim.Equals("") And LName.Trim.Equals("") Then

            If SiteName.Trim.Equals("") Then
                siteName2 = domain + ". "
                SiteName = domain
            Else
                siteName2 = SiteName + ". "
            End If
            txtResult.Text += siteName2 + YearPublic + ". " + pageName2 + "[ONLINE] Available at: " + URL + ". [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine + "------------------------------" + vbNewLine
            resRef.Text += siteName2 + YearPublic + ". " + pageName2 + "[ONLINE] Available at: " + URL + ". [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine

            ' txtInText.Text += siteName.Replace(". ", ", ") + YearPublic
        ElseIf (FName.Trim.Length > 0) And LName.Trim.Equals("") And SiteName.Trim.Equals("") Then
            If SiteName.Trim.Equals("") Then
                siteName2 = domain + ". "
                SiteName = domain
            Else
                siteName2 = SiteName + ". "
            End If
            txtResult.Text += siteName2 + YearPublic + ". " + pageName2 + "[ONLINE] Available at: " + URL + " [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine + "------------------------------" + vbNewLine
            resRef.Text += siteName2 + YearPublic + ". " + pageName2 + "[ONLINE] Available at: " + URL + " [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine
            ' txtInText.Text += siteName.Replace(". ", ", ") + YearPublic
        ElseIf FName.Trim.Equals("") And (LName.Trim.Length > 0) Then
            txtResult.Text += +LName + ", " + YearPublic + ". " + pageName2 + "[ONLINE] Available at: " + URL + ". [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine + "------------------------------" + vbNewLine
            resRef.Text += LName + ", " + YearPublic + ". " + pageName2 + "[ONLINE] Available at: " + URL + ". [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine

            ' txtInText.Text += LName + ", " + YearPublic
        ElseIf (FName.Trim.Length > 0) And LName.Trim.Equals("") Then
            If SiteName.Trim.Equals("") Then
                siteName2 = domain + ". "
                SiteName = domain
            Else
                siteName2 = SiteName + ". "
            End If
            txtResult.Text += siteName2 + YearPublic + ". " + pageName2 + "[ONLINE] Available at: " + URL + ". [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine + "------------------------------" + vbNewLine
            resRef.Text += siteName2 + YearPublic + ". " + pageName2 + "[ONLINE] Available at: " + URL + ". [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine

            ' txtInText.Text += siteName.Replace(". ", ", ") + YearPublic
        Else
            Dim Fname As String = Fname.Substring(0, 1)
            If SiteName.Trim.Equals("") Then
                siteName2 = domain + ". "
                SiteName = domain
            Else
                siteName2 = SiteName + ". "
            End If
            txtResult.Text += LName + ", " + Fname + "., " + YearPublic + ". " + pageName2 + siteName2 + "[online] Available at: <" + URL + "> [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine + "------------------------------" + vbNewLine
            resRef.Text += LName + ", " + Fname + "., " + YearPublic + ". " + pageName2 + siteName2 + "[online] Available at: <" + URL + "> [Accessed " + Day + " " + Month + " " + Year + "]." + vbNewLine

            ' txtInText.Text += LName + ", " + YearPublic
            'txtInText.Text += siteName.Replace(". ", ", ") + YearPublic
        End If
        ' txtResult.Text = encode(txtResult.Text)
        '  resRef.Text = encode(resRef.Text)
        txtResult.Refresh()
        txtResult.SelectionStart = txtResult.Text.Length
        txtResult.ScrollToCaret()

    End Sub

    Private Sub tm1_Tick(sender As Object, e As EventArgs) Handles tm1.Tick
        processRef()
    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnShow.Click
        Dim formshow As New Form
        formshow.Height = 259
        formshow.Width = 540
        formshow.Text = "Show Error URLs"
        formshow.FormBorderStyle = FormBorderStyle.FixedSingle
        formshow.MaximizeBox = False
        formshow.MinimizeBox = False
        formshow.StartPosition = FormStartPosition.CenterScreen
        formshow.ShowIcon = False
        formshow.ShowInTaskbar = False

        Dim newTB As New TextBox
        newTB.Name = "txtErr"
        newTB.Multiline = True
        newTB.ScrollBars = ScrollBars.Vertical
        newTB.Width = formshow.Width
        newTB.Height = formshow.Height
        newTB.Text = lstErrURL.Text
        'Set location, size and so on if you like
        formshow.Controls.Add(newTB)
        formshow.Show()
    End Sub

    Private Sub txtResult_TextChanged(sender As Object, e As EventArgs) Handles txtResult.TextChanged

    End Sub

    Private Sub txtResult_Click(sender As Object, e As EventArgs) Handles txtResult.Click
        If txtResult.Text.Trim.Length > 0 Then
            Clipboard.SetText(resRef.Text)
            txtResult.SelectAll()
            txtStatus.Text = "Status: Reference list copied!"
        End If

    End Sub


End Class