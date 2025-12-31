Public Class frmMain

    ' Hourly Employee 
    Private Sub btnHourlyEmployee_Click(sender As Object, e As EventArgs) Handles btnHourlyEmployee.Click
        Dim frmHourly As New frmHourlyEmployee
        frmHourly.ShowDialog()
    End Sub

    ' Salaried Employee 
    Private Sub btnSalariedEmployee_Click(sender As Object, e As EventArgs) Handles btnSalariedEmployee.Click
        Dim frmSalaried As New frmSalariedEmployee
        frmSalaried.ShowDialog()
    End Sub

    ' Show Daily Totals 
    Private Sub btnDailyTotal_Click(sender As Object, e As EventArgs) Handles btnDailyTotal.Click
        MessageBox.Show(
            "Daily Gross Pay Total: " & dblDailyGrossTotal.ToString("C") & vbCrLf &
            "Daily Net Pay Total: " & dblDailyNetTotal.ToString("C"),
            "Daily Totals"
        )
    End Sub

    ' Exit
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

End Class

