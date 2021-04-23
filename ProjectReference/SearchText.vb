Imports System.Net
Imports System.Text.RegularExpressions
Imports Google.Apis.Services
Imports Newtonsoft.Json.Linq
Public Class SearchText
    ' Dim q_word As Queue(Of Integer) = New Queue(Of Integer)
    'Dim q_link As Queue(Of String) = New Queue(Of String)
    Dim apiKey As String = "AIzaSyCZ69HXeI7E0Z8qHXjfrJBa8S9n8rBHKO4"
    Dim cx As String = "017610933484579579254:liq4dnkwjow" 'search google
    Dim resGlobal
    Dim count_q As Integer = 0
    Dim i As Integer = 0

    Private Sub SearchText_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnScan_Click(sender As Object, e As EventArgs) Handles btnScan.Click
        If My.Computer.Network.IsAvailable Then
            viewResult.Close()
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
                        viewResult.txtTitle1.Text = result.Title
                        viewResult.txtUrl1.Text = result.Link
                        viewResult.Height = 121
                    ElseIf i = 2 Then
                        viewResult.txtTitle2.Text = result.Title
                        viewResult.txtUrl2.Text = result.Link
                        viewResult.Height = 192
                    ElseIf i = 3 Then
                        viewResult.txtTitle3.Text = result.Title
                        viewResult.txtUrl3.Text = result.Link
                        viewResult.Height = 266
                    ElseIf i = 4 Then
                        viewResult.txtTitle4.Text = result.Title
                        viewResult.txtUrl4.Text = result.Link
                        viewResult.Height = 338
                    ElseIf i = 5 Then
                        viewResult.txtTitle5.Text = result.Title
                        viewResult.txtUrl5.Text = result.Link
                        viewResult.Height = 417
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
                viewResult.Show()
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
            viewResult.Close()
            count_q = 0
            i = 0
            For Each result In resGlobal.Items
                count_q += 1
                i += 1
                If i = 1 Then
                    viewResult.txtTitle1.Text = result.Title
                    viewResult.txtUrl1.Text = result.Link
                    viewResult.Height = 121
                ElseIf i = 2 Then
                    viewResult.txtTitle2.Text = result.Title
                    viewResult.txtUrl2.Text = result.Link
                    viewResult.Height = 192
                ElseIf i = 3 Then
                    viewResult.txtTitle3.Text = result.Title
                    viewResult.txtUrl3.Text = result.Link
                    viewResult.Height = 266
                ElseIf i = 4 Then
                    viewResult.txtTitle4.Text = result.Title
                    viewResult.txtUrl4.Text = result.Link
                    viewResult.Height = 338
                ElseIf i = 5 Then
                    viewResult.txtTitle5.Text = result.Title
                    viewResult.txtUrl5.Text = result.Link
                    viewResult.Height = 417
                End If
            Next
            viewResult.Show()
        Else
            MsgBox("No results!")
        End If
        'MsgBox("Completed!")
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        If UrlIsValid(txtInput.Text.Trim) Then
            If (txtInput.Lines.Length) > 1 Then
                'reference nhieu link
                'bo dong trang
                txtInput.Lines = txtInput.Lines.Where(Function(line) line.Trim() <> String.Empty).ToArray()
                ReferenceLists.Close()
                ReferenceLists.txtInfo.Text = "Information: " + txtInput.Lines.Length.ToString + " URL need references"
                ReferenceLists.lstURL.Multiline = True
                ReferenceLists.lstURL.Text = Me.txtInput.Text
                ReferenceLists.Show()
                'Me.Enabled = False
            Else
                'mot link
                Reference.Close()
                Reference.txtUrlInput.Text = txtInput.Text.Trim
                Reference.Show()
            End If

        Else
            MsgBox("Invalid URL!!", vbInformation, "Warning!")
        End If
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
        If txtInput.Text.Contains("http://") Or txtInput.Text.Contains("https://") Or txtInput.Text.Contains("www") Then
            txtInput.Font = New Drawing.Font("Calibri", 14)
        Else
            txtInput.Font = New Drawing.Font("Calibri", 20)
        End If
    End Sub

    Private Sub btnAbout_Click(sender As Object, e As EventArgs) Handles btnAbout.Click
        AboutBox.Show()

    End Sub

    Private Sub txtInput_Click(sender As Object, e As EventArgs) Handles txtInput.Click
        txtInput.Clear()
    End Sub
End Class