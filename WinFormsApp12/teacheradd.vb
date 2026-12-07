Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class teacheradd
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        addrecord.Show()
    End Sub
    Private Sub AddTeacher()


        Using connection As New SqlConnection(connectionString)
            connection.Open()
            Dim usertype = "@teacher"
            Dim commandText As String = "Insert into login (username,password,usertype) values (@username,@password,@usertype) " &
                "INSERT INTO faculty (facultyid, username, facultyname,courseid, email, gender, departmentid,programmeid,maritalstatus,dob,bloodgroup) VALUES (@teacherid, @username, @teachername,@courseid, @email, @gender, @departmentid,@programmeid,@maritalstatus,@dob,@bloodgroup)"
            Using command As New SqlCommand(commandText, connection)
                command.Parameters.AddWithValue("@teacherid", TextBox1.Text)
                command.Parameters.AddWithValue("@username", TextBox2.Text)
                command.Parameters.AddWithValue("@teachername", TextBox3.Text)
                command.Parameters.AddWithValue("@courseid", TextBox4.Text)
                command.Parameters.AddWithValue("@email", TextBox5.Text)
                command.Parameters.AddWithValue("@gender", TextBox6.Text)
                command.Parameters.AddWithValue("@departmentid", TextBox7.Text)
                command.Parameters.AddWithValue("@programmeid", TextBox9.Text)
                command.Parameters.AddWithValue("@password", TextBox8.Text)
                command.Parameters.AddWithValue("@maritalstatus", TextBox16.Text)
                command.Parameters.AddWithValue("@dob", TextBox11.Text)
                command.Parameters.AddWithValue("@bloodgroup", TextBox12.Text)
                command.Parameters.AddWithValue("@usertype", usertype)
                command.ExecuteNonQuery()
            End Using
            connection.Close()
        End Using

        MessageBox.Show("Teacher added successfully.")
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Close()
        addrecord.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        AddTeacher()
    End Sub

    Private Sub teacheradd_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class




