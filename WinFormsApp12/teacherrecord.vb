Imports System.Data.SqlClient

Public Class teacherrecord
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        teacher.Show()
    End Sub

    Private Sub DisplayData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = "SELECT faculty.*, course.coursename 
                                          FROM faculty 
                                          INNER JOIN course ON faculty.courseid = course.courseid"

            Using command As New SqlCommand(commandText, connection)
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    dataTable.Load(reader)
                End Using
            End Using
        End Using

        DataGridView1.DataSource = dataTable
        DataGridView1.ReadOnly = True
    End Sub

    Private Sub teacherrecord_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayData()
    End Sub
End Class
