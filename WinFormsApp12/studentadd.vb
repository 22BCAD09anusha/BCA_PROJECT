Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class studentadd
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        addrecord.Show()
    End Sub
    Private Sub AddStudent()
        Using connection As New SqlConnection(connectionString)
            connection.Open()
            Dim usertype = "@student"
            Dim commandText As String = "Insert into login (username,password,usertype) values (@username,@password,@usertype) " &
                "INSERT INTO student (username, firstname, lastname, rollno, departmentid, programmeid, sem, fathername, mothername, phoneno, gender,maritalstatus,dob,bloodgroup,dateofjoining) 
                VALUES (@username, @firstname, @lastname, @rollno, @departmentid, @programmeid, @sem, @fathername, @mothername, @phoneno, @gender,@maritalstatus,@dob,@bloodgroup,@dateofjoining)"
            Using command As New SqlCommand(commandText, connection)

                command.Parameters.AddWithValue("@rollno", TextBox1.Text)
                command.Parameters.AddWithValue("@firstname", TextBox2.Text)
                command.Parameters.AddWithValue("@lastname", TextBox3.Text)
                command.Parameters.AddWithValue("@departmentid", TextBox4.Text)
                command.Parameters.AddWithValue("@programmeid", TextBox5.Text)
                command.Parameters.AddWithValue("@sem", TextBox6.Text)
                command.Parameters.AddWithValue("@fathername", TextBox7.Text)
                command.Parameters.AddWithValue("@mothername", TextBox8.Text)
                command.Parameters.AddWithValue("@phoneno", TextBox9.Text)
                command.Parameters.AddWithValue("@gender", TextBox10.Text)
                command.Parameters.AddWithValue("@username", TextBox11.Text)
                command.Parameters.AddWithValue("@password", TextBox12.Text)
                command.Parameters.AddWithValue("@maritalstatus", TextBox13.Text)
                command.Parameters.AddWithValue("@dob", TextBox14.Text)
                command.Parameters.AddWithValue("@bloodgroup", TextBox15.Text)
                command.Parameters.AddWithValue("@dateofjoining", TextBox16.Text)
                command.Parameters.AddWithValue("@usertype", usertype)
                command.ExecuteNonQuery()
            End Using
            connection.Close()
        End Using
        MessageBox.Show("Student added successfully.")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        addrecord.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        AddStudent()
    End Sub
End Class

