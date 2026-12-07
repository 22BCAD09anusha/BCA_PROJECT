Imports System.Data.SqlClient

Public Class login
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True;Connection Timeout=60"

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Dim username As String = TextBox1.Text
        Dim password As String = TextBox2.Text
        Dim userType As String = ComboBox1.SelectedItem.ToString()

        If Authenticate(username, password, userType) Then
            MessageBox.Show("Login successful!")
            If userType = "@student" Then
                Dim student As New student()
                student.Show()
            ElseIf userType = "@teacher" Then
                Dim teacher As New teacher()
                teacher.Show()
            ElseIf userType = "@admin" Then
                Dim admin As New admin()
                admin.Show()
            End If
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password. Please try again.")
        End If
    End Sub

    Private Function Authenticate(username As String, password As String, userType As String) As Boolean
        ' Authenticate against the appropriate table based on user type
        Dim query As String = ""
        If userType = "@student" OrElse userType = "@teacher" Then
            query = "SELECT COUNT(*) FROM login WHERE username=@username AND password=@password AND usertype=@usertype"
        ElseIf userType = "@admin" Then
            query = "SELECT COUNT(*) FROM admin WHERE adminname=@username AND password=@password"
        Else
            Return False
        End If

        Using connection As New SqlConnection(connectionString)
            connection.Open()
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@username", username)
                command.Parameters.AddWithValue("@password", password)
                command.Parameters.AddWithValue("@usertype", userType)
                Dim count As Integer = Convert.ToInt32(command.ExecuteScalar())
                Return count > 0
            End Using
            connection.Close()
        End Using
    End Function

    Private Sub LinkLabel1_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim inputUsername As String = InputBox("Enter Admin Username:")
        Dim inputPassword As String = InputBox("Enter Admin Password:")

        If Authenticate(inputUsername, inputPassword) Then
            MessageBox.Show("Authentication successful!")
            Me.Hide()
            adminregistration.Show()
        Else
            MessageBox.Show("Authentication failed. Please try again.")
        End If
    End Sub
    Private Function Authenticate(username As String, password As String) As Boolean
        Dim adminUsername As String = "admin"
        Dim adminPassword As String = "admin123"

        Return username = adminUsername AndAlso password = adminPassword
    End Function

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click
        TextBox1.Text = ""
        TextBox2.Text = ""
        ComboBox1.Text = ""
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