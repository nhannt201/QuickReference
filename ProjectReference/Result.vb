Public Class ResultSearch
    Private Sub btnR1_Click(sender As Object, e As EventArgs) Handles btnR1.Click
        CreateRef.Close()
        CreateRef.txtTitle.Text = txtTitle1.Text
        CreateRef.txtUrlInput.Text = txtUrl1.Text
        CreateRef.Show()
    End Sub

    Private Sub btnR2_Click(sender As Object, e As EventArgs) Handles btnR2.Click
        CreateRef.Close()
        CreateRef.txtTitle.Text = txtTitle2.Text
        CreateRef.txtUrlInput.Text = txtUrl2.Text
        CreateRef.Show()
    End Sub

    Private Sub btnR3_Click(sender As Object, e As EventArgs) Handles btnR3.Click
        CreateRef.Close()
        CreateRef.txtTitle.Text = txtTitle3.Text
        CreateRef.txtUrlInput.Text = txtUrl3.Text
        CreateRef.Show()
    End Sub

    Private Sub btnR4_Click(sender As Object, e As EventArgs) Handles btnR4.Click
        CreateRef.Close()
        CreateRef.txtTitle.Text = txtTitle4.Text
        CreateRef.txtUrlInput.Text = txtUrl4.Text
        CreateRef.Show()
    End Sub

    Private Sub btnR5_Click(sender As Object, e As EventArgs) Handles btnR5.Click
        CreateRef.Close()
        CreateRef.txtTitle.Text = txtTitle5.Text
        CreateRef.txtUrlInput.Text = txtUrl5.Text
        CreateRef.Show()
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

    Private Sub lbClose_Click(sender As Object, e As EventArgs) Handles lbClose.Click
        Me.Close()
    End Sub
End Class