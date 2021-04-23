Public Class ScreenIntro
    Private Sub ScreenIntro_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtIntro.Text = My.Application.Info.Description
        lbStatus.Visible = False
        'Dim path = Application.StartupPath & "\log.ref"
        'If System.IO.File.Exists(path) Then
        '    Dim lines() As String = System.IO.File.ReadAllLines(path)

        '    For Each line As String In lines
        '        Home.txtHistory.Text += line + vbNewLine
        '    Next

        'Else
        '    Home.txtHistory.Text = "Empty history!"
        'End If

    End Sub
    Dim int As Integer = 0
    Private Sub tm1_Tick(sender As Object, e As EventArgs) Handles tm1.Tick
        'If int = 0 Then
        '    lbStatus.Text = "Status: Loading data..."
        '    int = 1
        'ElseIf int = 1 Then
        '    lbStatus.Text = "Status: Almost there!"
        '    int = 2
        'ElseIf int = 2 Then
        '    SearchText.Show()
        '    Me.Close()
        'End If
        Home.Show()
        Me.Close()
    End Sub
End Class