<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmHourlyEmployee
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.txtHourlyWorked = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.rdoIndiana = New System.Windows.Forms.RadioButton()
        Me.rdoKentucky = New System.Windows.Forms.RadioButton()
        Me.rdoOhio = New System.Windows.Forms.RadioButton()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.lblFICA = New System.Windows.Forms.Label()
        Me.lblNetPay = New System.Windows.Forms.Label()
        Me.lblFederalTax = New System.Windows.Forms.Label()
        Me.lblStateTax = New System.Windows.Forms.Label()
        Me.lblGrossPay = New System.Windows.Forms.Label()
        Me.txtFICA = New System.Windows.Forms.TextBox()
        Me.txtStateTax = New System.Windows.Forms.TextBox()
        Me.txtFederalTax = New System.Windows.Forms.TextBox()
        Me.txtNetPay = New System.Windows.Forms.TextBox()
        Me.txtGrossPay = New System.Windows.Forms.TextBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtHourlyWage = New System.Windows.Forms.TextBox()
        Me.btnCalculate = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtHourlyWage)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.txtHourlyWorked)
        Me.GroupBox1.Controls.Add(Me.txtLastName)
        Me.GroupBox1.Controls.Add(Me.txtFirstName)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(80, 29)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(314, 179)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Employee Information"
        '
        'txtHourlyWorked
        '
        Me.txtHourlyWorked.Location = New System.Drawing.Point(189, 102)
        Me.txtHourlyWorked.Name = "txtHourlyWorked"
        Me.txtHourlyWorked.Size = New System.Drawing.Size(100, 22)
        Me.txtHourlyWorked.TabIndex = 6
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(189, 61)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(100, 22)
        Me.txtLastName.TabIndex = 5
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(189, 22)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(100, 22)
        Me.txtFirstName.TabIndex = 4
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(7, 108)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(94, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Hours Worked"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(7, 67)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(72, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Last Name"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(7, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "First Name"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rdoIndiana)
        Me.GroupBox2.Controls.Add(Me.rdoKentucky)
        Me.GroupBox2.Controls.Add(Me.rdoOhio)
        Me.GroupBox2.Location = New System.Drawing.Point(80, 225)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(314, 130)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Select State"
        '
        'rdoIndiana
        '
        Me.rdoIndiana.AutoSize = True
        Me.rdoIndiana.Location = New System.Drawing.Point(7, 92)
        Me.rdoIndiana.Name = "rdoIndiana"
        Me.rdoIndiana.Size = New System.Drawing.Size(72, 20)
        Me.rdoIndiana.TabIndex = 2
        Me.rdoIndiana.TabStop = True
        Me.rdoIndiana.Text = "Indiana"
        Me.rdoIndiana.UseVisualStyleBackColor = True
        '
        'rdoKentucky
        '
        Me.rdoKentucky.AutoSize = True
        Me.rdoKentucky.Location = New System.Drawing.Point(7, 57)
        Me.rdoKentucky.Name = "rdoKentucky"
        Me.rdoKentucky.Size = New System.Drawing.Size(82, 20)
        Me.rdoKentucky.TabIndex = 1
        Me.rdoKentucky.TabStop = True
        Me.rdoKentucky.Text = "Kentucky"
        Me.rdoKentucky.UseVisualStyleBackColor = True
        '
        'rdoOhio
        '
        Me.rdoOhio.AutoSize = True
        Me.rdoOhio.Location = New System.Drawing.Point(7, 22)
        Me.rdoOhio.Name = "rdoOhio"
        Me.rdoOhio.Size = New System.Drawing.Size(56, 20)
        Me.rdoOhio.TabIndex = 0
        Me.rdoOhio.TabStop = True
        Me.rdoOhio.Text = "Ohio"
        Me.rdoOhio.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lblFICA)
        Me.GroupBox3.Controls.Add(Me.lblNetPay)
        Me.GroupBox3.Controls.Add(Me.lblFederalTax)
        Me.GroupBox3.Controls.Add(Me.lblStateTax)
        Me.GroupBox3.Controls.Add(Me.lblGrossPay)
        Me.GroupBox3.Controls.Add(Me.txtFICA)
        Me.GroupBox3.Controls.Add(Me.txtStateTax)
        Me.GroupBox3.Controls.Add(Me.txtFederalTax)
        Me.GroupBox3.Controls.Add(Me.txtNetPay)
        Me.GroupBox3.Controls.Add(Me.txtGrossPay)
        Me.GroupBox3.Location = New System.Drawing.Point(69, 386)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(325, 209)
        Me.GroupBox3.TabIndex = 3
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Weekly Total"
        '
        'lblFICA
        '
        Me.lblFICA.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblFICA.Location = New System.Drawing.Point(209, 44)
        Me.lblFICA.Name = "lblFICA"
        Me.lblFICA.Size = New System.Drawing.Size(100, 31)
        Me.lblFICA.TabIndex = 9
        '
        'lblNetPay
        '
        Me.lblNetPay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblNetPay.Location = New System.Drawing.Point(209, 152)
        Me.lblNetPay.Name = "lblNetPay"
        Me.lblNetPay.Size = New System.Drawing.Size(100, 30)
        Me.lblNetPay.TabIndex = 8
        '
        'lblFederalTax
        '
        Me.lblFederalTax.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblFederalTax.Location = New System.Drawing.Point(209, 115)
        Me.lblFederalTax.Name = "lblFederalTax"
        Me.lblFederalTax.Size = New System.Drawing.Size(100, 28)
        Me.lblFederalTax.TabIndex = 7
        '
        'lblStateTax
        '
        Me.lblStateTax.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblStateTax.Location = New System.Drawing.Point(209, 81)
        Me.lblStateTax.Name = "lblStateTax"
        Me.lblStateTax.Size = New System.Drawing.Size(100, 28)
        Me.lblStateTax.TabIndex = 6
        '
        'lblGrossPay
        '
        Me.lblGrossPay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblGrossPay.Location = New System.Drawing.Point(209, 21)
        Me.lblGrossPay.Name = "lblGrossPay"
        Me.lblGrossPay.Size = New System.Drawing.Size(100, 23)
        Me.lblGrossPay.TabIndex = 5
        '
        'txtFICA
        '
        Me.txtFICA.Location = New System.Drawing.Point(7, 53)
        Me.txtFICA.Name = "txtFICA"
        Me.txtFICA.Size = New System.Drawing.Size(100, 22)
        Me.txtFICA.TabIndex = 4
        Me.txtFICA.Text = "FICA"
        '
        'txtStateTax
        '
        Me.txtStateTax.Location = New System.Drawing.Point(7, 87)
        Me.txtStateTax.Name = "txtStateTax"
        Me.txtStateTax.Size = New System.Drawing.Size(100, 22)
        Me.txtStateTax.TabIndex = 3
        Me.txtStateTax.Text = "StateTax"
        '
        'txtFederalTax
        '
        Me.txtFederalTax.Location = New System.Drawing.Point(6, 121)
        Me.txtFederalTax.Name = "txtFederalTax"
        Me.txtFederalTax.Size = New System.Drawing.Size(100, 22)
        Me.txtFederalTax.TabIndex = 2
        Me.txtFederalTax.Text = "Federal Tax"
        '
        'txtNetPay
        '
        Me.txtNetPay.Location = New System.Drawing.Point(6, 160)
        Me.txtNetPay.Name = "txtNetPay"
        Me.txtNetPay.Size = New System.Drawing.Size(100, 22)
        Me.txtNetPay.TabIndex = 1
        Me.txtNetPay.Text = "Net Pay"
        '
        'txtGrossPay
        '
        Me.txtGrossPay.Location = New System.Drawing.Point(10, 22)
        Me.txtGrossPay.Name = "txtGrossPay"
        Me.txtGrossPay.Size = New System.Drawing.Size(100, 22)
        Me.txtGrossPay.TabIndex = 0
        Me.txtGrossPay.Text = "Gross Pay"
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(166, 621)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(106, 46)
        Me.btnClear.TabIndex = 4
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(326, 621)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(105, 46)
        Me.btnExit.TabIndex = 5
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(8, 144)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(86, 16)
        Me.Label4.TabIndex = 7
        Me.Label4.Text = "Hourly Wage"
        '
        'txtHourlyWage
        '
        Me.txtHourlyWage.Location = New System.Drawing.Point(189, 144)
        Me.txtHourlyWage.Name = "txtHourlyWage"
        Me.txtHourlyWage.Size = New System.Drawing.Size(100, 22)
        Me.txtHourlyWage.TabIndex = 8
        '
        'btnCalculate
        '
        Me.btnCalculate.Location = New System.Drawing.Point(12, 621)
        Me.btnCalculate.Name = "btnCalculate"
        Me.btnCalculate.Size = New System.Drawing.Size(106, 46)
        Me.btnCalculate.TabIndex = 6
        Me.btnCalculate.Text = "Calculate"
        Me.btnCalculate.UseVisualStyleBackColor = True
        '
        'frmHourlyEmployee
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(481, 698)
        Me.Controls.Add(Me.btnCalculate)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmHourlyEmployee"
        Me.Text = "Hourly Employee"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents txtHourlyWorked As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents rdoIndiana As RadioButton
    Friend WithEvents rdoKentucky As RadioButton
    Friend WithEvents rdoOhio As RadioButton
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lblFICA As Label
    Friend WithEvents lblNetPay As Label
    Friend WithEvents lblFederalTax As Label
    Friend WithEvents lblStateTax As Label
    Friend WithEvents lblGrossPay As Label
    Friend WithEvents txtFICA As TextBox
    Friend WithEvents txtStateTax As TextBox
    Friend WithEvents txtFederalTax As TextBox
    Friend WithEvents txtNetPay As TextBox
    Friend WithEvents txtGrossPay As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents txtHourlyWage As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents btnExit As Button
    Friend WithEvents btnCalculate As Button
End Class
