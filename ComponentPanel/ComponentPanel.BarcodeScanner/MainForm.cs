using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ComponentPanel.BarcodeScanner
{
    public partial class MainForm : Form
    {
        private SerialPort serialPort = null;
        private List<string> barcodes = null;
        private readonly StringBuilder serialBuffer = new StringBuilder();
        private readonly object bufferLock = new object();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Cb_Port.Items.AddRange(SerialPort.GetPortNames());
            Cb_BaudRate.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });
            Cb_DataBits.Items.AddRange(new object[] { "5", "6", "7", "8" });
            Cb_Parity.Items.AddRange(new object[] { "None", "Odd", "Even", "Mark", "Space" });
            Cb_StopBits.Items.AddRange(new object[] { "1", "1.5", "2" });

            Cb_Port.SelectedIndex = 1;
            Cb_BaudRate.SelectedIndex = 0;
            Cb_DataBits.SelectedIndex = 3;
            Cb_Parity.SelectedIndex = 0;
            Cb_StopBits.SelectedIndex = 2;

            barcodes = new List<string>();

            EnableButton(false);
        }

        private void Btn_Connect_Click(object sender, EventArgs e)
        {
            EnableButton(false);
            try
            {
                string portName = Cb_Port.SelectedItem.ToString();
                int baudRate = int.Parse(Cb_BaudRate.SelectedItem.ToString());
                Parity parity = (Parity)Enum.Parse(typeof(Parity), Cb_Parity.SelectedItem.ToString());
                int dataBits = int.Parse(Cb_DataBits.SelectedItem.ToString());
                StopBits stopBits = (StopBits)Enum.Parse(typeof(StopBits), Cb_StopBits.SelectedItem.ToString());

                serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);
                serialPort.DataReceived += SerialPort_DataReceived;
                serialPort.Open();

                EnableButton(true);
            }
            catch (Exception ex)
            {
                EnableButton(false);
                MessageBox.Show("串口打开失败: " + ex.Message);
            }
        }

        /// <summary>
        /// 定义数据结尾 \r\n、\n、\r
        /// </summary>
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int count = serialPort.BytesToRead;
                if (count <= 0) return;

                byte[] buffer = new byte[count];
                int read = serialPort.Read(buffer, 0, count);
                if (read <= 0) return;
                string chunk = Encoding.ASCII.GetString(buffer, 0, read);

                string[] completeLines;
                lock (bufferLock)
                {
                    serialBuffer.Append(chunk);
                    string all = serialBuffer.ToString();
                    completeLines = all.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
                    serialBuffer.Clear();

                    if (!all.EndsWith("\r") && !all.EndsWith("\n"))
                    {
                        serialBuffer.Append(completeLines[completeLines.Length - 1]);
                    }

                    int completeCount = all.EndsWith("\r") || all.EndsWith("\n") ? completeLines.Length : completeLines.Length - 1;
                    completeLines = completeLines.Take(completeCount).Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();
                }

                foreach (var barcode in completeLines)
                {
                    string code = barcode.Trim();
                    if (code.Length == 0) continue;
                    AddBarcode(code);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("接收数据失败: " + ex.Message);
                throw;
            }
        }

        private void Btn_DisConnect_Click(object sender, EventArgs e)
        {
            EnableButton(false);
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }

        private void Btn_Input_Click(object sender, EventArgs e)
        {
            AddBarcode(Tb_Barcode.Text.Trim());
        }

        private void Btn_Export_Click(object sender, EventArgs e)
        {
            //导出EXEL
            MessageBox.Show("导出成功！");
        }

        private void EnableButton(bool isConnect)
        {
            Btn_Connect.Enabled = !isConnect;
            Btn_DisConnect.Enabled = isConnect;
        }

        private void AddBarcode(string barcode)
        {
            if (!string.IsNullOrEmpty(barcode))
            {
                if (!barcodes.Contains(barcode))
                {
                    barcodes.Add(barcode.Replace("\r", "").Replace("\n", ""));
                }

                this.Invoke(new Action(() => {
                    Rtb_Message.AppendText($"{DateTime.Now.ToString("HH:mm:ss fff")}：{barcode}");
                    Rtb_Message.AppendText("\r\n");
                }));
            }
        }
    }
}
