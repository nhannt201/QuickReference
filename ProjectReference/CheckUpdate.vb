Public Class CheckUpdate
    Private Sub CheckUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Hide()
        If My.Computer.Network.IsAvailable Then
            Try
                Dim update() As String = New System.Net.WebClient().DownloadString("https://btecreferences.herokuapp.com/version.txt").Split("|")
                If (My.Application.Info.Version.ToString.Equals(update(0))) Then
                    Home.Show()
                    Me.Close()
                Else
                    Dim result As DialogResult = MessageBox.Show("Quick Reference has a new version, do you want to update?",
                              "Confirm update",
                              MessageBoxButtons.YesNo)

                    If (result = DialogResult.Yes) Then
                        Process.Start(update(1))
                    Else
                        Home.Show()
                        Me.Close()
                    End If
                End If
            Catch

            End Try
        Else
            Home.Show()
            Me.Close()
        End If

    End Sub
End Class