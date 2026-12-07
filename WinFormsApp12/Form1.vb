Public Class Form1
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Me.ProgressBar1.Value += 2
        If Me.ProgressBar1.Value <= 30 Then
            Me.Text = "PLEASE WAIT"
        ElseIf Me.ProgressBar1.Value <= 50 Then
            Me.Text = "PLEASE WAIT..."
        ElseIf Me.ProgressBar1.Value <= 75 Then
            Me.Text = "PLEASE WAIT.."
        ElseIf Me.ProgressBar1.Value <= 100 Then
            Me.Text = "ALMOST DONE..."
            If Me.ProgressBar1.Value = 100 Then
                Me.Timer1.Dispose()
                Me.Hide()
                LOGIN.Show()
            End If
        End If
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Start()
    End Sub
End Class
