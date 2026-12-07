Imports System.Data.SqlClient

Public Class tresult
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"
    Private Sub DisplayData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = ""
            commandText = "SELECT marks, rollno, facultyid, programmeid, courseid, passfail,attendance FROM result"
            Using command As New SqlCommand(commandText, connection)
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    dataTable.Load(reader)
                End Using
                connection.Close()
            End Using
        End Using

        DataGridView1.DataSource = dataTable
    End Sub
    Private Sub InsertResultData(marks As Integer, rollno As String, facultyID As Integer, programmeid As String, courseid As Integer, passfail As Boolean, attendance As String)
        ' Insert the result data into the database
        Dim sql As String = "INSERT INTO result (marks, rollno, facultyid, programmeid, courseid, passfail, attendance) VALUES (@marks, @rollno, @facultyid, @programmeid, @courseid, @passfail, @attendance)"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using command As New SqlCommand(sql, connection)
                ' Add parameters
                command.Parameters.AddWithValue("@marks", SqlDbType.Int).Value = marks
                command.Parameters.Add("@rollno", SqlDbType.VarChar, 50).Value = rollno
                command.Parameters.AddWithValue("@facultyid", SqlDbType.Int).Value = facultyID
                command.Parameters.Add("@programmeid", SqlDbType.VarChar, 40).Value = programmeid
                command.Parameters.AddWithValue("@courseid", SqlDbType.Int).Value = courseid
                command.Parameters.AddWithValue("@passfail", SqlDbType.Bit).Value = passfail
                command.Parameters.Add("@attendance", SqlDbType.VarChar, 50).Value = attendance

                ' Execute the command
                command.ExecuteNonQuery()
            End Using

            MessageBox.Show("Result details inserted successfully")
            connection.Close()
        End Using
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim marksInput As String = InputBox("Enter marks:", "Marks")
        Dim rollNoInput As String = InputBox("Enter roll number:", "Roll Number")
        Dim facultyIDInput As String = InputBox("Enter faculty ID:", "Faculty ID")
        Dim programmeIDInput As String = InputBox("Enter programme ID:", "Programme ID")
        Dim courseIDInput As String = InputBox("Enter course ID:", "Course ID")
        Dim passFailInput As String = InputBox("Enter pass/fail status (True/False):", "Pass/Fail")
        Dim attendanceInput As String = InputBox("Enter attendance:", "Attendance")

        ' Check if the user entered values
        If Not String.IsNullOrEmpty(marksInput) AndAlso
        Not String.IsNullOrEmpty(rollNoInput) AndAlso
        Not String.IsNullOrEmpty(facultyIDInput) AndAlso
        Not String.IsNullOrEmpty(programmeIDInput) AndAlso
        Not String.IsNullOrEmpty(courseIDInput) AndAlso
        Not String.IsNullOrEmpty(passFailInput) AndAlso
        Not String.IsNullOrEmpty(attendanceInput) Then

            ' Convert input to appropriate data types
            Dim marks As Integer
            Dim facultyID As Integer
            Dim courseID As Integer
            Dim passFail As Boolean

            If Integer.TryParse(marksInput, marks) AndAlso
            Integer.TryParse(facultyIDInput, facultyID) AndAlso
            Integer.TryParse(courseIDInput, courseID) AndAlso
            Boolean.TryParse(passFailInput, passFail) Then

                ' Call the function to insert result data
                InsertResultData(marks, rollNoInput, facultyID, programmeIDInput, courseID, passFail, attendanceInput)
            Else
                MessageBox.Show("Invalid input. Please enter valid marks, faculty ID, course ID, and pass/fail status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            MessageBox.Show("Please fill in all the input boxes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        teacher.Show()
    End Sub

    Private Sub tresult_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.Add("Result")
        ComboBox1.Items.Add("Invigilation")
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedItem.ToString() = "Result" Then
            Button2.Visible = True
            Button3.Visible = True
            DisplayData()
        End If
        If ComboBox1.SelectedItem.ToString() = "Invigilation" Then
            Button2.Visible = False
            Button3.Visible = False
            InvigilationDisplayData()
        End If
    End Sub
    Private Sub UpdateStudentData()
        Dim sql As String = "UPDATE result SET marks = @marks,rollno = @rollno,facultyid = @facultyid,programmeid = @programmeid,courseid = @courseid,passfail = @passfail,attendance = @attendance "
        Using connection As New SqlConnection(connectionString)
            connection.Open()

            For Each row As DataGridViewRow In DataGridView1.Rows
                If Not row.IsNewRow Then
                    Dim marks As Integer = Convert.ToInt32(row.Cells("marks").Value)
                    Dim rollno As String = row.Cells("rollno").Value.ToString()
                    Dim facultyid As Integer = Convert.ToInt32(row.Cells("facultyid").Value)
                    Dim programmeid As String = row.Cells("programmeid").Value.ToString()
                    Dim courseID As Integer = Convert.ToInt32(row.Cells("courseid").Value)
                    Dim passfail As Integer = Convert.ToBoolean(row.Cells("passfail").Value)
                    Dim attendance As String = row.Cells("attendance").Value.ToString()


                    Using command As New SqlCommand(sql, connection)
                        command.Parameters.AddWithValue("@marks", marks)
                        command.Parameters.AddWithValue("@rollno", rollno)
                        command.Parameters.AddWithValue("@facultyid", facultyid)
                        command.Parameters.AddWithValue("@programmeid", programmeid)
                        command.Parameters.AddWithValue("@courseid", courseID)
                        command.Parameters.AddWithValue("@passfail", passfail)
                        command.Parameters.AddWithValue("@attendance", attendance)
                        command.ExecuteNonQuery()
                    End Using
                End If
            Next
            MessageBox.Show("Student details updated")
            connection.Close()
        End Using
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        UpdateStudentData()
    End Sub
    Private Sub InvigilationDisplayData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = ""
            commandText = "SELECT hallname, facultyid, examid, courseid, session FROM ehall where facultyid=@facultyid"
            Using command As New SqlCommand(commandText, connection)
                connection.Open()
                command.Parameters.AddWithValue("@facultyid", Retrievefacultyid)
                Using reader As SqlDataReader = command.ExecuteReader()
                    dataTable.Load(reader)
                End Using
                connection.Close()
            End Using
        End Using

        DataGridView1.DataSource = dataTable
    End Sub
    Private Function Retrievefacultyid() As Integer
        Dim username As String = LOGIN.TextBox1.Text
        Dim facultyid As Integer = 0

        Using connection As New SqlConnection(connectionString)
            Dim query As String = "SELECT facultyid FROM faculty WHERE username = @username"

            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@username", username)

                Try
                    connection.Open()
                    Dim result As Object = command.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                        facultyid = Convert.ToInt32(result)
                    End If
                Catch ex As Exception
                    ' Handle any potential exceptions or errors
                    MessageBox.Show("Error retrieving facultyid: " & ex.Message)
                Finally
                    connection.Close()
                End Try
            End Using
        End Using

        Return facultyid
    End Function

End Class