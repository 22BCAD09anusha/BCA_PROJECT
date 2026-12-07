Imports System.Data.SqlClient

Public Class addexams
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"

    Private Sub DisplayExamData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = "SELECT * FROM exam"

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

    Private Sub DisplayEhallData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = "SELECT * FROM ehall"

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

    Private Sub InsertExamData(examDate As Date, programmeID As String, courseID As Integer)
        ' Insert the exam data into the database
        Dim sql As String = "INSERT INTO exam (examdate, programmeid, courseid) VALUES (@examdate, @programmeid, @courseid)"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using command As New SqlCommand(sql, connection)
                ' Add parameters
                command.Parameters.Add("@examdate", SqlDbType.Date).Value = examDate
                command.Parameters.Add("@programmeid", SqlDbType.VarChar, 40).Value = programmeID
                command.Parameters.Add("@courseid", SqlDbType.Int).Value = courseID

                ' Execute the command
                command.ExecuteNonQuery()
            End Using

            MessageBox.Show("Exam details inserted successfully")
            connection.Close()
        End Using
    End Sub
    Private Sub InsertEhallData(hallname As String, capacity As Integer, facultyID As Integer, session As String, departmentid As String, rollno As String, examid As Integer, seatno As String, courseid As Integer)
        ' Insert the exam data into the database
        Dim sql As String = "INSERT INTO ehall (hallname, capacity, facultyid, departmentid, rollno,examid, seatno, courseid,session) VALUES (@hallname, @capacity, @facultyid, @departmentid, @rollno,@examid,  @seatno, @courseid,@session)"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using command As New SqlCommand(sql, connection)
                ' Add parameters
                command.Parameters.Add("@hallname", SqlDbType.VarChar, 40).Value = hallname
                command.Parameters.AddWithValue("@capacity", SqlDbType.Int).Value = capacity
                command.Parameters.AddWithValue("@facultyid", SqlDbType.Int).Value = facultyID
                command.Parameters.Add("@departmentid", SqlDbType.VarChar, 40).Value = departmentid
                command.Parameters.Add("@rollno", SqlDbType.VarChar, 40).Value = rollno
                command.Parameters.AddWithValue("@examid", SqlDbType.Int).Value = examid
                command.Parameters.Add("@seatno", SqlDbType.VarChar, 40).Value = seatno
                command.Parameters.AddWithValue("@courseid", SqlDbType.Int).Value = courseid
                command.Parameters.Add("@session", SqlDbType.VarChar, 40).Value = session
                ' Execute the command
                command.ExecuteNonQuery()
            End Using

            MessageBox.Show("Invigilation details inserted successfully")
            connection.Close()
        End Using
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If ComboBox1.SelectedItem IsNot Nothing Then
            If ComboBox1.SelectedItem.ToString() = "Exams" Then
                ' Prompt the user to enter exam details
                Dim examDateInput As String = InputBox("Enter exam date (dd-mm-yyyy):", "Exam Date")
                Dim programmeIDInput As String = InputBox("Enter programme ID:", "Programme ID")
                Dim courseIDInput As String = InputBox("Enter course ID:", "Course ID")

                ' Check if the user entered values
                If Not String.IsNullOrEmpty(examDateInput) AndAlso
               Not String.IsNullOrEmpty(programmeIDInput) AndAlso
               Not String.IsNullOrEmpty(courseIDInput) Then
                    ' Convert input to appropriate data types
                    Dim examDate As Date
                    Dim programmeID As String
                    Dim courseID As Integer

                    If Date.TryParse(examDateInput, examDate) AndAlso
                   Integer.TryParse(courseIDInput, courseID) Then
                        programmeID = programmeIDInput

                        ' Call the function to insert exam data
                        InsertExamData(examDate, programmeID, courseID)
                    Else
                        MessageBox.Show("Invalid input. Please enter valid exam date and course ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    MessageBox.Show("Please fill in all the input boxes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            ElseIf ComboBox1.SelectedItem.ToString() = "Invigilation" Then
                Dim hallNameInput As String = InputBox("Enter hall name:", "Hall Name")
                Dim capacityInput As String = InputBox("Enter capacity:", "Capacity")
                Dim facultyIDInput As String = InputBox("Enter faculty ID:", "Faculty ID")
                Dim sessionInput As String = InputBox("Enter session:", "Session")
                Dim departmentIDInput As String = InputBox("Enter department ID:", "Department ID")
                Dim rollNoInput As String = InputBox("Enter student roll number:", "Student Roll Number")
                Dim examIDInput As String = InputBox("Enter exam ID:", "Exam ID")
                Dim seatNoInput As String = InputBox("Enter seat number:", "Seat Number")
                Dim courseIDInput As String = InputBox("Enter course ID:", "Course ID")

                ' Check if the user entered values
                If Not String.IsNullOrEmpty(hallNameInput) AndAlso
                   Not String.IsNullOrEmpty(capacityInput) AndAlso
                   Not String.IsNullOrEmpty(facultyIDInput) AndAlso
                   Not String.IsNullOrEmpty(sessionInput) AndAlso
                   Not String.IsNullOrEmpty(departmentIDInput) AndAlso
                   Not String.IsNullOrEmpty(rollNoInput) AndAlso
                   Not String.IsNullOrEmpty(examIDInput) AndAlso
                   Not String.IsNullOrEmpty(seatNoInput) AndAlso
                   Not String.IsNullOrEmpty(courseIDInput) Then

                    ' Convert input to appropriate data types
                    Dim capacity As Integer
                    Dim facultyID As Integer
                    Dim examID As Integer
                    Dim courseID As Integer

                    If Integer.TryParse(capacityInput, capacity) AndAlso
                       Integer.TryParse(facultyIDInput, facultyID) AndAlso
                       Integer.TryParse(examIDInput, examID) AndAlso
                       Integer.TryParse(courseIDInput, courseID) Then

                        ' Call the function to insert hall data
                        InsertEhallData(hallNameInput, capacity, facultyID, sessionInput, departmentIDInput, rollNoInput, examID, seatNoInput, courseID)
                    Else
                        MessageBox.Show("Invalid input. Please enter valid integer values for capacity, faculty ID, exam ID, and course ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    MessageBox.Show("Please fill in all the input boxes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        End If
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        admin.Show()
    End Sub

    Private Sub addexams_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.AddRange({"Exams", "Invigilation"})
        ComboBox1.SelectedIndex = 0 ' Select the first item by default
        DisplayExamData() ' Display exam data by default
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedItem IsNot Nothing Then
            If ComboBox1.SelectedItem.ToString() = "Exams" Then
                DisplayExamData()
            ElseIf ComboBox1.SelectedItem.ToString() = "Invigilation" Then
                DisplayEhallData()
            End If
        End If
    End Sub
    Private Sub UpdateExamData()
        Dim sql As String = "UPDATE exam SET examdate = @examdate, programmeid = @programmeid, courseid = @courseid WHERE examid = @examid"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            For Each row As DataGridViewRow In DataGridView1.Rows
                If Not row.IsNewRow Then
                    Dim examId As Integer = Convert.ToInt32(row.Cells("examid").Value) ' Assuming examid is the primary key
                    Dim examDate As Date = Convert.ToDateTime(row.Cells("examdate").Value)
                    Dim programmeID As String = row.Cells("programmeid").Value.ToString()
                    Dim courseID As Integer = Convert.ToInt32(row.Cells("courseid").Value)

                    Using command As New SqlCommand(sql, connection)
                        command.Parameters.AddWithValue("@examid", examId) ' Primary key, not updated
                        command.Parameters.AddWithValue("@examdate", examDate)
                        command.Parameters.AddWithValue("@programmeid", programmeID)
                        command.Parameters.AddWithValue("@courseid", courseID)

                        command.ExecuteNonQuery()
                    End Using
                End If
            Next

            MessageBox.Show("Exam details updated successfully")
            connection.Close()
        End Using
    End Sub

    Private Sub UpdateEhallData()
        Dim sql As String = "UPDATE ehall SET hallname = @hallname, capacity = @capacity, facultyid = @facultyid, departmentid = @departmentid, rollno = @rollno,examid = @examid, seatno = @seatno, courseid = @courseid,session=@session WHERE hallid = @hallid"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            For Each row As DataGridViewRow In DataGridView1.Rows
                If Not row.IsNewRow Then
                    Dim hallId As Integer = Convert.ToInt32(row.Cells("hallid").Value) ' Assuming hallid is the primary key
                    Dim hallname As String = row.Cells("hallname").Value.ToString()
                    Dim capacity As Integer = Convert.ToInt32(row.Cells("capacity").Value)
                    Dim facultyid As Integer = Convert.ToInt32(row.Cells("facultyid").Value)
                    Dim departmentid As String = row.Cells("departmentid").Value.ToString()
                    Dim rollno As String = row.Cells("rollno").Value.ToString()
                    Dim examid As Integer = Convert.ToInt32(row.Cells("examid").Value)
                    Dim seatno As String = row.Cells("seatno").Value.ToString()
                    Dim courseid As Integer = Convert.ToInt32(row.Cells("courseid").Value)
                    Dim session As String = row.Cells("session").Value.ToString()

                    Using command As New SqlCommand(sql, connection)
                        command.Parameters.AddWithValue("@hallid", hallId) ' Primary key, not updated
                        command.Parameters.AddWithValue("@hallname", hallname)
                        command.Parameters.AddWithValue("@capacity", capacity)
                        command.Parameters.AddWithValue("@facultyid", facultyid)
                        command.Parameters.AddWithValue("@departmentid", departmentid)
                        command.Parameters.AddWithValue("@rollno", rollno)
                        command.Parameters.AddWithValue("@examid", examid)
                        command.Parameters.AddWithValue("@seatno", seatno)
                        command.Parameters.AddWithValue("@courseid", courseid)
                        command.Parameters.AddWithValue("@session", session)
                        command.ExecuteNonQuery()
                    End Using
                End If
            Next

            MessageBox.Show("Data updated into ehall table successfully.")
            connection.Close()
        End Using
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If ComboBox1.SelectedItem IsNot Nothing Then
            If ComboBox1.SelectedItem.ToString() = "Exams" Then
                UpdateExamData()
            ElseIf ComboBox1.SelectedItem.ToString() = "Invigilation" Then
                UpdateEhallData()
            End If
        End If
    End Sub
End Class
