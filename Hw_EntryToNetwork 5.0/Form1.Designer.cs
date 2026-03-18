namespace Hw_EntryToNetwork_5._0
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpConnection = new GroupBox();
            button1 = new Button();
            cmbColor = new ComboBox();
            lblColor = new Label();
            btnConnect = new Button();
            txtLocalPort = new TextBox();
            lblLocalPort = new Label();
            txtRemotePort = new TextBox();
            lblRemotePort = new Label();
            txtRemoteIP = new TextBox();
            lblRemoteIP = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            grpChat = new GroupBox();
            rtbChat = new RichTextBox();
            grpMessage = new GroupBox();
            btnSend = new Button();
            txtMessage = new TextBox();
            button2 = new Button();
            grpConnection.SuspendLayout();
            grpChat.SuspendLayout();
            grpMessage.SuspendLayout();
            SuspendLayout();
            // 
            // grpConnection
            // 
            grpConnection.Controls.Add(button1);
            grpConnection.Controls.Add(cmbColor);
            grpConnection.Controls.Add(lblColor);
            grpConnection.Controls.Add(btnConnect);
            grpConnection.Controls.Add(txtLocalPort);
            grpConnection.Controls.Add(lblLocalPort);
            grpConnection.Controls.Add(txtRemotePort);
            grpConnection.Controls.Add(lblRemotePort);
            grpConnection.Controls.Add(txtRemoteIP);
            grpConnection.Controls.Add(lblRemoteIP);
            grpConnection.Controls.Add(txtUsername);
            grpConnection.Controls.Add(lblUsername);
            grpConnection.Location = new Point(10, 9);
            grpConnection.Margin = new Padding(3, 2, 3, 2);
            grpConnection.Name = "grpConnection";
            grpConnection.Padding = new Padding(3, 2, 3, 2);
            grpConnection.Size = new Size(665, 90);
            grpConnection.TabIndex = 0;
            grpConnection.TabStop = false;
            grpConnection.Text = "Настройки подключения";
            // 
            // button1
            // 
            button1.Location = new Point(525, 58);
            button1.Name = "button1";
            button1.Size = new Size(131, 23);
            button1.TabIndex = 11;
            button1.Text = "Переподключиться";
            button1.UseVisualStyleBackColor = true;
            button1.Click += RecconectBtn_Click;
            // 
            // cmbColor
            // 
            cmbColor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbColor.FormattingEnabled = true;
            cmbColor.Location = new Point(232, 58);
            cmbColor.Margin = new Padding(3, 2, 3, 2);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new Size(176, 23);
            cmbColor.TabIndex = 10;
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Location = new Point(232, 41);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(73, 15);
            lblColor.TabIndex = 9;
            lblColor.Text = "Цвет текста:";
            // 
            // btnConnect
            //
            btnConnect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConnect.Location = new Point(525, 14);
            btnConnect.Margin = new Padding(3, 2, 3, 2);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(131, 34);
            btnConnect.TabIndex = 8;
            btnConnect.Text = "Подключиться";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // txtLocalPort
            // 
            txtLocalPort.Location = new Point(424, 58);
            txtLocalPort.Margin = new Padding(3, 2, 3, 2);
            txtLocalPort.Name = "txtLocalPort";
            txtLocalPort.Size = new Size(88, 23);
            txtLocalPort.TabIndex = 7;
            txtLocalPort.Text = "5001";
            // 
            // lblLocalPort
            // 
            lblLocalPort.AutoSize = true;
            lblLocalPort.Location = new Point(424, 41);
            lblLocalPort.Name = "lblLocalPort";
            lblLocalPort.Size = new Size(102, 15);
            lblLocalPort.TabIndex = 6;
            lblLocalPort.Text = "Локальный порт:";
            // 
            // txtRemotePort
            // 
            txtRemotePort.Location = new Point(424, 22);
            txtRemotePort.Margin = new Padding(3, 2, 3, 2);
            txtRemotePort.Name = "txtRemotePort";
            txtRemotePort.Size = new Size(88, 23);
            txtRemotePort.TabIndex = 5;
            txtRemotePort.Text = "5000";
            // 
            // lblRemotePort
            // 
            lblRemotePort.AutoSize = true;
            lblRemotePort.Location = new Point(328, 25);
            lblRemotePort.Name = "lblRemotePort";
            lblRemotePort.Size = new Size(84, 15);
            lblRemotePort.TabIndex = 4;
            lblRemotePort.Text = "Порт другого:";
            // 
            // txtRemoteIP
            // 
            txtRemoteIP.Location = new Point(105, 58);
            txtRemoteIP.Margin = new Padding(3, 2, 3, 2);
            txtRemoteIP.Name = "txtRemoteIP";
            txtRemoteIP.Size = new Size(114, 23);
            txtRemoteIP.TabIndex = 3;
            txtRemoteIP.Text = "127.0.0.1";
            // 
            // lblRemoteIP
            // 
            lblRemoteIP.AutoSize = true;
            lblRemoteIP.Location = new Point(13, 61);
            lblRemoteIP.Name = "lblRemoteIP";
            lblRemoteIP.Size = new Size(66, 15);
            lblRemoteIP.TabIndex = 2;
            lblRemoteIP.Text = "IP другого:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(105, 22);
            txtUsername.Margin = new Padding(3, 2, 3, 2);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(210, 23);
            txtUsername.TabIndex = 1;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(13, 25);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(65, 15);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Ваше имя:";
            // 
            // grpChat
            // 
            grpChat.Controls.Add(rtbChat);
            grpChat.Location = new Point(10, 104);
            grpChat.Margin = new Padding(3, 2, 3, 2);
            grpChat.Name = "grpChat";
            grpChat.Padding = new Padding(3, 2, 3, 2);
            grpChat.Size = new Size(665, 285);
            grpChat.TabIndex = 1;
            grpChat.TabStop = false;
            grpChat.Text = "История чата";
            // 
            // rtbChat
            // 
            rtbChat.BackColor = Color.White;
            rtbChat.BorderStyle = BorderStyle.FixedSingle;
            rtbChat.Dock = DockStyle.Fill;
            rtbChat.Location = new Point(3, 18);
            rtbChat.Margin = new Padding(3, 2, 3, 2);
            rtbChat.Name = "rtbChat";
            rtbChat.ReadOnly = true;
            rtbChat.Size = new Size(659, 265);
            rtbChat.TabIndex = 0;
            rtbChat.Text = "";
            // 
            // grpMessage
            // 
            grpMessage.Controls.Add(button2);
            grpMessage.Controls.Add(btnSend);
            grpMessage.Controls.Add(txtMessage);
            grpMessage.Location = new Point(10, 393);
            grpMessage.Margin = new Padding(3, 2, 3, 2);
            grpMessage.Name = "grpMessage";
            grpMessage.Padding = new Padding(3, 2, 3, 2);
            grpMessage.Size = new Size(665, 60);
            grpMessage.TabIndex = 2;
            grpMessage.TabStop = false;
            grpMessage.Text = "Отправить сообщение";
            // 
            // btnSend
            // 
            btnSend.Enabled = false;
            btnSend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSend.Location = new Point(416, 22);
            btnSend.Margin = new Padding(3, 2, 3, 2);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(96, 30);
            btnSend.TabIndex = 1;
            btnSend.Text = "Отправить";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // txtMessage
            // 
            txtMessage.Enabled = false;
            txtMessage.Font = new Font("Segoe UI", 11F);
            txtMessage.Location = new Point(13, 22);
            txtMessage.Margin = new Padding(3, 2, 3, 2);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(395, 27);
            txtMessage.TabIndex = 0;
            txtMessage.KeyPress += txtMessage_KeyPress;
            // 
            // button2
            // 
            button2.Enabled = false;
            button2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button2.Location = new Point(518, 22);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(144, 30);
            button2.TabIndex = 2;
            button2.Text = "Сохранить чат";
            button2.UseVisualStyleBackColor = true;
            button2.Click += btnSaveChat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(686, 462);
            Controls.Add(grpMessage);
            Controls.Add(grpChat);
            Controls.Add(grpConnection);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UDP Chat";
            grpConnection.ResumeLayout(false);
            grpConnection.PerformLayout();
            grpChat.ResumeLayout(false);
            grpMessage.ResumeLayout(false);
            grpMessage.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpConnection;
        private Label lblUsername;
        private TextBox txtUsername;
        private TextBox txtRemoteIP;
        private Label lblRemoteIP;
        private TextBox txtRemotePort;
        private Label lblRemotePort;
        private TextBox txtLocalPort;
        private Label lblLocalPort;
        private Button btnConnect;
        private ComboBox cmbColor;
        private Label lblColor;
        private GroupBox grpChat;
        private RichTextBox rtbChat;
        private GroupBox grpMessage;
        private TextBox txtMessage;
        private Button btnSend;
        private Button button1;
        private Button button2;
    }
}
