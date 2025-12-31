<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtFirstName = New System.Windows.Forms.TextBox()
        Me.txtLastName = New System.Windows.Forms.TextBox()
        Me.txtHoursWorked = New System.Windows.Forms.TextBox()
        Me.txtHourlyWage = New System.Windows.Forms.TextBox()
        Me.rdoOhio = New System.Windows.Forms.RadioButton()
        Me.rdoKentucky = New System.Windows.Forms.RadioButton()
        Me.rdoIndiana = New System.Windows.Forms.RadioButton()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.txtGrossPay = New System.Windows.Forms.TextBox()
        Me.txtFederalTax = New System.Windows.Forms.TextBox()
        Me.txtStateTax = New System.Windows.Forms.TextBox()
        Me.txtFICA = New System.Windows.Forms.TextBox()
        Me.lbnGrossPay = New System.Windows.Forms.Label()
        Me.lblFICA = New System.Windows.Forms.Label()
        Me.lblStateTax = New System.Windows.Forms.Label()
        Me.lblFederalTax = New System.Windows.Forms.Label()
        Me.txtNetPay = New System.Windows.Forms.TextBox()
        Me.lblNetPay = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtHourlyWage)
        Me.GroupBox1.Controls.Add(Me.txtHoursWorked)
        Me.GroupBox1.Controls.Add(Me.txtLastName)
        Me.GroupBox1.Controls.Add(Me.txtFirstName)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(36, 30)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(314, 194)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Employee Information"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.rdoIndiana)
        Me.GroupBox2.Controls.Add(Me.rdoKentucky)
        Me.GroupBox2.Controls.Add(Me.rdoOhio)
        Me.GroupBox2.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(36, 245)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(314, 103)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Select State"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(16, 37)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(82, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "First Name"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(16, 82)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(81, 16)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Last Name"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(19, 127)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(106, 16)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Hours Worked"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(18, 167)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(97, 16)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Hourly Wage"
        '
        'txtFirstName
        '
        Me.txtFirstName.Location = New System.Drawing.Point(139, 37)
        Me.txtFirstName.Name = "txtFirstName"
        Me.txtFirstName.Size = New System.Drawing.Size(147, 22)
        Me.txtFirstName.TabIndex = 4
        '
        'txtLastName
        '
        Me.txtLastName.Location = New System.Drawing.Point(139, 76)
        Me.txtLastName.Name = "txtLastName"
        Me.txtLastName.Size = New System.Drawing.Size(147, 22)
        Me.txtLastName.TabIndex = 6
        '
        'txtHoursWorked
        '
        Me.txtHoursWorked.Location = New System.Drawing.Point(139, 121)
        Me.txtHoursWorked.Name = "txtHoursWorked"
        Me.txtHoursWorked.Size = New System.Drawing.Size(147, 22)
        Me.txtHoursWorked.TabIndex = 7
        '
        'txtHourlyWage
        '
        Me.txtHourlyWage.Location = New System.Drawing.Point(139, 161)
        Me.txtHourlyWage.Name = "txtHourlyWage"
        Me.txtHourlyWage.Size = New System.Drawing.Size(147, 22)
        Me.txtHourlyWage.TabIndex = 8
        '
        'rdoOhio
        '
        Me.rdoOhio.AutoSize = True
        Me.rdoOhio.Location = New System.Drawing.Point(21, 21)
        Me.rdoOhio.Name = "rdoOhio"
        Me.rdoOhio.Size = New System.Drawing.Size(60, 20)
        Me.rdoOhio.TabIndex = 0
        Me.rdoOhio.TabStop = True
        Me.rdoOhio.Text = "Ohio"
        Me.rdoOhio.UseVisualStyleBackColor = True
        '
        'rdoKentucky
        '
        Me.rdoKentucky.AutoSize = True
        Me.rdoKentucky.Location = New System.Drawing.Point(19, 47)
        Me.rdoKentucky.Name = "rdoKentucky"
        Me.rdoKentucky.Size = New System.Drawing.Size(90, 20)
        Me.rdoKentucky.TabIndex = 1
        Me.rdoKentucky.TabStop = True
        Me.rdoKentucky.Text = "Kentucky"
        Me.rdoKentucky.UseVisualStyleBackColor = True
        '
        'rdoIndiana
        '
        Me.rdoIndiana.AutoSize = True
        Me.rdoIndiana.Location = New System.Drawing.Point(19, 73)
        Me.rdoIndiana.Name = "rdoIndiana"
        Me.rdoIndiana.Size = New System.Drawing.Size(79, 20)
        Me.rdoIndiana.TabIndex = 2
        Me.rdoIndiana.TabStop = True
        Me.rdoIndiana.Text = "Indiana"
        Me.rdoIndiana.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.lblNetPay)
        Me.GroupBox3.Controls.Add(Me.txtNetPay)
        Me.GroupBox3.Controls.Add(Me.lblFederalTax)
        Me.GroupBox3.Controls.Add(Me.lblStateTax)
        Me.GroupBox3.Controls.Add(Me.lblFICA)
        Me.GroupBox3.Controls.Add(Me.lbnGrossPay)
        Me.GroupBox3.Controls.Add(Me.txtFICA)
        Me.GroupBox3.Controls.Add(Me.txtStateTax)
        Me.GroupBox3.Controls.Add(Me.txtFederalTax)
        Me.GroupBox3.Controls.Add(Me.txtGrossPay)
        Me.GroupBox3.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(36, 374)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(314, 204)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Weekly Total"
        '
        'txtGrossPay
        '
        Me.txtGrossPay.Location = New System.Drawing.Point(19, 22)
        Me.txtGrossPay.Name = "txtGrossPay"
        Me.txtGrossPay.Size = New System.Drawing.Size(106, 22)
        Me.txtGrossPay.TabIndex = 0
        Me.txtGrossPay.Text = "Gross Pay"
        '
        'txtFederalTax
        '
        Me.txtFederalTax.Location = New System.Drawing.Point(19, 128)
        Me.txtFederalTax.Name = "txtFederalTax"
        Me.txtFederalTax.Size = New System.Drawing.Size(106, 22)
        Me.txtFederalTax.TabIndex = 1
        Me.txtFederalTax.Text = "Federal Tax"
        '
        'txtStateTax
        '
        Me.txtStateTax.Location = New System.Drawing.Point(19, 87)
        Me.txtStateTax.Name = "txtStateTax"
        Me.txtStateTax.Size = New System.Drawing.Size(106, 22)
        Me.txtStateTax.TabIndex = 2
        Me.txtStateTax.Text = "State Tax"
        '
        'txtFICA
        '
        Me.txtFICA.Location = New System.Drawing.Point(22, 48)
        Me.txtFICA.Name = "txtFICA"
        Me.txtFICA.Size = New System.Drawing.Size(103, 22)
        Me.txtFICA.TabIndex = 3
        Me.txtFICA.Text = "FICA"
        '
        'lbnGrossPay
        '
        Me.lbnGrossPay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lbnGrossPay.Location = New System.Drawing.Point(139, 18)
        Me.lbnGrossPay.Name = "lbnGrossPay"
        Me.lbnGrossPay.Size = New System.Drawing.Size(147, 26)
        Me.lbnGrossPay.TabIndex = 4
        '
        'lblFICA
        '
        Me.lblFICA.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblFICA.Location = New System.Drawing.Point(139, 50)
        Me.lblFICA.Name = "lblFICA"
        Me.lblFICA.Size = New System.Drawing.Size(147, 22)
        Me.lblFICA.TabIndex = 5
        '
        'lblStateTax
        '
        Me.lblStateTax.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblStateTax.Location = New System.Drawing.Point(139, 87)
        Me.lblStateTax.Name = "lblStateTax"
        Me.lblStateTax.Size = New System.Drawing.Size(147, 22)
        Me.lblStateTax.TabIndex = 6
        '
        'lblFederalTax
        '
        Me.lblFederalTax.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblFederalTax.Location = New System.Drawing.Point(139, 119)
        Me.lblFederalTax.Name = "lblFederalTax"
        Me.lblFederalTax.Size = New System.Drawing.Size(147, 31)
        Me.lblFederalTax.TabIndex = 7
        '
        'txtNetPay
        '
        Me.txtNetPay.Location = New System.Drawing.Point(19, 165)
        Me.txtNetPay.Name = "txtNetPay"
        Me.txtNetPay.Size = New System.Drawing.Size(106, 22)
        Me.txtNetPay.TabIndex = 8
        Me.txtNetPay.Text = "Net Pay"
        '
        'lblNetPay
        '
        Me.lblNetPay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblNetPay.Location = New System.Drawing.Point(139, 156)
        Me.lblNetPay.Name = "lblNetPay"
        Me.lblNetPay.Size = New System.Drawing.Size(147, 31)
        Me.lblNetPay.TabIndex = 9
        '
        'btnClear
        '
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.Location = New System.Drawing.Point(55, 623)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(106, 37)
        Me.btnClear.TabIndex = 3
        Me.btnClear.Text = "Clear"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExit.Location = New System.Drawing.Point(231, 623)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(119, 37)
        Me.btnExit.TabIndex = 4
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(424, 701)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "Form1"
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
    Friend WithEvents txtHourlyWage As TextBox
    Friend WithEvents txtHoursWorked As TextBox
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents rdoIndiana As RadioButton
    Friend WithEvents rdoKentucky As RadioButton
    Friend WithEvents rdoOhio As RadioButton
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents lblFederalTax As Label
    Friend WithEvents lblStateTax As Label
    Friend WithEvents lblFICA As Label
    Friend WithEvents lbnGrossPay As Label
    Friend WithEvents txtFICA As TextBox
    Friend WithEvents txtStateTax As TextBox
    Friend WithEvents txtFederalTax As TextBox
    Friend WithEvents txtGrossPay As TextBox
    Friend WithEvents lblNetPay As Label
    Friend WithEvents txtNetPay As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button
End Class
