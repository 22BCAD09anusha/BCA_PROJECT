Imports System.Data.SqlClient

Public Class ExamSeating
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"


    Private Sub ExamSeating_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayData()
    End Sub
    Private Sub DisplayData()
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = ""
            commandText = "Select * from ehall "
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

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        Exam.Show()
    End Sub
End Class
