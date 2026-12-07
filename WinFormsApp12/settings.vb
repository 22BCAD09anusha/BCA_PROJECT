Imports System.Data.SqlClient

Public Class settings
    Dim connectionString As String = "Data Source=DESKTOP-2UQCQQV\SQLEXPRESS04;Initial Catalog=vbmultiuser;Integrated Security=True"

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim usernameToRemove As String = InputBox("Enter the username of the user and AdminID to remove:", "Remove User")

        If Not String.IsNullOrEmpty(usernameToRemove) Then
            RemoveUser(usernameToRemove)
        Else
            MessageBox.Show("Please enter a valid username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub RemoveUser(usernameToRemove As String)
        Dim removeLoginSql As String = "DELETE FROM login WHERE username = @username"
        Dim removeAdminSql As String = "DELETE FROM admin WHERE adminname = @adminname"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Dim adminId As Integer = usernameToAdminID(usernameToRemove)

            If adminId > 0 Then
                Using removeAdminCommand As New SqlCommand(removeAdminSql, connection)
                    removeAdminCommand.Parameters.AddWithValue("@adminname", usernameToRemove)
                    removeAdminCommand.ExecuteNonQuery()
                End Using
            End If

            Using removeLoginCommand As New SqlCommand(removeLoginSql, connection)
                removeLoginCommand.Parameters.AddWithValue("@username", usernameToRemove)
                removeLoginCommand.ExecuteNonQuery()
            End Using

            MessageBox.Show("User removed successfully from both login and admin tables.")
        End Using
    End Sub


    Private Function usernameToAdminID(usernameToRemove As String) As Integer
        Dim adminId As Integer = 0
        Dim selectAdminIdSql As String = "SELECT adminid FROM admin WHERE adminname = @adminname"

        Using connection As New SqlConnection(connectionString)
            connection.Open()

            Using selectAdminIdCommand As New SqlCommand(selectAdminIdSql, connection)
                selectAdminIdCommand.Parameters.AddWithValue("@adminname", usernameToRemove)
                Dim result As Object = selectAdminIdCommand.ExecuteScalar()
                If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                    adminId = Convert.ToInt32(result)
                End If
            End Using
        End Using

        Return adminId
    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.Hide()
        LOGIN.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Hide()
        admin.Show()
    End Sub
End Class
