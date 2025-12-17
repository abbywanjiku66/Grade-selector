Public Class Form1
    Private Sub btnGrade_Click(sender As Object, e As EventArgs) Handles btnGrade.Click
        Dim iScore As Integer

        iScore = txtgrade.Text

        If iScore < 0 Or iScore > 100 Then
            MsgBox("please enter a valid exam score btwn 0 and 100")
        ElseIf iScore <= 20 Then
            MsgBox("Grade F")
        ElseIf iScore > 20 And iScore <= 30 Then
            MsgBox("Grade E")
        ElseIf iScore > 30 And iScore <= 40 Then
            MsgBox("Grade D")
        ElseIf iScore > 40 And iScore <= 50 Then
            MsgBox("Grade C")
        ElseIf iScore > 50 And iScore <= 60 Then
            MsgBox("Grade B")
        ElseIf iScore > 60 And iScore <= 100 Then
            MsgBox("Grade A")
        End If
    End Sub
End Class
