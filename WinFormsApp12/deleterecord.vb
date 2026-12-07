Imports System.Data.SqlClient

Public Class deleterecord
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"
    Private Sub deleterecord_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.AddRange({"@student", "@teacher"})
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim selectedOption As String = ComboBox1.SelectedItem.ToString()
        DisplayData(selectedOption)
    End Sub

    Private Sub DisplayData(selectedOption As String)
        Dim dataTable As New DataTable()

        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = "SELECT * FROM login WHERE usertype = @usertype"

            Using command As New SqlCommand(commandText, connection)
                command.Parameters.AddWithValue("@usertype", selectedOption)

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
        admin.Show()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim selectedOption As String = ComboBox1.SelectedItem.ToString()
        Dim username As String = InputBox("Enter the username to remove:", "Remove User")

        If Not String.IsNullOrEmpty(username) Then
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to remove the user with username '" & username & "'?", "Confirmation", MessageBoxButtons.OKCancel)
            If result = DialogResult.OK Then
                ' Delete the user from the login table
                RemoveUser(selectedOption, username)
                MessageBox.Show("USER REMOVED SUCCESSFULLY")
            End If
        End If
    End Sub

    Private Sub RemoveUser(userType As String, username As String)
        Using connection As New SqlConnection(connectionString)
            Dim commandText As String = "DELETE FROM login WHERE username = @username"

            Using command As New SqlCommand(commandText, connection)
                command.Parameters.AddWithValue("@username", username)

                connection.Open()
                command.ExecuteNonQuery()
                connection.Close()
            End Using
        End Using

        ' Refresh data display
        ComboBox1_SelectedIndexChanged(Nothing, Nothing)
    End Sub
End Class