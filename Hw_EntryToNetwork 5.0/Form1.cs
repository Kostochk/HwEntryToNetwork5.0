using System.Net.Sockets;
using System.Net;
using System.Text;

namespace Hw_EntryToNetwork_5._0
{
    public partial class Form1 : Form
    {
        private int remotePort;
        private IPAddress? remoteIPAddr;
        private int localPort;
        private string username = string.Empty;
        private Color userColor = Color.Black;
        private UdpClient? udpClient;
        private Thread? receiveThread;
        private bool isConnected = false;

        public Form1()
        {
            InitializeComponent();
            InitializeColorComboBox();
        }

        private Color GetColorFromName(string colorName)
        {
            return Color.FromName(colorName);
        }

        private string GetColorName(Color color)
        {
            return color.IsNamedColor ? color.Name : "Black";
        }

        private void InitializeColorComboBox()
        {
            cmbColor.Items.AddRange(new object[]
            {
                "Black", "Blue", "Green", "Red", "Yellow",
                "Cyan", "Magenta", "Orange", "Purple", "Pink"
            });

            cmbColor.SelectedIndex = 0;

            string colorName = cmbColor.SelectedItem.ToString();
            Color messageColor = GetColorFromName(colorName);
        }



        private void btnConnect_Click(object sender, EventArgs e)
        {
            if (isConnected)
            {
                Disconnect();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите имя пользователя!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRemoteIP.Text) ||
                !IPAddress.TryParse(txtRemoteIP.Text, out remoteIPAddr))
            {
                MessageBox.Show("Введите корректный IP адрес!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtRemotePort.Text, out remotePort) ||
                remotePort <= 0 || remotePort > 65535)
            {
                MessageBox.Show("Введите корректный удалённый порт (1-65535)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtLocalPort.Text, out localPort) ||
                localPort <= 0 || localPort > 65535)
            {
                MessageBox.Show("Введите корректный локальный порт (1-65535)!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            username = txtUsername.Text;
            userColor = GetColorFromName(cmbColor.SelectedItem?.ToString() ?? "Black");

            try
            {
                udpClient = new UdpClient(localPort);
                receiveThread = new Thread(ReceiveData);
                receiveThread.IsBackground = true;
                receiveThread.Start();

                isConnected = true;
                UpdateConnectionUI();
                AppendToChatBox("Подключено! Можете начать общение.", Color.Green);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RecconectBtn_Click(object sender, EventArgs e)
        {
            if (isConnected)
            {
                Disconnect();
            }

            btnConnect_Click(sender, e);
        }

        private void Disconnect()
        {
            isConnected = false;

            try
            {
                udpClient?.Close();
                receiveThread?.Join(1000);
            }
            catch { }

            UpdateConnectionUI();
            AppendToChatBox("Отключено от чата.", Color.Red);
        }

        private void UpdateConnectionUI()
        {
            txtUsername.Enabled = !isConnected;
            txtLocalPort.Enabled = !isConnected;
            cmbColor.Enabled = !isConnected;

            txtMessage.Enabled = isConnected;
            btnSend.Enabled = isConnected;

            btnConnect.Text = isConnected ? "Отключиться" : "Подключиться";
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            SendMessage();
        }

        private void txtMessage_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                SendMessage();
            }
        }

        private void SendMessage()
        {
            if (!isConnected || string.IsNullOrWhiteSpace(txtMessage.Text))
                return;

            string message = txtMessage.Text;
            string colorName = GetColorName(userColor);
            string formattedMessage = $"{username};{colorName};{message}";

            try
            {
                byte[] data = Encoding.Unicode.GetBytes(formattedMessage);
                IPEndPoint remoteEndPoint = new IPEndPoint(remoteIPAddr!, remotePort);

                udpClient?.Send(data, data.Length, remoteEndPoint);

                AppendToChatBox($"Вы: {message}", userColor);
                txtMessage.Clear();
            }
            catch (Exception ex)
            {
                AppendToChatBox($"Ошибка отправки: {ex.Message}", Color.Red);
            }
        }

        private void ReceiveData()
        {
            IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

            try
            {
                while (isConnected && udpClient != null)
                {
                    byte[] receivedData = udpClient.Receive(ref remoteEndPoint);
                    string message = Encoding.Unicode.GetString(receivedData);

                    ProcessReceivedMessage(message);
                }
            }
            catch (SocketException)
            {

            }
            catch (Exception ex)
            {
                if (isConnected)
                {
                    Invoke(new Action(() =>
                    {
                        AppendToChatBox($"Ошибка получения: {ex.Message}", Color.Red);
                    }));
                }
            }
        }

        private void ProcessReceivedMessage(string message)
        {
            string[] parts = message.Split(';')
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s)).ToArray();

            if (parts.Length >= 3)
            {
                string senderName = parts[0];
                string colorName = parts[1];
                string text = parts[2];

                Color messageColor = GetColorFromName(colorName);

                Invoke(new Action(() =>
                {
                    AppendToChatBox($"{senderName}: {text}", messageColor);
                }));
            }
            else
            {
                Invoke(new Action(() =>
                {
                    AppendToChatBox("Получено сообщение с неверным форматом.", Color.Gray);
                }));
            }
        }

        private void AppendToChatBox(string message, Color color)
        {
            rtbChat.SelectionStart = rtbChat.TextLength;
            rtbChat.SelectionLength = 0;
            rtbChat.SelectionColor = color;
            rtbChat.AppendText(message + Environment.NewLine);
            rtbChat.SelectionColor = rtbChat.ForeColor;
            rtbChat.ScrollToCaret();
        }

        private void btnSaveChat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbChat.Text))
            {
                MessageBox.Show("Чат пуст! Нечего сохранять.", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*",
                DefaultExt = "txt",
                FileName = $"Chat_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string extension = Path.GetExtension(saveFileDialog.FileName).ToLower();

                    if (extension == ".rtf")
                    {
                        rtbChat.SaveFile(saveFileDialog.FileName, RichTextBoxStreamType.RichText);
                    }
                    else
                    {
                        File.WriteAllText(saveFileDialog.FileName, rtbChat.Text, Encoding.UTF8);
                    }

                    MessageBox.Show($"Чат успешно сохранён в:\n{saveFileDialog.FileName}",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при сохранении файла:\n{ex.Message}",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnClearChat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(rtbChat.Text))
            {
                MessageBox.Show("Чат уже пуст!", "Информация",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите очистить историю чата?\nЭто действие нельзя отменить!",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                rtbChat.Clear();
                AppendToChatBox("История чата очищена.", Color.Gray);
            }
        }

        private void btnLoadChat_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|Rich Text Format (*.rtf)|*.rtf|All files (*.*)|*.*",
                DefaultExt = "txt"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string extension = Path.GetExtension(openFileDialog.FileName).ToLower();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }


    }
}
