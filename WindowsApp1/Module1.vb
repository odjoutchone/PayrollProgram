Public Module modPayroll

    Public dblDailyGrossTotal As Double
    Public dblDailyNetTotal As Double

    ' Hourly Gross Pay 
    Public Function CalculateHourlyGross(ByVal dblHours As Double, ByVal dblRate As Double)
        If dblHours > 40 Then
            Return (40 * dblRate) + ((dblHours - 40) * dblRate * 1.5)
        Else
            Return dblHours * dblRate
        End If
    End Function

    ' FICA
    Public Function CalculateFICA(ByVal dblGross As Double)
        Return (dblGross * 0.062) + (dblGross * 0.0145)
    End Function

    ' State Tax
    Public Function CalculateStateTax(ByVal dblGross As Double,
                                  ByVal dblRate As Double)
        Return dblGross * dblRate
    End Function

    ' Federal Tax
    Public Function CalculateFederalTax(ByVal dblGross As Double)
        Select Case dblGross
            Case <= 50
                Return 0
            Case <= 500
                Return (dblGross - 50) * 0.1
            Case <= 2500
                Return 45 + (dblGross - 500) * 0.15
            Case <= 5000
                Return 345 + (dblGross - 2500) * 0.2
            Case Else
                Return 845 + (dblGross - 5000) * 0.25
        End Select
    End Function
End Module
