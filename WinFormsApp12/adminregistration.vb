Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class adminregistration
    Public con As New SqlConnection("Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True")
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        PerformRegistration()
    End Sub
    Private Sub PerformRegistration()

        Try
            ' Validate input: Check if both username and password are provided
            If String.IsNullOrWhiteSpace(TextBox1.Text) OrElse String.IsNullOrWhiteSpace(TextBox2.Text) Then
                MessageBox.Show("Please enter username and password.")
                Return ' Exit the method without proceeding to database operations
            End If
            ' Open the database connection
            con.Open()

            ' Execute SQL command to insert new user registration
            Dim admin = "@admin"
            Dim sql As String = "INSERT INTO login (username, password, usertype) VALUES (@adminname, @password, @usertype) " &
                 " INSERT INTO admin (adminname, password) VALUES (@adminname, @password )"
            Using cmd As New SqlCommand(sql, con)
                ' Replace these parameters with actual values or retrieve them from controls
                cmd.Parameters.AddWithValue("@adminname", TextBox1.Text)
                cmd.Parameters.AddWithValue("@password", TextBox2.Text)
                cmd.Parameters.AddWithValue("@usertype", admin)
                ' Execute the command
                cmd.ExecuteNonQuery()

                ' Display registration success message
                MessageBox.Show("Registration successful")
                Me.Hide()
                LOGIN.Show()
            End Using
        Catch ex As Exception
            ' Handle any exceptions that may occur during database operations
            MessageBox.Show("Error: " & ex.Message)
        Finally
            ' Close the database connection in the finally block to ensure it's always closed
            con.Close()
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        LOGIN.Show()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            TextBox2.PasswordChar = ""
        Else
            TextBox2.PasswordChar = "*"
        End If
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged
        TextBox2.PasswordChar = "*"
    End Sub
End Class