Public Class viewResult
    Private Sub btnR1_Click(sender As Object, e As EventArgs) Handles btnR1.Click
        Reference.Close()
        Reference.txtTitle.Text = txtTitle1.Text
        Reference.txtUrlInput.Text = txtUrl1.Text
        Reference.Show()
    End Sub

    Private Sub btnR2_Click(sender As Object, e As EventArgs) Handles btnR2.Click
        Reference.Close()
        Reference.txtTitle.Text = txtTitle2.Text
        Reference.txtUrlInput.Text = txtUrl2.Text
        Reference.Show()
    End Sub

    Private Sub btnR3_Click(sender As Object, e As EventArgs) Handles btnR3.Click
        Reference.Close()
        Reference.txtTitle.Text = txtTitle3.Text
        Reference.txtUrlInput.Text = txtUrl3.Text
        Reference.Show()
    End Sub

    Private Sub btnR4_Click(sender As Object, e As EventArgs) Handles btnR4.Click
        Reference.Close()
        Reference.txtTitle.Text = txtTitle4.Text
        Reference.txtUrlInput.Text = txtUrl4.Text
        Reference.Show()
    End Sub

    Private Sub btnR5_Click(sender As Object, e As EventArgs) Handles btnR5.Click
        Reference.Close()
        Reference.txtTitle.Text = txtTitle5.Text
        Reference.txtUrlInput.Text = txtUrl5.Text
        Reference.Show()
    End Sub

    Private Sub txtUrl1_Click(sender As Object, e As EventArgs) Handles txtUrl1.Click
        Process.Start(txtUrl1.Text.Trim)
    End Sub

    Private Sub txtUrl2_Click(sender As Object, e As EventArgs) Handles txtUrl2.Click
        Process.Start(txtUrl2.Text.Trim)
    End Sub

    Private Sub txtUrl3_Click(sender As Object, e As EventArgs) Handles txtUrl3.Click
        Process.Start(txtUrl3.Text.Trim)
    End Sub

    Private Sub txtUrl4_Click(sender As Object, e As EventArgs) Handles txtUrl4.Click
        Process.Start(txtUrl4.Text.Trim)
    End Sub

    Private Sub txtUrl5_Click(sender As Object, e As EventArgs) Handles txtUrl5.Click
        Process.Start(txtUrl5.Text.Trim)
    End Sub
End Class