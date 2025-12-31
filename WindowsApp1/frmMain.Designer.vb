<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnSalariedEmployee = New System.Windows.Forms.Button()
        Me.btnHourlyEmployee = New System.Windows.Forms.Button()
        Me.btnDailyTotal = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(33, 357)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(232, 56)
        Me.btnExit.TabIndex = 4
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnSalariedEmployee
        '
        Me.btnSalariedEmployee.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalariedEmployee.Location = New System.Drawing.Point(37, 150)
        Me.btnSalariedEmployee.Name = "btnSalariedEmployee"
        Me.btnSalariedEmployee.Size = New System.Drawing.Size(232, 56)
        Me.btnSalariedEmployee.TabIndex = 5
        Me.btnSalariedEmployee.Text = "Salaried Employee"
        Me.btnSalariedEmployee.UseVisualStyleBackColor = True
        '
        'btnHourlyEmployee
        '
        Me.btnHourlyEmployee.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnHourlyEmployee.Location = New System.Drawing.Point(37, 55)
        Me.btnHourlyEmployee.Name = "btnHourlyEmployee"
        Me.btnHourlyEmployee.Size = New System.Drawing.Size(232, 56)
        Me.btnHourlyEmployee.TabIndex = 6
        Me.btnHourlyEmployee.Text = "Hourly Employee"
        Me.btnHourlyEmployee.UseVisualStyleBackColor = True
        '
        'btnDailyTotal
        '
        Me.btnDailyTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDailyTotal.Location = New System.Drawing.Point(37, 253)
        Me.btnDailyTotal.Name = "btnDailyTotal"
        Me.btnDailyTotal.Size = New System.Drawing.Size(232, 56)
        Me.btnDailyTotal.TabIndex = 7
        Me.btnDailyTotal.Text = "Daily Total"
        Me.btnDailyTotal.UseVisualStyleBackColor = True
        '
        'frmMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(299, 450)
        Me.Controls.Add(Me.btnDailyTotal)
        Me.Controls.Add(Me.btnHourlyEmployee)
        Me.Controls.Add(Me.btnSalariedEmployee)
        Me.Controls.Add(Me.btnExit)
        Me.Name = "frmMain"
        Me.Text = "Main"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnExit As Button
    Friend WithEvents btnSalariedEmployee As Button
    Friend WithEvents btnHourlyEmployee As Button
    Friend WithEvents btnDailyTotal As Button
End Class
