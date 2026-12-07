Imports System.Data.SqlClient

Public Class result
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"


    Private Sub result_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayData()
    End Sub
    Private Sub DisplayData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = ""
            commandText = "Select courseid,marks,rollno,passfail,attendance from result where rollno=@rollno"
            Using command As New SqlCommand(commandText, connection)
                connection.Open()
                command.Parameters.AddWithValue("@rollNo", RetrieveRollNo)
                Using reader As SqlDataReader = command.ExecuteReader()
                    dataTable.Load(reader)
                End Using
                connection.Close()
            End Using
        End Using

        DataGridView1.DataSource = dataTable
        DataGridView1.ReadOnly = True
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
        Exam.Show()
    End Sub
    Private Function RetrieveRollNo()
        Dim username As String = LOGIN.TextBox1.Text
        Dim rollNo As String = ""

        Using connection As New SqlConnection(connectionString)
            Dim query As String = "SELECT rollno FROM student WHERE username = @username"

            Using command As New SqlCommand(query, connection)
                command.Parameters.AddWithValue("@username", username)

                Try
                    connection.Open()
                    rollNo = Convert.ToString(command.ExecuteScalar())
                Catch ex As Exception
                    ' Handle any potential exceptions or errors
                    MessageBox.Show("Error retrieving roll number: " & ex.Message)
                Finally
                    connection.Close()
                End Try
            End Using
        End Using

        Return rollNo
    End Function
End Class
