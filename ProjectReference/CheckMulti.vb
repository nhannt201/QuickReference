Public Class CheckMulti
    Private Sub CheckMulti_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Hide()
        Dim processes() As Process
        Dim instance As Process
        Dim process As New Process()
        Dim numtam As Integer = 0
        processes = Process.GetProcesses
        For Each instance In processes
            If instance.ProcessName = "QuickReference" Then
                numtam += 1
            End If
        Next
        If numtam > 1 Then
            MsgBox("Quick Reference is currently running")
            Application.Exit()
        Else
            Home.Show()
            Me.Close()
        End If
    End Sub
End Class