using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MulticastReceiver
{
    public enum MessageType
    {
        News,
        Educational,
        Entertainment,
        Advertising,
        Urgent
    }

    public partial class Form1 : Form
    {
        private UdpClient receiver;
        private HashSet<MessageType> subscribedTypes = new();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnClearTxt_Click(object sender, EventArgs e)
        {
            rtxtInbox.Clear();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                const string multicastIPstr = "229.0.0.222";
                IPAddress multicastIP = IPAddress.Parse(multicastIPstr);
                const int port = 9950;

                receiver = new UdpClient();

                receiver.Client.SetSocketOption(
                    SocketOptionLevel.Socket,
                    SocketOptionName.ReuseAddress,
                    true);

                receiver.Client.Bind(
                    new IPEndPoint(IPAddress.Any, port));

                receiver.JoinMulticastGroup(multicastIP);

                IPEndPoint remoteEP = new IPEndPoint(IPAddress.Any, 0);

                while (true)
                {
                    UdpReceiveResult result = await receiver.ReceiveAsync();

                    string message = Encoding.UTF8.GetString(result.Buffer);

                    int endBracket = message.IndexOf(']');

                    if (message.StartsWith("[") && endBracket != -1)
                    {
                        string typeString = message.Substring(1, endBracket - 1);

                        if (Enum.TryParse(typeString, out MessageType type))
                        {
                            string actualMessage = message.Substring(endBracket + 2);

                            if (type == MessageType.Urgent ||
                                subscribedTypes.Contains(type))
                            {
                                switch (type)
                                {
                                    case MessageType.News:
                                        rtxtInbox.SelectionColor = Color.Gold;
                                        break;

                                    case MessageType.Educational:
                                        rtxtInbox.SelectionColor = Color.Green;
                                        break;

                                    case MessageType.Entertainment:
                                        rtxtInbox.SelectionColor = Color.Orange;
                                        break;

                                    case MessageType.Advertising:
                                        rtxtInbox.SelectionColor = Color.Blue;
                                        break;

                                    case MessageType.Urgent:
                                        rtxtInbox.SelectionColor = Color.Red;
                                        break;
                                }

                                rtxtInbox.AppendText($"[{type}]: {actualMessage}\n");

                                rtxtInbox.SelectionColor = rtxtInbox.ForeColor;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            receiver?.Close();
        }

        private void btnSubmitTypes_Click(object sender, EventArgs e)
        {
            subscribedTypes.Clear();

            if (cbNews.Checked)
                subscribedTypes.Add(MessageType.News);

            if (cbEducational.Checked)
                subscribedTypes.Add(MessageType.Educational);

            if (cbEntertainment.Checked)
                subscribedTypes.Add(MessageType.Entertainment);

            if (cbAdvertising.Checked)
                subscribedTypes.Add(MessageType.Advertising);
        }
    }
}
