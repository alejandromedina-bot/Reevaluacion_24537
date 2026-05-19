Public Class Form1
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.Text = "Modo Aire Acondicionado" Then
            PictureBox1.Visible = False
            PictureBox1.Visible = True
        End If
        If ComboBox1.Text = "Modo Ventilacion" Then
            PictureBox1.Visible = False
            PictureBox1.Visible = True
        End If
        If ComboBox1.Text = "Modo Calefaccion" Then
            PictureBox2.Visible = False
            PictureBox2.Visible = True
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.Text = "Modo Aire Acondicionado" Then
            Label4.Text = 18
        ElseIf ComboBox1.Text = "Modo Ventilacion" Then
            Label4.Text = 24
        ElseIf ComboBox1.Text = "Modo Calefaccion" Then
            Label4.Text = 32
        End If

        If Label4.Visible = False Then
            Label4.Visible = True
        End If
    End Sub
End Class
