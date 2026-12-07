Imports System.Data.SqlClient

Public Class viewrecord
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"
    Private Sub viewrecord_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.AddRange({"@student", "@teacher"})
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim selectedOption As String = ComboBox1.SelectedItem.ToString()
        DisplayData(selectedOption)
    End Sub

    Private Sub DisplayData(selectedOption As String)
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = ""

            If selectedOption = "@student" Then
                commandText = "SELECT * FROM student"
            ElseIf selectedOption = "@teacher" Then
                commandText = "SELECT * FROM faculty"
            End If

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
        Me.Close()
        admin.Show()
    End Sub
End Class