Imports System.Data.SqlClient

Public Class admindept
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"

    Private Sub DisplaycourseData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = "SELECT * FROM course"

            Using command As New SqlCommand(commandText, connection)
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    dataTable.Load(reader)
                End Using
                connection.Close()
            End Using
        End Using

        DataGridView1.DataSource = dataTable
        DataGridView1.ReadOnly = True
    End Sub

    Private Sub DisplaydepartmentData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = "SELECT * FROM department"

            Using command As New SqlCommand(commandText, connection)
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    dataTable.Load(reader)
                End Using
                connection.Close()
            End Using
        End Using

        DataGridView1.DataSource = dataTable
        DataGridView1.ReadOnly = True
    End Sub
    Private Sub DisplayprogrammeData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = "SELECT * FROM programme"

            Using command As New SqlCommand(commandText, connection)
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    dataTable.Load(reader)
                End Using
                connection.Close()
            End Using
        End Using

        DataGridView1.DataSource = dataTable
        DataGridView1.ReadOnly = True
    End Sub

    Private Sub InsertCourseData(courseID As Integer, courseName As String)
        ' Insert the course data into the database
        Dim sql As String = "INSERT INTO course (courseid, coursename) VALUES (@courseid, @coursename)"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using command As New SqlCommand(sql, connection)
                ' Add parameters
                command.Parameters.Add("@courseid", SqlDbType.Int).Value = courseID
                command.Parameters.Add("@coursename", SqlDbType.VarChar, 50).Value = courseName

                ' Execute the command
                command.ExecuteNonQuery()
            End Using

            MessageBox.Show("Course details inserted successfully")
            connection.Close()
        End Using
    End Sub

    Private Sub InsertdepartmentData(departmentID As String, departmentName As String)

        Dim sql As String = "INSERT INTO department (departmentID, departmentName) VALUES (@departmentID, @departmentName)"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using command As New SqlCommand(sql, connection)
                ' Add parameters
                command.Parameters.Add("@departmentid", SqlDbType.VarChar, 40).Value = departmentID
                command.Parameters.Add("@departmentname", SqlDbType.VarChar, 50).Value = departmentName

                ' Execute the command
                command.ExecuteNonQuery()
            End Using

            MessageBox.Show("department details inserted successfully")
            connection.Close()
        End Using
    End Sub
    Private Sub InsertProgrammeData(programmeID As String, programmeName As String)
        ' Insert the programme data into the database
        Dim sql As String = "INSERT INTO programme (programmeid, programmename) VALUES (@programmeid, @programmename)"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using command As New SqlCommand(sql, connection)
                ' Add parameters
                command.Parameters.Add("@programmeid", SqlDbType.VarChar, 40).Value = programmeID
                command.Parameters.Add("@programmename", SqlDbType.VarChar, 50).Value = programmeName

                ' Execute the command
                command.ExecuteNonQuery()
            End Using

            MessageBox.Show("Programme details inserted successfully")
            connection.Close()
        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ComboBox1.SelectedItem IsNot Nothing Then
            If ComboBox1.SelectedItem.ToString() = "course" Then
                Dim courseIDInput As String = InputBox("Enter course ID:", "Course ID")
                Dim courseNameInput As String = InputBox("Enter course name:", "Course Name")

                ' Check if the user entered values
                If Not String.IsNullOrEmpty(courseIDInput) AndAlso Not String.IsNullOrEmpty(courseNameInput) Then
                    ' Convert input to appropriate data types
                    Dim courseID As Integer

                    If Integer.TryParse(courseIDInput, courseID) Then
                        ' Call the function to insert course data
                        InsertCourseData(courseID, courseNameInput)
                    Else
                        MessageBox.Show("Invalid input. Please enter a valid course ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                Else
                    MessageBox.Show("Please fill in all the input boxes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            ElseIf ComboBox1.SelectedItem.ToString() = "department" Then
                Dim departmentIDInput As String = InputBox("Enter department ID:", "Department ID")
                Dim departmentNameInput As String = InputBox("Enter department name:", "Department Name")

                ' Check if the user entered values
                If Not String.IsNullOrEmpty(departmentIDInput) AndAlso Not String.IsNullOrEmpty(departmentNameInput) Then
                    ' Call the function to insert department data
                    InsertdepartmentData(departmentIDInput, departmentNameInput)
                Else
                    MessageBox.Show("Please fill in all the input boxes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            ElseIf ComboBox1.SelectedItem.ToString() = "programme" Then
                Dim programmeIDInput As String = InputBox("Enter programme ID:", "Programme ID")
                Dim programmeNameInput As String = InputBox("Enter programme name:", "Programme Name")

                ' Check if the user entered values
                If Not String.IsNullOrEmpty(programmeIDInput) AndAlso Not String.IsNullOrEmpty(programmeNameInput) Then
                    ' Call the function to insert programme data
                    InsertProgrammeData(programmeIDInput, programmeNameInput)
                Else
                    MessageBox.Show("Please fill in all the input boxes.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        admin.Show()
    End Sub

    Private Sub addexams_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.AddRange({"course", "department", "programme"})
        ComboBox1.SelectedIndex = 0 ' Select the first item by default
        DisplaycourseData()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedItem IsNot Nothing Then
            If ComboBox1.SelectedItem.ToString() = "course" Then
                DisplaycourseData()
            ElseIf ComboBox1.SelectedItem.ToString() = "department" Then
                DisplaydepartmentData()
            ElseIf ComboBox1.SelectedItem.ToString() = "programme" Then
                DisplayprogrammeData()
            End If
        End If
    End Sub
End Class