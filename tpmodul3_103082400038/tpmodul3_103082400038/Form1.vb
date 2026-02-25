Public Class Form1
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub tbnama_TextChanged(sender As Object, e As EventArgs) Handles tbnama.TextChanged

    End Sub

    Private Sub tboutput_TextChanged(sender As Object, e As EventArgs) Handles tboutput.TextChanged

    End Sub

    Private Sub btnnama_Click(sender As Object, e As EventArgs) Handles btnnama.Click
        Dim nama As String = tbnama.Text

        If nama = "" Then
            MessageBox.Show("Nama tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            tboutput.Text = "Halo " & nama
        End If

    End Sub
End Class
