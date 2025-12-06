Imports System.IO.Ports
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Net.Http
Imports System.Web.Script.Serialization ' *ต้อง Add Reference System.Web.Extensions ถ้าจะใช้ JSON Parser แบบง่าย หรือใช้ String Split เอาแบบเดิมก็ได้


Public Class Form1
    ' สร้างตัวแปร SerialPort
    Dim WithEvents serialPort As New SerialPort

    ' ตัวแปรสำหรับสถานะการค้นหาอัตโนมัติ
    Private isAutoScanning As Boolean = False

    ' ตัวแปรจับเวลาสำหรับ Timeout 30 วินาที
    Private scanStartTime As DateTime

    ' ตัวแปรเช็คสถานะการแจ้งเตือน
    ' False = ปกติ (ยังไม่เคยแจ้งว่าหาย)
    ' True = แจ้งไปแล้วว่าหาย (กำลังรอให้กลับมา)
    Private hasSentDisconnectAlert As Boolean = False


    'จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง
    ' ตัวแปรจำลองสถานะการเชื่อมต่อ
    Private IsConnected As Boolean = False

    ' Timer สำหรับจำลองการส่งข้อมูลของ ESP32 (ลาก Timer มาวางใน Form หรือประกาศตรงนี้)
    'Private WithEvents SimulationTimer As New Timer()
    Private WithEvents SimulationTimer As New System.Windows.Forms.Timer()
    'จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง จำลอง

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "ESP32 Air Control System"

        Me.CenterToScreen()

        Dim ports As String() = SerialPort.GetPortNames()
        cboPorts.Items.AddRange(ports)
        If cboPorts.Items.Count > 0 Then cboPorts.SelectedIndex = 0

        numLimit.Value = 28.0
        btnSend.Enabled = False

        ' เริ่ม Auto Scan ทันทีที่เปิดโปรแกรม
        cbAutoSelect.Checked = True
        UpdateAutoSelectState()




        ' ตั้งค่า Timer จำลอง (ส่งข้อมูลทุก 1 วินาที)
        SimulationTimer.Interval = 1000

        ' ตั้งค่า Checkbox เริ่มต้น (สมมติว่ามี CheckBox_Simulate)
        ' ถ้าไม่มีให้สร้าง Checkbox บนหน้า Form ชื่อ CheckBox_Simulate
        CheckBox_Simulate.Text = "Simulation Mode (ไม่ต่อ ESP32)"
        CheckBox_Simulate.Checked = True


        If chkAir1.Checked = False And chkAir2.Checked = False Then
            chkAir1.Checked = True  'ไม่ยอมให้ off แอร์ทุกตัว
        End If

        pre_data()
    End Sub

    ' เมื่อติ๊ก/เลิกติ๊ก Auto Select
    Private Sub cbAutoSelect_CheckedChanged(sender As Object, e As EventArgs) Handles cbAutoSelect.CheckedChanged
        UpdateAutoSelectState()
    End Sub

    ' ฟังก์ชันจัดการ UI และเริ่ม/หยุดการค้นหา
    Private Sub UpdateAutoSelectState()
        If cbAutoSelect.Checked Then
            ' --- โหมดอัตโนมัติ ---
            cboPorts.Enabled = False
            btnConnect.Enabled = False

            If Not isAutoScanning Then
                isAutoScanning = True
                scanStartTime = DateTime.Now ' เริ่มจับเวลา
                Log("Auto-Scan Started: Searching for ESP32...")
                Task.Run(AddressOf AutoDetectLoop)
            End If
        Else
            ' --- โหมด Manual ---
            cboPorts.Enabled = True
            btnConnect.Enabled = True
            isAutoScanning = False
            Log("Auto-Scan Stopped. Switched to Manual mode.")
        End If
    End Sub

    ' ฟังก์ชันวนลูปหา (ทำงานใน Background Thread)
    Private Sub AutoDetectLoop()
        While isAutoScanning
            ' 1. ถ้าเชื่อมต่ออยู่แล้ว ให้รีเซ็ตเวลา Timeout ไว้ตลอด (ถือว่าปกติ)
            If serialPort.IsOpen Then
                scanStartTime = DateTime.Now
                Thread.Sleep(1000)
                Continue While
            End If

            ' 2. เริ่มกระบวนการสแกนหา Port
            Dim foundPortName As String = ScanPortsForESP32()

            If foundPortName <> "" Then
                ' >>> กรณี: เจอเครื่อง <<<

                Me.Invoke(Sub()
                              Log("Auto-Detected ESP32 at " & foundPortName)
                              cboPorts.SelectedItem = foundPortName
                              ConnectToSerial()
                          End Sub)

                ' LOGIC: เช็คว่าก่อนหน้านี้เคย "หลุด" จนต้องแจ้งเตือนไปหรือเปล่า?
                If hasSentDisconnectAlert Then
                    ' ถ้าเคยแจ้งว่าหาย -> ตอนนี้กลับมาแล้ว -> แจ้งว่า "Found"
                    NotifyServer("found")

                    ' รีเซ็ตสถานะกลับเป็นปกติ (เพื่อรอรอบถัดไป)
                    hasSentDisconnectAlert = False
                End If

                scanStartTime = DateTime.Now
                Thread.Sleep(2000)
            Else
                ' >>> กรณี: ไม่เจอเครื่อง <<<

                ' เช็คว่าหายไปนานเกิน 30 วิ หรือยัง?
                Dim elapsedSpan As TimeSpan = DateTime.Now - scanStartTime

                ' ถ้าเกิน 30 วิ และ "ยังไม่เคยแจ้งเตือน"
                If elapsedSpan.TotalSeconds >= 30 AndAlso Not hasSentDisconnectAlert Then
                    ' แจ้งเตือนว่า "Lost"
                    NotifyServer("lost")

                    ' Mark ไว้ว่าแจ้งแล้ว (จะได้ไม่ส่งซ้ำ และรอส่ง Found ตอนกลับมา)
                    hasSentDisconnectAlert = True
                End If

                Thread.Sleep(2000)
            End If
        End While
    End Sub

    ' ฟังก์ชันแจ้งเตือน Server (ส่ง type=lost หรือ type=found)
    Private Async Sub NotifyServer(status As String)
        Try
            Using client As New HttpClient()
                ' ส่ง status ไปบอก PHP
                Dim url As String = "https://nongmamong.com/iot/disconnect_mc.php?type=" & status
                Dim response = Await client.GetAsync(url)

                Me.Invoke(Sub()
                              If response.IsSuccessStatusCode Then
                                  If status = "lost" Then
                                      Log("⚠️ Alert Sent: Connection LOST (>30s)")
                                  Else
                                      Log("✅ Alert Sent: Connection RESTORED")
                                  End If
                              Else
                                  Log("Alert Error: Server returned " & response.StatusCode.ToString())
                              End If
                          End Sub)
            End Using
        Catch ex As Exception
            Me.Invoke(Sub() Log("Alert Error: " & ex.Message))
        End Try
    End Sub

    ' ฟังก์ชันสแกนหา Port ที่ส่งข้อมูล JSON ถูกต้อง
    Private Function ScanPortsForESP32() As String
        Dim availablePorts As String() = SerialPort.GetPortNames()

        For Each port As String In availablePorts
            If Not isAutoScanning Then Return ""

            Try
                Using tempPort As New SerialPort(port, 115200)
                    tempPort.DtrEnable = True
                    tempPort.RtsEnable = True
                    tempPort.ReadTimeout = 2000
                    tempPort.Open()

                    For i As Integer = 1 To 3
                        Dim line As String = tempPort.ReadLine()
                        If line.Contains("""type"":""data""") Then
                            Return port
                        End If
                    Next
                End Using
            Catch ex As Exception
            End Try
        Next

        Return ""
    End Function

    ' ฟังก์ชันเชื่อมต่อ Serial
    Private Sub ConnectToSerial()
        Try
            If cboPorts.SelectedItem Is Nothing Then Return

            serialPort.PortName = cboPorts.SelectedItem.ToString()
            serialPort.BaudRate = 115200
            serialPort.DtrEnable = True
            serialPort.RtsEnable = True
            serialPort.Open()

            btnConnect.Text = "Disconnect"
            btnConnect.BackColor = Color.LightGreen
            btnSend.Enabled = True
            Log("Connected to " & serialPort.PortName)
        Catch ex As Exception
            Log("Connection Failed: " & ex.Message)
        End Try
    End Sub

    '' ปุ่ม Connect/Disconnect (กดได้เฉพาะตอน Manual Mode)
    'Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
    '    If serialPort.IsOpen Then
    '        Try
    '            serialPort.Close()
    '            btnConnect.Text = "Connect"
    '            btnConnect.BackColor = Color.LightGray
    '            cboPorts.Enabled = True
    '            btnSend.Enabled = False
    '            Log("Disconnected.")
    '        Catch ex As Exception
    '            Log("Disconnect Error: " & ex.Message)
    '        End Try
    '    Else
    '        ConnectToSerial()
    '    End If
    'End Sub

    Sub pre_data()
        Dim air1_status As Integer = If(chkAir1.Checked, 1, 0)
        Dim air2_status As Integer = If(chkAir2.Checked, 1, 0)
        Dim limit_val As Decimal = numLimit.Value

        Dim jsonPayload As String = String.Format("{{""a1"":{0}, ""a2"":{1}, ""limit"":{2}}}", air1_status, air2_status, limit_val)

        txtSendData.Text = jsonPayload
    End Sub

    ' ปุ่มส่งคำสั่งไปยัง ESP32
    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        If serialPort.IsOpen Then
            Try
                'Dim air1_status As Integer = If(chkAir1.Checked, 1, 0)
                'Dim air2_status As Integer = If(chkAir2.Checked, 1, 0)
                'Dim limit_val As Decimal = numLimit.Value

                'Dim jsonPayload As String = String.Format("{{""a1"":{0}, ""a2"":{1}, ""limit"":{2}}}", air1_status, air2_status, limit_val)

                Dim jsonPayload As String = txtSendData.Text.Trim


                serialPort.WriteLine(jsonPayload)
                Log("Sent: " & jsonPayload)
            Catch ex As Exception
                Log("Send Error: " & ex.Message)
            End Try
        End If
    End Sub

    ' รับข้อมูลจาก ESP32 มาแสดง
    Private Sub serialPort_DataReceived(sender As Object, e As SerialDataReceivedEventArgs) Handles serialPort.DataReceived
        Try
            If serialPort.IsOpen Then
                Dim incomingText As String = serialPort.ReadLine()
                Me.Invoke(Sub() Log("RX: " & incomingText.Trim()))
            End If
        Catch ex As Exception
        End Try
    End Sub

    ' ฟังก์ชันช่วยแสดง Log
    Private Sub Log(msg As String)
        rtbLog.AppendText("[" & DateTime.Now.ToString("HH:mm:ss") & "] " & msg & vbCrLf)
        rtbLog.ScrollToCaret()
    End Sub















    ' ปุ่ม Connect / Disconnect
    Private Sub btnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click
        If IsConnected Then
            ' -- กรณีสั่งตัดการเชื่อมต่อ --
            If CheckBox_Simulate.Checked Then
                SimulationTimer.Stop() ' หยุดส่งข้อมูลจำลอง
                AppendLog("Simulation Disconnected.")
            Else
                ' ปิด Port จริง
                If SerialPort1.IsOpen Then SerialPort1.Close()
                AppendLog("Serial Port Disconnected.")
            End If

            IsConnected = False
            btnConnect.Text = "Connect"
            btnConnect.BackColor = Color.LightGray

            btnSend.Enabled = False
        Else
            ' -- กรณีสั่งเชื่อมต่อ --

            If CheckBox_Simulate.Checked Then
                ' === โหมดจำลอง (หลอกโปรแกรมว่าต่อแล้ว) ===
                IsConnected = True
                SimulationTimer.Start() ' เริ่มให้ Timer ทำงานแทน ESP32
                AppendLog("Simulation Connected... (Virtual ESP32 Started)")

                ' จำลองการส่งข้อมูลชุดแรกทันที
                ProcessData(GenerateFakeJSON())

            Else
                ' === โหมดจริง (ต่อผ่าน Serial Port) ===
                Try
                    ' ตั้งค่า Port Name ก่อน (เช่นดึงจาก ComboBox)
                    ' SerialPort1.PortName = "COM3" 
                    SerialPort1.Open()
                    IsConnected = True
                    AppendLog("Serial Port Connected to " & SerialPort1.PortName)
                Catch ex As Exception
                    AppendLog("Error Connecting: " & ex.Message)
                    Return ' ออกจาก Sub ไม่ต้องเปลี่ยนปุ่มเป็น Disconnect
                End Try
            End If

            btnConnect.Text = "Disconnect"
            btnConnect.BackColor = Color.LightGreen

            btnSend.Enabled = True
        End If
    End Sub

    ' Timer นี้ทำหน้าที่เป็น ESP32 ปลอม คอยยิง JSON เข้ามา
    Private Sub SimulationTimer_Tick(sender As Object, e As EventArgs) Handles SimulationTimer.Tick
        If CheckBox_Simulate.Checked = False Then
            Exit Sub
        End If
        ' สร้างข้อมูลหลอกๆ
        Dim fakeJson As String = GenerateFakeJSON()

        txtSendData.Text = fakeJson

        ' ส่งเข้าฟังก์ชันประมวลผลเหมือนกับได้รับจาก Serial Port
        ProcessData(fakeJson)
    End Sub

    ' ฟังก์ชันสร้าง JSON ปลอม (สุ่มค่าให้ดูมีการเคลื่อนไหว)
    Private Function GenerateFakeJSON() As String
        Dim rnd As New Random()

        ' จำลองค่าเปลี่ยนนิดหน่อย
        Dim v1 As Double = 232.0 + (rnd.NextDouble() * 2) ' 232.0 - 234.0
        Dim i1 As Double = 0.2 + (rnd.NextDouble() * 0.05)

        ' สร้าง JSON String ตามรูปแบบที่คุณต้องการ
        ' {"type":"data","v1":232.80,"i1":0.22,"p1":28.90,"pf1":0.56,"v2":232.80,"i2":0.22,"p2":29.00,"pf2":0.56,"rt":26.40,"rh":41.80,"d1":24.25,"d2":22.31}
        Dim json As String = String.Format("{{""type"":""data"",""v1"":{0:F2},""i1"":{1:F2},""p1"":28.90,""pf1"":0.56,""v2"":232.80,""i2"":0.22,""p2"":29.00,""pf2"":0.56,""rt"":26.40,""rh"":41.80,""d1"":24.25,""d2"":22.31}}", v1, i1)

        Return json
    End Function

    ' ---------------------------------------------------------
    ' ส่วนประมวลผลหลัก (ใช้ร่วมกันทั้ง Real และ Sim)
    ' ---------------------------------------------------------
    Private Sub ProcessData(ByVal rawData As String)
        Dim data As String = rawData.Trim()

        ' แสดงผลข้อมูลดิบที่ได้รับ (เพื่อดูว่าเชื่อมต่อแล้ว)
        AppendLog("RX: " & data)

        ' ตัวอย่างการแกะค่า JSON แบบบ้านๆ (String Manipulation) 
        ' เพื่อไม่ต้องลง Library เพิ่มให้ยุ่งยาก
        Try
            If data.Contains("""type"":""data""") Then
                ' ดึงค่า v1 (ตัวอย่างการตัดคำ)
                Dim v1_start As Integer = data.IndexOf("""v1"":") + 5
                Dim v1_end As Integer = data.IndexOf(",", v1_start)
                Dim v1_str As String = data.Substring(v1_start, v1_end - v1_start)

                ' ดึงค่า i1
                Dim i1_start As Integer = data.IndexOf("""i1"":") + 5
                Dim i1_end As Integer = data.IndexOf(",", i1_start)
                Dim i1_str As String = data.Substring(i1_start, i1_end - i1_start)

                ' เอาค่าไปแสดงบนหน้าจอ
                ' Label_V1.Text = v1_str
                ' Label_I1.Text = i1_str
            End If
        Catch ex As Exception
            ' AppendLog("Parse Error: " & ex.Message)
        End Try
    End Sub

    ' ส่วนรับข้อมูลจาก ESP32 ของจริง
    Private Sub SerialPort1_DataReceived(sender As Object, e As IO.Ports.SerialDataReceivedEventArgs) Handles SerialPort1.DataReceived
        Try
            Dim inputData As String = SerialPort1.ReadLine()
            Me.Invoke(Sub()
                          ProcessData(inputData)
                      End Sub)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub AppendLog(msg As String)
        rtbLog.AppendText("[" & DateTime.Now.ToString("HH:mm:ss") & "] " & msg & vbCrLf)
        rtbLog.ScrollToCaret()
    End Sub

    Private Sub btnClearLog_Click(sender As Object, e As EventArgs) Handles btnClearLog.Click
        rtbLog.Text = ""
    End Sub

    Private Sub chkAir1_CheckedChanged(sender As Object, e As EventArgs) Handles chkAir1.CheckedChanged
        If chkAir1.Checked = False And chkAir2.Checked = False Then
            chkAir1.Checked = True  'ไม่ยอมให้ off แอร์ทุกตัว
        End If

        pre_data()
    End Sub

    Private Sub chkAir2_CheckedChanged(sender As Object, e As EventArgs) Handles chkAir2.CheckedChanged
        If chkAir1.Checked = False And chkAir2.Checked = False Then
            chkAir2.Checked = True  'ไม่ยอมให้ off แอร์ทุกตัว
        End If

        pre_data()
    End Sub

    Private Sub numLimit_ValueChanged(sender As Object, e As EventArgs) Handles numLimit.ValueChanged
        pre_data()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        txtHourNow.Text = TimeOfDay.Hour
        txtMinuteNow.Text = TimeOfDay.Minute
        txtSecondNow.Text = TimeOfDay.Second

        txtSecondSum.Text = (CInt(txtHourNow.Text.Trim) * 60 * 60) + (CInt(txtMinuteNow.Text.Trim) * 60) + CInt(txtSecondNow.Text.Trim)
    End Sub
End Class