Imports System.Data.SqlClient

Public Class modifyrecord
    Private connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"

    Private Sub modifyrecord_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add("@student")
        ComboBox1.Items.Add("@teacher")
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedItem.ToString() = "@student" Then
            LoadStudentData()
        ElseIf ComboBox1.SelectedItem.ToString() = "@teacher" Then
            LoadTeacherData()
        End If
    End Sub

    Private Sub LoadStudentData()
        Dim sql As String = "SELECT * FROM Student"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using adapter As New SqlDataAdapter(sql, connection)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)
                DataGridView1.DataSource = dataTable
            End Using
            connection.Close()
        End Using
    End Sub

    Private Sub LoadTeacherData()
        Dim sql As String = "SELECT * FROM faculty"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using adapter As New SqlDataAdapter(sql, connection)
                Dim dataTable As New DataTable()
                adapter.Fill(dataTable)
                DataGridView1.DataSource = dataTable
            End Using
            connection.Close()
        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedItem.ToString() = "@student" Then
            UpdateStudentData()
        ElseIf ComboBox1.SelectedItem.ToString() = "@teacher" Then
            UpdateTeacherData()
        End If
    End Sub

    Private Sub UpdateStudentData()
        Dim sql As String = "UPDATE Student SET firstName = @firstName, lastName = @lastName,
 departmentid = @departmentid, programmeid = @programmeid, sem = @sem,fathername = @fathername, mothername= @mothername,phoneno= @phoneno,gender=@gender,maritalstatus=@maritalstatus,dob=@dob,bloodgroup=@bloodgroup,dateofjoining=@dateofjoining where rollno=@rollno"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            For Each row As DataGridViewRow In DataGridView1.Rows
                If Not row.IsNewRow Then
                    Dim rollno As String = row.Cells("rollno").Value.ToString()
                    Dim firstname As String = row.Cells("firstname").Value.ToString()
                    Dim lastname As String = row.Cells("lastname").Value.ToString()
                    Dim departmentid As String = row.Cells("departmentid").Value.ToString()
                    Dim programmeid As String = row.Cells("programmeid").Value.ToString()
                    Dim sem As String = row.Cells("sem").Value.ToString()
                    Dim fathername As String = row.Cells("fathername").Value.ToString()
                    Dim mothername As String = row.Cells("mothername").Value.ToString()
                    Dim phoneno As String = row.Cells("phoneno").Value.ToString()
                    Dim gender As String = row.Cells("gender").Value.ToString()
                    Dim maritalstatus As String = row.Cells("maritalstatus").Value.ToString()
                    Dim dateOfBirth As Date = Convert.ToDateTime(row.Cells("dob").Value)
                    Dim bloodgroup As String = row.Cells("bloodgroup").Value.ToString()
                    Dim dateOfJoining As Date = Convert.ToDateTime(row.Cells("dateofjoining").Value)




                    Using command As New SqlCommand(sql, connection)
                        command.Parameters.AddWithValue("@rollno", rollno)
                        command.Parameters.AddWithValue("@firstname", firstname)
                        command.Parameters.AddWithValue("@lastname", lastname)
                        command.Parameters.AddWithValue("@departmentid", departmentid)
                        command.Parameters.AddWithValue("@programmeid", programmeid)
                        command.Parameters.AddWithValue("@sem", sem)
                        command.Parameters.AddWithValue("@fathername", fathername)
                        command.Parameters.AddWithValue("@mothername", mothername)
                        command.Parameters.AddWithValue("@phoneno", phoneno)
                        command.Parameters.AddWithValue("@gender", gender)
                        command.Parameters.AddWithValue("@maritalstatus", maritalstatus)
                        command.Parameters.AddWithValue("@dob", dateOfBirth)

                        command.Parameters.AddWithValue("@bloodgroup", bloodgroup)
                        command.Parameters.AddWithValue("@dateofjoining", dateOfJoining)
                        command.ExecuteNonQuery()
                    End Using
                End If
            Next
            MessageBox.Show("Student details updated")
            connection.Close()
        End Using
    End Sub

    Private Sub UpdateTeacherData()
        Dim sql As String = "UPDATE faculty SET facultyname = @facultyname, courseid = @courseid,email=@email,gender=@gender, departmentid = @departmentid,programmeid=@programmeid,maritalstatus=@maritalstatus,dob=@dob,bloodgroup=@bloodgroup where facultyid=@facultyid"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            For Each row As DataGridViewRow In DataGridView1.Rows
                If Not row.IsNewRow Then
                    Dim facultyid As Integer = Convert.ToInt32(row.Cells("facultyid").Value)
                    Dim facultyname As String = row.Cells("facultyname").Value.ToString()
                    Dim courseid As Integer = Convert.ToInt32(row.Cells("courseid").Value)
                    Dim email As String = row.Cells("email").Value.ToString()
                    Dim gender As String = row.Cells("gender").Value.ToString()
                    Dim departmentid As String = row.Cells("departmentid").Value.ToString()
                    Dim programmeid As String = row.Cells("programmeid").Value.ToString()
                    Dim maritalstatus As String = row.Cells("maritalstatus").Value.ToString()
                    Dim dateOfBirth As Date = Convert.ToDateTime(row.Cells("dob").Value)
                    Dim bloodgroup As String = row.Cells("bloodgroup").Value.ToString()


                    Using command As New SqlCommand(sql, connection)
                        command.Parameters.AddWithValue("@facultyid", facultyid)
                        command.Parameters.AddWithValue("@facultyname", facultyname)
                        command.Parameters.AddWithValue("@courseid", courseid)
                        command.Parameters.AddWithValue("@email", email)
                        command.Parameters.AddWithValue("@gender", gender)
                        command.Parameters.AddWithValue("@departmentid", departmentid)
                        command.Parameters.AddWithValue("@programmeid", programmeid)
                        command.Parameters.AddWithValue("@maritalstatus", maritalstatus)
                        command.Parameters.AddWithValue("@dob", dateOfBirth)

                        command.Parameters.AddWithValue("@bloodgroup", bloodgroup)
                        command.ExecuteNonQuery()
                    End Using
                End If
            Next

            MessageBox.Show("Teacher details updated")
            connection.Close()
        End Using
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Dim admin As New admin()
        admin.Show()
        Me.Close()
    End Sub
End Class