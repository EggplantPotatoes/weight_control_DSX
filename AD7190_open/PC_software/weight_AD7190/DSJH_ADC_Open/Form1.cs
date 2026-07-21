using System;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Text;
using System.Windows.Forms;

namespace DSJH_ADC_Open
{
    /// <summary>
    /// DSJH ADC 串口工具主窗体
    /// 数据格式: simples:%f,%f\n  (重量值,有效AD内码)
    /// 控制命令: cmd set_zero          (置零)
    ///           cmd set_standard <value> <unit>  (校准)
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly SerialPort serialPort;
        private readonly StringBuilder receiveBuffer = new StringBuilder();
        private const int MaxLogLines = 500;
        // 保存最近一次解析到的原始重量值，便于小数位/单位变化时重新格式化
        private float lastWeightValue = 0f;

        public Form1()
        {
            InitializeComponent();
            serialPort = new SerialPort();
            InitializeSerialPort();
        }

        #region 初始化

        private void InitializeSerialPort()
        {
            serialPort.DataReceived += SerialPort_DataReceived;
            serialPort.Encoding = Encoding.UTF8;
            serialPort.NewLine = "\n";
            serialPort.DataBits = 8;
            serialPort.StopBits = StopBits.One;
            serialPort.Parity = Parity.None;
            serialPort.ReadTimeout = 500;
            serialPort.WriteTimeout = 500;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadPortNames();
            // 默认波特率 115200
            if (cmbBaudRate.Items.Contains("115200"))
                cmbBaudRate.SelectedItem = "115200";
            else if (cmbBaudRate.Items.Count > 0)
                cmbBaudRate.SelectedIndex = cmbBaudRate.Items.Count - 1;
            // 默认单位 g
            if (cmbUnit.Items.Count > 0)
                cmbUnit.SelectedIndex = 0;
            // 单位变化时同步刷新重量值显示
            cmbUnit.SelectedIndexChanged += CmbUnit_SelectedIndexChanged;
            // 应用初始显示
            FormatWeight();
            UpdateStatus("就绪");
        }

        private void LoadPortNames()
        {
            object previous = cmbPort.SelectedItem;
            cmbPort.Items.Clear();
            try
            {
                string[] ports = SerialPort.GetPortNames();
                // 排序 COM1, COM2, ... COM10, COM11
                Array.Sort(ports, (a, b) =>
                {
                    int na = ExtractPortNumber(a);
                    int nb = ExtractPortNumber(b);
                    return na.CompareTo(nb);
                });
                foreach (string port in ports)
                    cmbPort.Items.Add(port);
                if (previous != null && cmbPort.Items.Contains(previous))
                    cmbPort.SelectedItem = previous;
                else if (cmbPort.Items.Count > 0)
                    cmbPort.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                UpdateStatus("获取串口列表失败: " + ex.Message);
            }
        }

        private static int ExtractPortNumber(string portName)
        {
            string num = "";
            foreach (char c in portName)
                if (char.IsDigit(c)) num += c;
            return int.TryParse(num, out int n) ? n : 0;
        }

        #endregion

        #region 串口打开/关闭

        private void btnRefreshPort_Click(object sender, EventArgs e)
        {
            LoadPortNames();
            UpdateStatus("已刷新串口列表");
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            if (serialPort.IsOpen)
                ClosePort();
            else
                OpenPort();
        }

        private void OpenPort()
        {
            try
            {
                if (cmbPort.SelectedItem == null)
                {
                    MessageBox.Show("请选择串口", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (cmbBaudRate.SelectedItem == null)
                {
                    MessageBox.Show("请选择波特率", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                serialPort.PortName = cmbPort.SelectedItem.ToString();
                serialPort.BaudRate = int.Parse(cmbBaudRate.SelectedItem.ToString(),
                    CultureInfo.InvariantCulture);

                serialPort.Open();
                btnOpen.Text = "关闭串口";
                btnOpen.BackColor = Color.LightCoral;
                cmbPort.Enabled = false;
                cmbBaudRate.Enabled = false;
                btnRefreshPort.Enabled = false;
                UpdateStatus("串口已打开: " + serialPort.PortName + " @ " + serialPort.BaudRate);
            }
            catch (Exception ex)
            {
                MessageBox.Show("打开串口失败:\r\n" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClosePort()
        {
            try
            {
                serialPort.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("关闭串口失败:\r\n" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnOpen.Text = "打开串口";
                btnOpen.BackColor = Color.LightGreen;
                cmbPort.Enabled = true;
                cmbBaudRate.Enabled = true;
                btnRefreshPort.Enabled = true;
                UpdateStatus("串口已关闭");
            }
        }

        #endregion

        #region 数据接收与解析

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (!serialPort.IsOpen) return;
            try
            {
                int bytes = serialPort.BytesToRead;
                if (bytes <= 0) return;
                byte[] buffer = new byte[bytes];
                serialPort.Read(buffer, 0, bytes);
                string text = Encoding.UTF8.GetString(buffer);
                receiveBuffer.Append(text);

                // 处理完整行（按 '\n' 分隔）
                while (true)
                {
                    string all = receiveBuffer.ToString();
                    int nl = all.IndexOf('\n');
                    if (nl < 0) break;
                    string line = all.Substring(0, nl).TrimEnd('\r');
                    receiveBuffer.Remove(0, nl + 1);
                    if (!string.IsNullOrEmpty(line))
                        ProcessLine(line);
                }
            }
            catch (Exception ex)
            {
                SafeInvoke(() => UpdateStatus("接收异常: " + ex.Message));
            }
        }

        /// <summary>
        /// 解析一行数据。格式: simples:%f,%f
        /// 例如: simples:12.345,6789.0
        /// </summary>
        private void ProcessLine(string line)
        {
            // 解析重量值与AD内码
            if (line.StartsWith("simples:", StringComparison.Ordinal))
            {
                string data = line.Substring("simples:".Length).Trim();
                string[] parts = data.Split(',');
                if (parts.Length >= 2)
                {
                    if (float.TryParse(parts[0].Trim(), NumberStyles.Float,
                        CultureInfo.InvariantCulture, out float weightValue) &&
                        float.TryParse(parts[1].Trim(), NumberStyles.Float,
                        CultureInfo.InvariantCulture, out float adValue))
                    {
                        lastWeightValue = weightValue;
                        SafeInvoke(() =>
                        {
                            FormatWeight();
                            // AD 内码显示为整数（四舍五入）
                            lblAdValue.Text = ((long)Math.Round(adValue)).ToString(CultureInfo.InvariantCulture);
                        });
                    }
                }
            }

            // 记录原始数据到日志
            SafeInvoke(() => AppendReceiveLog(line));
        }

        /// <summary>
        /// 根据当前小数位设置和单位格式化重量值显示。
        /// 小数位范围 0~3，对原始值按指定小数位四舍五入。
        /// 例如: 原始 499.999, 小数位=2 → 显示 "500.00 g"
        /// </summary>
        private void FormatWeight()
        {
            int decimals = (int)numDecimalPlaces.Value;
            if (decimals < 0) decimals = 0;
            if (decimals > 3) decimals = 3;
            double rounded = Math.Round(lastWeightValue, decimals);
            string format = "F" + decimals.ToString(CultureInfo.InvariantCulture);
            string numStr = rounded.ToString(format, CultureInfo.InvariantCulture);
            string unit = cmbUnit.SelectedItem?.ToString() ?? "g";
            lblWeightValue.Text = numStr + " " + unit;
        }

        private void numDecimalPlaces_ValueChanged(object sender, EventArgs e)
        {
            FormatWeight();
        }

        private void CmbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            FormatWeight();
        }

        private void AppendReceiveLog(string line)
        {
            try
            {
                // 控制日志长度
                if (txtReceive.Lines.Length > MaxLogLines)
                {
                    int keep = 300;
                    string[] lines = txtReceive.Lines;
                    int start = lines.Length - keep;
                    if (start < 0) start = 0;
                    var kept = new string[lines.Length - start];
                    Array.Copy(lines, start, kept, 0, kept.Length);
                    txtReceive.Lines = kept;
                }
                txtReceive.AppendText("[" + DateTime.Now.ToString("HH:mm:ss.fff") + "] " + line + "\r\n");
            }
            catch
            {
                // 忽略日志写入异常
            }
        }

        #endregion

        #region 命令发送

        private void btnSetZero_Click(object sender, EventArgs e)
        {
            SendCommand("cmd set_zero");
        }

        private void btnCalibrate_Click(object sender, EventArgs e)
        {
            string value = txtStandardValue.Text.Trim();
            if (string.IsNullOrEmpty(value))
            {
                MessageBox.Show("请输入校准砝码数据", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStandardValue.Focus();
                return;
            }
            if (!float.TryParse(value, NumberStyles.Float,
                CultureInfo.InvariantCulture, out float v))
            {
                MessageBox.Show("砝码数据格式不正确，请输入数字", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStandardValue.Focus();
                return;
            }
            // 输出标准格式（去除多余0）
            string numStr = v.ToString("0.######", CultureInfo.InvariantCulture);
            string unit = cmbUnit.SelectedItem?.ToString() ?? "g";
            string cmd = "cmd set_standard " + numStr + " " + unit;
            SendCommand(cmd);
        }

        private void btnSendCustom_Click(object sender, EventArgs e)
        {
            string cmd = txtCustomCmd.Text;
            if (string.IsNullOrEmpty(cmd))
            {
                MessageBox.Show("请输入要发送的命令", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SendCommand(cmd);
        }

        private void SendCommand(string cmd)
        {
            if (!serialPort.IsOpen)
            {
                MessageBox.Show("串口未打开，请先打开串口", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                serialPort.WriteLine(cmd);
                UpdateStatus("已发送: " + cmd);
            }
            catch (Exception ex)
            {
                MessageBox.Show("发送失败:\r\n" + ex.Message, "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 辅助

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            txtReceive.Clear();
            UpdateStatus("日志已清除");
        }

        private void UpdateStatus(string message)
        {
            statusLabel.Text = message;
        }

        /// <summary>
        /// 线程安全地在 UI 线程执行操作
        /// </summary>
        private void SafeInvoke(Action action)
        {
            if (IsDisposed) return;
            try
            {
                if (InvokeRequired)
                    BeginInvoke(action);
                else
                    action();
            }
            catch (InvalidOperationException)
            {
                // 窗体关闭过程中可能抛 InvalidOperationException 或 ObjectDisposedException(子类)，忽略
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (serialPort.IsOpen)
            {
                try { serialPort.Close(); } catch { }
            }
            try { serialPort.Dispose(); } catch { }
        }

        #endregion
    }
}
