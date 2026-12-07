Imports System.Data.SqlClient

Public Class profile
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"

    Private Sub displayProfileDetails(loggedInUsername As String)
        Dim query As String = "SELECT * FROM student WHERE username = @username"

        Using connection As New SqlConnection(connectionString)
            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@username", loggedInUsername)
                connection.Open()
                Dim reader As SqlDataReader = command.ExecuteReader()

                If reader.HasRows Then
                    reader.Read()

                    Dim username As String = reader("username").ToString()
                    Dim firstName As String = reader("firstname").ToString()
                    Dim lastName As String = reader("lastname").ToString()
                    Dim rollNo As String = reader("rollno").ToString()
                    Dim departmentid As String = reader("departmentid").ToString()
                    Dim programmeid As String = reader("programmeid").ToString()
                    Dim sem As String = reader("sem").ToString()
                    Dim fatherName As String = reader("fathername").ToString()
                    Dim motherName As String = reader("mothername").ToString()
                    Dim phoneNo As String = reader("phoneno").ToString()
                    Dim gender As String = reader("gender").ToString()
                    Dim maritalstatus As String = reader("maritalstatus").ToString()
                    Dim dateofbirth As String = reader("dob").ToShortDateString()
                    Dim bloodgroup As String = reader("bloodgroup").ToString()
                    Dim dateofjoining As String = reader("dateofjoining").ToShortDateString()


                    username_txt.Text = username
                    firstname_txt.Text = firstName
                    lastname_txt.Text = lastName
                    rollno_txt.Text = rollNo
                    department_txt.Text = departmentid
                    programme_txt.Text = programmeid
                    sem_txt.Text = sem
                    fathername_txt.Text = fatherName
                    mothername_txt.Text = motherName
                    phoneno_txt.Text = phoneNo
                    gender_txt.Text = gender
                    maritalstatus_txt.Text = maritalstatus
                    dob_txt.Text = dateofbirth
                    bloodgroup_txt.Text = bloodgroup
                    dateofjoining_txt.Text = dateofjoining
                End If
            End Using
        End Using
    End Sub

    Private Sub profile_load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim loggedInUsername As String = getLoggedInUsername()
        displayProfileDetails(loggedInUsername)
    End Sub

    Private Function getLoggedInUsername() As String
        Dim loggedInUsername As String = LOGIN.TextBox1.Text
        Return loggedInUsername
    End Function

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        student.Show()
    End Sub
End Class