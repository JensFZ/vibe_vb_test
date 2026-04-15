Public Class frmSeite1
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        MessageBox.Show("Label1: " & TextBox1.Text)
        MessageBox.Show("text2: " & TextBox2.Text & Environment.NewLine & "text3: " & TextBox3.Text)
    End Sub
End Class