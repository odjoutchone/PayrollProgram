Public Class frmHourlyEmployee
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        Dim dblHoursWorked As Double
        Dim dblHourlyWage As Double
        Dim dblGrossPay As Double
        Dim dblFICA As Double
        Dim dblStateTax As Double
        Dim dblFederalTax As Double
        Dim dblNetPay As Double
        Dim dblStateRate As Double

        ' Validate Name 
        If txtFirstName.Text = String.Empty OrElse txtLastName.Text = String.Empty Then
            MessageBox.Show("First and Last Name are required.")
            Exit Sub
        End If

        ' Validate Hours Worked
        If Not Double.TryParse(txtHourlyWorked.Text, dblHoursWorked) OrElse dblHoursWorked <= 0 Then
            MessageBox.Show("Enter valid hours worked.")
            Exit Sub
        End If

        ' Validate Hourly Wage
        If Not Double.TryParse(txtHourlyWage.Text, dblHourlyWage) OrElse dblHourlyWage <= 0 Then
            MessageBox.Show("Enter valid hourly wage.")
            Exit Sub
        End If

        ' Determine State Tax Rate
        If rdoOhio.Checked Then
            dblStateRate = 0.065
        ElseIf rdoKentucky.Checked Then
            dblStateRate = 0.06
        ElseIf rdoIndiana.Checked Then
            dblStateRate = 0.055
        Else
            MessageBox.Show("Please select a state.")
            Exit Sub
        End If

        ' Calculate Gross Pay 
        If dblHoursWorked > 40 Then
            dblGrossPay = (40 * dblHourlyWage) + ((dblHoursWorked - 40) * dblHourlyWage * 1.5)
        Else
            dblGrossPay = dblHoursWorked * dblHourlyWage
        End If

        ' Calculate FICA
        dblFICA = (dblGrossPay * 0.062) + (dblGrossPay * 0.0145)

        ' Calculate State Tax
        dblStateTax = dblGrossPay * dblStateRate

        ' Calculate Federal Tax
        Select Case dblGrossPay
            Case <= 50
                dblFederalTax = 0
            Case <= 500
                dblFederalTax = (dblGrossPay - 50) * 0.1
            Case <= 2500
                dblFederalTax = 45 + (dblGrossPay - 500) * 0.15
            Case <= 5000
                dblFederalTax = 345 + (dblGrossPay - 2500) * 0.2
            Case Else
                dblFederalTax = 845 + (dblGrossPay - 5000) * 0.25
        End Select

        ' Net Pay
        dblNetPay = dblGrossPay - dblFICA - dblStateTax - dblFederalTax

        ' Output
        lblGrossPay.Text = dblGrossPay.ToString("C")
        lblFICA.Text = dblFICA.ToString("C")
        lblStateTax.Text = dblStateTax.ToString("C")
        lblFederalTax.Text = dblFederalTax.ToString("C")
        lblNetPay.Text = dblNetPay.ToString("C")

    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtFirstName.Clear()
        txtLastName.Clear()
        txtHourlyWage.Clear()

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