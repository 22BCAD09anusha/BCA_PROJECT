Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class addrecord
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"
    Private Sub addrecord_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
                DataGridView1.ReadOnly = True
            ElseIf selectedOption = "@teacher" Then
                commandText = "SELECT * FROM faculty"
                DataGridView1.ReadOnly = True
            End If

            Using command As New SqlCommand(commandText, connection)
                connection.Open()
                Using reader As SqlDataReader = command.ExecuteReader()
                    dataTable.Load(reader)
                End Using
            End Using
            connection.Close()
        End Using

        DataGridView1.DataSource = dataTable
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        admin.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim selectedOption As String = ComboBox1.SelectedItem.ToString()

        If selectedOption = "@student" Then
            Dim studentadd As New studentadd()
            Me.Hide()
            studentadd.ShowDialog()
        ElseIf selectedOption = "@teacher" Then
            Dim teacheradd As New teacheradd()
            Me.Hide()
            teacheradd.ShowDialog()
        End If
    End Sub
End Class