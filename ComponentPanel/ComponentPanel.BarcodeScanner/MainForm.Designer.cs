namespace ComponentPanel.BarcodeScanner
{
    partial class MainForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Btn_DisConnect = new System.Windows.Forms.Button();
            this.Btn_Connect = new System.Windows.Forms.Button();
            this.Cb_StopBits = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.Cb_DataBits = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Cb_Parity = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Cb_BaudRate = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Cb_Port = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.Tb_Barcode = new System.Windows.Forms.TextBox();
            this.Btn_Input = new System.Windows.Forms.Button();
            this.Btn_Export = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.Rtb_Message = new System.Windows.Forms.RichTextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Btn_DisConnect);
            this.groupBox1.Controls.Add(this.Btn_Connect);
            this.groupBox1.Controls.Add(this.Cb_StopBits);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.Cb_DataBits);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.Cb_Parity);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.Cb_BaudRate);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.Cb_Port);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(459, 81);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "串口参数";
            // 
            // Btn_DisConnect
            // 
            this.Btn_DisConnect.Location = new System.Drawing.Point(367, 46);
            this.Btn_DisConnect.Name = "Btn_DisConnect";
            this.Btn_DisConnect.Size = new System.Drawing.Size(75, 23);
            this.Btn_DisConnect.TabIndex = 11;
            this.Btn_DisConnect.Text = "断开连接";
            this.Btn_DisConnect.UseVisualStyleBackColor = true;
            this.Btn_DisConnect.Click += new System.EventHandler(this.Btn_DisConnect_Click);
            // 
            // Btn_Connect
            // 
            this.Btn_Connect.Location = new System.Drawing.Point(287, 47);
            this.Btn_Connect.Name = "Btn_Connect";
            this.Btn_Connect.Size = new System.Drawing.Size(75, 23);
            this.Btn_Connect.TabIndex = 10;
            this.Btn_Connect.Text = "建立连接";
            this.Btn_Connect.UseVisualStyleBackColor = true;
            this.Btn_Connect.Click += new System.EventHandler(this.Btn_Connect_Click);
            // 
            // Cb_StopBits
            // 
            this.Cb_StopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_StopBits.FormattingEnabled = true;
            this.Cb_StopBits.Location = new System.Drawing.Point(205, 49);
            this.Cb_StopBits.Name = "Cb_StopBits";
            this.Cb_StopBits.Size = new System.Drawing.Size(75, 20);
            this.Cb_StopBits.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(151, 53);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 12);
            this.label5.TabIndex = 8;
            this.label5.Text = "停止位：";
            // 
            // Cb_DataBits
            // 
            this.Cb_DataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_DataBits.FormattingEnabled = true;
            this.Cb_DataBits.Location = new System.Drawing.Point(71, 49);
            this.Cb_DataBits.Name = "Cb_DataBits";
            this.Cb_DataBits.Size = new System.Drawing.Size(75, 20);
            this.Cb_DataBits.TabIndex = 7;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 53);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 12);
            this.label4.TabIndex = 6;
            this.label4.Text = "数据位：";
            // 
            // Cb_Parity
            // 
            this.Cb_Parity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_Parity.FormattingEnabled = true;
            this.Cb_Parity.Location = new System.Drawing.Point(340, 21);
            this.Cb_Parity.Name = "Cb_Parity";
            this.Cb_Parity.Size = new System.Drawing.Size(102, 20);
            this.Cb_Parity.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(286, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(53, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "校验位：";
            // 
            // Cb_BaudRate
            // 
            this.Cb_BaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_BaudRate.FormattingEnabled = true;
            this.Cb_BaudRate.Location = new System.Drawing.Point(205, 21);
            this.Cb_BaudRate.Name = "Cb_BaudRate";
            this.Cb_BaudRate.Size = new System.Drawing.Size(75, 20);
            this.Cb_BaudRate.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(150, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "波特率：";
            // 
            // Cb_Port
            // 
            this.Cb_Port.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cb_Port.FormattingEnabled = true;
            this.Cb_Port.Location = new System.Drawing.Point(71, 21);
            this.Cb_Port.Name = "Cb_Port";
            this.Cb_Port.Size = new System.Drawing.Size(75, 20);
            this.Cb_Port.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(17, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "端口号：";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Controls.Add(this.Btn_Export);
            this.groupBox2.Controls.Add(this.Btn_Input);
            this.groupBox2.Controls.Add(this.Tb_Barcode);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(12, 99);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(459, 440);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "串口消息";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(9, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 12);
            this.label6.TabIndex = 0;
            this.label6.Text = "新增条码：";
            // 
            // Tb_Barcode
            // 
            this.Tb_Barcode.Location = new System.Drawing.Point(75, 21);
            this.Tb_Barcode.Name = "Tb_Barcode";
            this.Tb_Barcode.Size = new System.Drawing.Size(230, 21);
            this.Tb_Barcode.TabIndex = 1;
            // 
            // Btn_Input
            // 
            this.Btn_Input.Location = new System.Drawing.Point(310, 20);
            this.Btn_Input.Name = "Btn_Input";
            this.Btn_Input.Size = new System.Drawing.Size(66, 23);
            this.Btn_Input.TabIndex = 11;
            this.Btn_Input.Text = "手动输入";
            this.Btn_Input.UseVisualStyleBackColor = true;
            this.Btn_Input.Click += new System.EventHandler(this.Btn_Input_Click);
            // 
            // Btn_Export
            // 
            this.Btn_Export.Location = new System.Drawing.Point(379, 20);
            this.Btn_Export.Name = "Btn_Export";
            this.Btn_Export.Size = new System.Drawing.Size(69, 23);
            this.Btn_Export.TabIndex = 12;
            this.Btn_Export.Text = "导出条码";
            this.Btn_Export.UseVisualStyleBackColor = true;
            this.Btn_Export.Click += new System.EventHandler(this.Btn_Export_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.Rtb_Message);
            this.panel1.Location = new System.Drawing.Point(11, 52);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(437, 377);
            this.panel1.TabIndex = 13;
            // 
            // Rtb_Message
            // 
            this.Rtb_Message.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Rtb_Message.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Rtb_Message.Location = new System.Drawing.Point(0, 0);
            this.Rtb_Message.Name = "Rtb_Message";
            this.Rtb_Message.Size = new System.Drawing.Size(435, 375);
            this.Rtb_Message.TabIndex = 0;
            this.Rtb_Message.Text = "";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(488, 551);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "扫码枪串口通信";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox Cb_Port;
        private System.Windows.Forms.ComboBox Cb_BaudRate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox Cb_Parity;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox Cb_DataBits;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox Cb_StopBits;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button Btn_Connect;
        private System.Windows.Forms.Button Btn_DisConnect;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox Tb_Barcode;
        private System.Windows.Forms.Button Btn_Export;
        private System.Windows.Forms.Button Btn_Input;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RichTextBox Rtb_Message;
    }
}

