Imports System.Data.SqlClient

Public Class tprofile
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        teacher.Show()
    End Sub
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"

    Private Sub displayProfileDetails(loggedInUsername As String)
        Dim query As String = "SELECT * FROM faculty WHERE username = @username "

        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@username", loggedInUsername)
                connection.Open()
                Dim reader As SqlDataReader = command.ExecuteReader()

                If reader.HasRows Then
                    reader.Read()

                    Dim teacherid As String = reader("facultyid").ToString()
                    Dim username As String = reader("username").ToString()
                    Dim teachername As String = reader("facultyname").ToString()
                    Dim email As String = reader("email").ToString()
                    Dim gender As String = reader("gender").ToString()
                    Dim departmentid As String = reader("departmentid").ToString()
                    Dim maritalstatus As String = reader("maritalstatus").ToString()
                    Dim dateofbirth As String = reader("dob").ToShortDateString()
                    Dim bloodgroup As String = reader("bloodgroup").ToString()


                    teacherid_txt.Text = teacherid
                    username_txt.Text = username
                    teachername_txt.Text = teachername
                    email_txt.Text = email
                    gender_txt.Text = gender
                    department_txt.Text = departmentid
                    maritalstatus_txt.Text = maritalstatus
                    dob_txt.Text = dateofbirth
                    bloodgroup_txt.Text = bloodgroup
                End If
            End Using
        End Using
    End Sub
    Private Sub tprofile_load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim loggedInUsername As String = getLoggedInUsername()
        displayProfileDetails(loggedInUsername)
    End Sub

    Private Function getLoggedInUsername() As String
        Dim loggedInUsername As String = LOGIN.TextBox1.Text
        Return loggedInUsername
    End Function
End Class