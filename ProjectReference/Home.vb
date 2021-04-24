Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Text.RegularExpressions
Imports Google.Apis.Services
Imports Newtonsoft.Json.Linq
Public Class Home
    Dim apiKey As String = "AIzaSyCZ69HXeI7E0Z8qHXjfrJBa8S9n8rBHKO4"
    Dim cx As String = "017610933484579579254:liq4dnkwjow" 'search google
    Public resGlobal
    Dim count_q As Integer = 0
    Dim i As Integer = 0
    Dim txtInputVR As New TextBox


    Private Sub txtInput_Click(sender As Object, e As EventArgs) Handles txtInput.Click
        ' MsgBox(sender.name)
        txtInput.Text = ""
    End Sub


    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        If My.Computer.Network.IsAvailable Then
            ResultSearch.Close()
            btnResult.Visible = False
            txtInput.Text.Trim()
            i = 0
            count_q = 0
            txtStatus.Text = "Status: Scanning... Please wait."
            If txtInput.Text.Length < 2048 Then
                If txtInput.Text.Length > 0 Then
                    ScanGoogle(txtInput.Text)
                Else
                    MsgBox("Please search for more than 0 characters!")
                    txtStatus.Text = "Status: ..."
                End If

            Else
                MsgBox("Please search for less than 2048 characters!")
                txtStatus.Text = "Status: ..."
                'Dim sInput As String() = txtInput.Text.Split(".")
                'For Each sSInput As String In sInput
                '    'q_word.Enqueue(sSInput)
                '    If sSInput.ToString.Length < 2048 Then
                '        ScanGoogle(sSInput)
                '    End If
                'Next
            End If


        Else
            MsgBox("Computer is not connected.")
        End If
    End Sub

    Private Sub ScanGoogle(input As String)
        Try
            Dim svc = New Google.Apis.Customsearch.v1.CustomsearchService(New BaseClientService.Initializer With {
        .ApiKey = apiKey
    })

            Dim listRequest = svc.Cse.List(input) 'mãx quêry 2048
            listRequest.Cx = cx
            Dim search = listRequest.Execute()
            'Dim num As Integer = 0
            Console.WriteLine(search.GetType().ToString)
            If search.Items IsNot Nothing Then
                resGlobal = search
                'For Each result In search.Items
                'count_q += 1
                'Next
                For Each result In search.Items
                    count_q += 1
                    i += 1
                    If i = 1 Then
                        ResultSearch.txtTitle1.Text = result.Title
                        ResultSearch.txtUrl1.Text = result.Link
                        ResultSearch.Height = 152
                    ElseIf i = 2 Then
                        ResultSearch.txtTitle2.Text = result.Title
                        ResultSearch.txtUrl2.Text = result.Link
                        ResultSearch.Height = 238
                    ElseIf i = 3 Then
                        ResultSearch.txtTitle3.Text = result.Title
                        ResultSearch.txtUrl3.Text = result.Link
                        ResultSearch.Height = 325
                    ElseIf i = 4 Then
                        ResultSearch.txtTitle4.Text = result.Title
                        ResultSearch.txtUrl4.Text = result.Link
                        ResultSearch.Height = 410
                    ElseIf i = 5 Then
                        ResultSearch.txtTitle5.Text = result.Title
                        ResultSearch.txtUrl5.Text = result.Link
                        ResultSearch.Height = 500
                    End If
                    '  Console.WriteLine("Title: {0}", result.Title)
                    ' num += 1
                    ' q_link.Enqueue(result.Title + "|" + result.Link)
                    'array_q(count) += result.Title + "|" + result.Link
                    ' count += 1
                    ' TextBox1.Text += result.HtmlSnippet + vbNewLine
                    ' Console.WriteLine("Link: {0}", result.Link)
                    ' If num >= 2 Then
                    '  Exit For
                    '  End If
                Next
                'Reference xong!
                txtStatus.Text = "Status: Scanning Completed!"
                ResultSearch.Show()
                btnResult.Visible = True
            Else
                MsgBox("No results!")
                txtStatus.Text = "Status: Scanning Completed!"
                'btnResult.Visible = False
            End If


        Catch

        End Try
    End Sub

    Private Sub btnResult_Click(sender As Object, e As EventArgs) Handles btnResult.Click
        If count_q > 0 Then
            ResultSearch.Close()
            count_q = 0
            i = 0
            For Each result In resGlobal.Items
                count_q += 1
                i += 1
                If i = 1 Then
                    ResultSearch.txtTitle1.Text = result.Title
                    ResultSearch.txtUrl1.Text = result.Link
                    ResultSearch.Height = 148
                ElseIf i = 2 Then
                    ResultSearch.txtTitle2.Text = result.Title
                    ResultSearch.txtUrl2.Text = result.Link
                    ResultSearch.Height = 239
                ElseIf i = 3 Then
                    ResultSearch.txtTitle3.Text = result.Title
                    ResultSearch.txtUrl3.Text = result.Link
                    ResultSearch.Height = 325
                ElseIf i = 4 Then
                    ResultSearch.txtTitle4.Text = result.Title
                    ResultSearch.txtUrl4.Text = result.Link
                    ResultSearch.Height = 407
                ElseIf i = 5 Then
                    ResultSearch.txtTitle5.Text = result.Title
                    ResultSearch.txtUrl5.Text = result.Link
                    ResultSearch.Height = 500
                End If
            Next
            ResultSearch.Show()
        Else
            MsgBox("No results!")
        End If
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        If UrlIsValid(txtInput2.Text.Trim) Then
            If (txtInput2.Lines.Length) > 1 Then
                'reference nhieu link
                'bo dong trang
                txtInput2.Lines = txtInput2.Lines.Where(Function(line) line.Trim() <> String.Empty).ToArray()
                CreateRefLists.Close()
                CreateRefLists.txtInfo.Text = "Information: " + txtInput2.Lines.Length.ToString + " URL need references"
                CreateRefLists.lstURL.Multiline = True
                CreateRefLists.lstURL.Text = Me.txtInput2.Text
                CreateRefLists.Show()
                'Me.Enabled = False
            Else
                'mot link
                CreateRef.Close()
                CreateRef.txtUrlInput.Text = txtInput2.Text.Trim
                If txtInput2.Text.Trim.StartsWith("http://") Or txtInput2.Text.Trim.StartsWith("https://") Then
                    Try
                        Dim address As Uri = New Uri(txtInput2.Text.Trim)
                        CreateRef.txtTitle.Text = address.Host
                    Catch
                        MsgBox("Invalid URL. Please enter another URL!")
                    End Try
                    CreateRef.Show()
                Else
                    MsgBox("Invalid URL. Please enter another URL!")
                End If

            End If

        Else
            MsgBox("Invalid URL!!", vbInformation, "Warning!")
        End If
    End Sub

    Private Sub Home_Load(sender As Object, e As EventArgs) Handles Me.Load
        txtInputVR.Multiline = True
        lbNameVer.Text = My.Application.Info.ProductName + " " + My.Application.Info.Version.ToString
        txtIntro.Text = My.Application.Info.Description + vbNewLine + "---------------" + vbNewLine + "Quick Reference" + vbNewLine + "Version: " + My.Application.Info.Version.ToString + vbNewLine + "Developed by SUN Studio" + vbNewLine + "Author & Programmer: Nguyễn Trung Nhẫn" + vbNewLine + "Tester: Phạm Thành Hây" + vbNewLine + "Email contact: sunstudio.dev@gmail.com"
        txtIntro.Text += vbNewLine + "---------------" + vbNewLine + "Flat UI Theme" + vbNewLine + "Creator: iSynthesis (HF)" + vbNewLine + "Version: 1.0.4"
    End Sub

    'Sub loadHistory()
    '    Dim path = Application.StartupPath & "\log.ref"
    '    txtHistory.Clear()
    '    If System.IO.File.Exists(path) Then
    '        Dim lines() As String = System.IO.File.ReadAllLines(path)
    '        'For i = 0 To lines.Length - 1
    '        For Each line As String In lines
    '            txtHistory.Text += line
    '        Next
    '    Else
    '        ' txtHistory.Text = "Empty history!"
    '    End If
    'End Sub
    Private Sub txtInput_MouseClick(sender As Object, e As MouseEventArgs)
        txtInput.Text = ""
    End Sub


    Private Function UrlIsValid(ByVal url As String) As Boolean
        Dim is_valid As Boolean = False
        Dim pattern As String
        pattern = "http(s)?://([\w+?\.\w+])+([a-zA-Z0-9\~\!\@\#\$\%\^\&\*\(\)_\-\=\+\\\/\?\.\:\;\'\,]*)?"
        If Regex.IsMatch(url, pattern) Then
            Return True
        Else
            Return False
        End If
    End Function


    Private Sub txtInput_TextChanged(sender As Object, e As EventArgs) Handles txtInput.TextChanged
        '  Dim MaxChars As Integer = (Math.Floor(param1 * textBox1.Width - param2));
        If txtInput.Lines.Length > 5 Then
            txtInput.ScrollBars = ScrollBars.Vertical
        Else
            txtInput.ScrollBars = ScrollBars.None
        End If
    End Sub

    Private Sub txtInput2_TextChanged(sender As Object, e As EventArgs) Handles txtInput2.TextChanged
        If txtInput2.Lines.Length > 5 Then
            txtInput2.ScrollBars = ScrollBars.Vertical
        Else
            txtInput2.ScrollBars = ScrollBars.None
        End If
    End Sub

    Private Sub txtInput2_Click(sender As Object, e As EventArgs) Handles txtInput2.Click
        txtInput2.Clear()
    End Sub

    'Private Sub btnDelete_Click(sender As Object, e As EventArgs)
    '    If System.IO.File.Exists(Application.StartupPath & "\log.ref") Then
    '        Try
    '            Kill(Application.StartupPath & "\log.ref")
    '            txtHistory.Text = "Empty history!"
    '        Catch

    '        End Try
    '    End If
    'End Sub

    'Private Sub btnReload_Click(sender As Object, e As EventArgs)
    '    btnReload.Enabled = False
    '    txtStatus.Text = "Status: Reloading..."
    '    loadHistory()
    '    txtStatus.Text = "Status: Reloaded!"
    '    btnReload.Enabled = True
    'End Sub

    ' Three things to note about writing an Async Function:
    '  - The function has an Async modifier.
    '  - Its return type is Task or Task(Of T). (See "Return Types" section.)
    '  - As a matter of convention, its name ends in "Async".
    Async Function CheckUpdateAsync() As Task
        tmCK.Stop()
        If My.Computer.Network.IsAvailable Then

            Using client As New HttpClient()
                Try
                    Dim getStringTask As Task(Of String) = client.GetStringAsync("https://btecreferences.herokuapp.com/version.txt")

                    Dim update() As String = (Await getStringTask).Split("|")
                    If (My.Application.Info.Version.ToString.Equals(update(0))) Then

                    Else
                        Dim result As DialogResult = MessageBox.Show("Quick Reference has a new version, do you want to update?",
                          "Confirm update",
                          MessageBoxButtons.YesNo)

                        If (result = DialogResult.Yes) Then
                            Process.Start(update(1))
                        End If
                    End If
                Catch

                End Try
            End Using
        End If
    End Function

    Private Sub tmCK_Tick(sender As Object, e As EventArgs) Handles tmCK.Tick
        CheckUpdateAsync()
    End Sub

    Private Sub FormSkin1_Click(sender As Object, e As EventArgs)

    End Sub
End Class