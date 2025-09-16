Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form1

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim age As Integer = CInt(TextBox1.Text)
            If age < 0 Then
                Label1.Text = "Age cannot be negative."
            Else
                Label1.Text = "Your age is: " & age
            End If

        Catch ex As Exception
            Label1.Text = "Invalid input! Enter a number."
        End Try
    End Sub
End Class
