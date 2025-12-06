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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.txtSendData = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnSend = New System.Windows.Forms.Button()
        Me.cboPorts = New System.Windows.Forms.ComboBox()
        Me.btnConnect = New System.Windows.Forms.Button()
        Me.numLimit = New System.Windows.Forms.NumericUpDown()
        Me.rtbLog = New System.Windows.Forms.RichTextBox()
        Me.chkAir1 = New System.Windows.Forms.CheckBox()
        Me.chkAir2 = New System.Windows.Forms.CheckBox()
        Me.cbAutoSelect = New System.Windows.Forms.CheckBox()
        Me.SerialPort1 = New System.IO.Ports.SerialPort(Me.components)
        Me.CheckBox_Simulate = New System.Windows.Forms.CheckBox()
        Me.btnClearLog = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtSecondSum = New System.Windows.Forms.TextBox()
        Me.txtSecondNow = New System.Windows.Forms.TextBox()
        Me.txtMinuteNow = New System.Windows.Forms.TextBox()
        Me.txtHourNow = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.numLimit, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtSendData
        '
        Me.txtSendData.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtSendData.Location = New System.Drawing.Point(142, 214)
        Me.txtSendData.Name = "txtSendData"
        Me.txtSendData.Size = New System.Drawing.Size(550, 20)
        Me.txtSendData.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 217)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(124, 20)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Send Command"
        '
        'btnSend
        '
        Me.btnSend.Location = New System.Drawing.Point(698, 211)
        Me.btnSend.Name = "btnSend"
        Me.btnSend.Size = New System.Drawing.Size(75, 23)
        Me.btnSend.TabIndex = 2
        Me.btnSend.Text = "Send"
        Me.btnSend.UseVisualStyleBackColor = True
        '
        'cboPorts
        '
        Me.cboPorts.FormattingEnabled = True
        Me.cboPorts.Location = New System.Drawing.Point(106, 82)
        Me.cboPorts.Name = "cboPorts"
        Me.cboPorts.Size = New System.Drawing.Size(120, 21)
        Me.cboPorts.TabIndex = 3
        '
        'btnConnect
        '
        Me.btnConnect.Location = New System.Drawing.Point(232, 80)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New System.Drawing.Size(75, 23)
        Me.btnConnect.TabIndex = 4
        Me.btnConnect.Text = "Connect"
        Me.btnConnect.UseVisualStyleBackColor = True
        '
        'numLimit
        '
        Me.numLimit.Location = New System.Drawing.Point(106, 109)
        Me.numLimit.Name = "numLimit"
        Me.numLimit.Size = New System.Drawing.Size(120, 20)
        Me.numLimit.TabIndex = 5
        '
        'rtbLog
        '
        Me.rtbLog.Location = New System.Drawing.Point(142, 273)
        Me.rtbLog.Name = "rtbLog"
        Me.rtbLog.Size = New System.Drawing.Size(550, 300)
        Me.rtbLog.TabIndex = 6
        Me.rtbLog.Text = ""
        '
        'chkAir1
        '
        Me.chkAir1.AutoSize = True
        Me.chkAir1.Location = New System.Drawing.Point(106, 135)
        Me.chkAir1.Name = "chkAir1"
        Me.chkAir1.Size = New System.Drawing.Size(44, 17)
        Me.chkAir1.TabIndex = 7
        Me.chkAir1.Text = "Air1"
        Me.chkAir1.UseVisualStyleBackColor = True
        '
        'chkAir2
        '
        Me.chkAir2.AutoSize = True
        Me.chkAir2.Location = New System.Drawing.Point(106, 158)
        Me.chkAir2.Name = "chkAir2"
        Me.chkAir2.Size = New System.Drawing.Size(44, 17)
        Me.chkAir2.TabIndex = 8
        Me.chkAir2.Text = "Air2"
        Me.chkAir2.UseVisualStyleBackColor = True
        '
        'cbAutoSelect
        '
        Me.cbAutoSelect.AutoSize = True
        Me.cbAutoSelect.Location = New System.Drawing.Point(106, 59)
        Me.cbAutoSelect.Name = "cbAutoSelect"
        Me.cbAutoSelect.Size = New System.Drawing.Size(105, 17)
        Me.cbAutoSelect.TabIndex = 9
        Me.cbAutoSelect.Text = "Auto Select Only"
        Me.cbAutoSelect.UseVisualStyleBackColor = True
        '
        'SerialPort1
        '
        '
        'CheckBox_Simulate
        '
        Me.CheckBox_Simulate.AutoSize = True
        Me.CheckBox_Simulate.Location = New System.Drawing.Point(468, 12)
        Me.CheckBox_Simulate.Name = "CheckBox_Simulate"
        Me.CheckBox_Simulate.Size = New System.Drawing.Size(121, 17)
        Me.CheckBox_Simulate.TabIndex = 13
        Me.CheckBox_Simulate.Text = "CheckBox_Simulate"
        Me.CheckBox_Simulate.UseVisualStyleBackColor = True
        '
        'btnClearLog
        '
        Me.btnClearLog.Location = New System.Drawing.Point(698, 273)
        Me.btnClearLog.Name = "btnClearLog"
        Me.btnClearLog.Size = New System.Drawing.Size(75, 23)
        Me.btnClearLog.TabIndex = 14
        Me.btnClearLog.Text = "Clear"
        Me.btnClearLog.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(404, 63)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(63, 13)
        Me.Label6.TabIndex = 137
        Me.Label6.Text = "เวลาปัจจุบัน"
        '
        'txtSecondSum
        '
        Me.txtSecondSum.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtSecondSum.Location = New System.Drawing.Point(674, 58)
        Me.txtSecondSum.Name = "txtSecondSum"
        Me.txtSecondSum.Size = New System.Drawing.Size(103, 22)
        Me.txtSecondSum.TabIndex = 142
        Me.txtSecondSum.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtSecondNow
        '
        Me.txtSecondNow.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtSecondNow.Location = New System.Drawing.Point(618, 58)
        Me.txtSecondNow.Name = "txtSecondNow"
        Me.txtSecondNow.Size = New System.Drawing.Size(50, 22)
        Me.txtSecondNow.TabIndex = 139
        Me.txtSecondNow.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtMinuteNow
        '
        Me.txtMinuteNow.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtMinuteNow.Location = New System.Drawing.Point(543, 58)
        Me.txtMinuteNow.Name = "txtMinuteNow"
        Me.txtMinuteNow.Size = New System.Drawing.Size(50, 22)
        Me.txtMinuteNow.TabIndex = 138
        Me.txtMinuteNow.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtHourNow
        '
        Me.txtHourNow.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.txtHourNow.Location = New System.Drawing.Point(473, 58)
        Me.txtHourNow.Name = "txtHourNow"
        Me.txtHourNow.Size = New System.Drawing.Size(50, 22)
        Me.txtHourNow.TabIndex = 136
        Me.txtHourNow.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label7.Location = New System.Drawing.Point(594, 54)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(16, 24)
        Me.Label7.TabIndex = 141
        Me.Label7.Text = ":"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(222, Byte))
        Me.Label8.Location = New System.Drawing.Point(522, 54)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(16, 24)
        Me.Label8.TabIndex = 140
        Me.Label8.Text = ":"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 1000
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(788, 585)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtSecondSum)
        Me.Controls.Add(Me.txtSecondNow)
        Me.Controls.Add(Me.txtMinuteNow)
        Me.Controls.Add(Me.txtHourNow)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.btnClearLog)
        Me.Controls.Add(Me.CheckBox_Simulate)
        Me.Controls.Add(Me.cbAutoSelect)
        Me.Controls.Add(Me.chkAir2)
        Me.Controls.Add(Me.chkAir1)
        Me.Controls.Add(Me.rtbLog)
        Me.Controls.Add(Me.numLimit)
        Me.Controls.Add(Me.btnConnect)
        Me.Controls.Add(Me.cboPorts)
        Me.Controls.Add(Me.btnSend)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtSendData)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.numLimit, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtSendData As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSend As Button
    Friend WithEvents cboPorts As ComboBox
    Friend WithEvents btnConnect As Button
    Friend WithEvents numLimit As NumericUpDown
    Friend WithEvents rtbLog As RichTextBox
    Friend WithEvents chkAir1 As CheckBox
    Friend WithEvents chkAir2 As CheckBox
    Friend WithEvents cbAutoSelect As CheckBox
    Friend WithEvents SerialPort1 As IO.Ports.SerialPort
    Friend WithEvents CheckBox_Simulate As CheckBox
    Friend WithEvents btnClearLog As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents txtSecondSum As TextBox
    Friend WithEvents txtSecondNow As TextBox
    Friend WithEvents txtMinuteNow As TextBox
    Friend WithEvents txtHourNow As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Timer1 As Timer
End Class
