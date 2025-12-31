Public Class frmSalariedEmployee
    Private txtHourlyWage As Object
    Private txtHourslyWorked As Object

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        Dim dblYearlySalary As Double
        Dim dblWeeklyGross As Double
        Dim dblFICA As Double
        Dim dblStateTax As Double
        Dim dblFederalTax As Double
        Dim dblNet As Double
        Dim dblStateRate As Double

        ' Name validation
        If txtFirstName.Text = String.Empty OrElse txtLastName.Text = String.Empty Then
            MessageBox.Show("First and Last Name are required.")
            Exit Sub
        End If

        ' Salary validation
        If Not Double.TryParse(txtYearlySalary.Text, dblYearlySalary) OrElse dblYearlySalary <= 0 Then
            MessageBox.Show("Invalid yearly salary.")
            Exit Sub
        End If

        ' Weekly Gross
        dblWeeklyGross = dblYearlySalary / 52

        ' Calculations
        dblFICA = CalculateFICA(dblWeeklyGross)
        dblStateTax = CalculateStateTax(dblWeeklyGross, dblStateRate)
        dblFederalTax = CalculateFederalTax(dblWeeklyGross)
        dblNet = dblWeeklyGross - dblFICA - dblStateTax - dblFederalTax

        ' Output
        lblGrossPay.Text = dblWeeklyGross.ToString("C")
        lblFICA.Text = dblFICA.ToString("C")
        lblStateTax.Text = dblStateTax.ToString("C")
        lblFederalTax.Text = dblFederalTax.ToString("C")
        lblNetPay.Text = dblNet.ToString("C")

        ' Daily totals
        dblDailyGrossTotal += dblWeeklyGross
        dblDailyNetTotal += dblNet

    End Sub
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtFirstName.Clear()
        txtLastName.Clear()
        txtYearlySalary.Clear()

        lblGrossPay.Text = ""
        lblFICA.Text = ""
        lblStateTax.Text = ""
        lblFederalTax.Text = ""
        lblNetPay.Text = ""

        txtFirstName.Focus()
    End Sub
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Close()
    End Sub

End Class