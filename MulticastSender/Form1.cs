using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MulticastSender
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
        private MessageType selectedType;
        public Form1()
        {
            InitializeComponent();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                using UdpClient senderClient = new UdpClient();

                const string multicastIPstr = "229.0.0.222";
                const int port = 9950;

                IPAddress multicastIP = IPAddress.Parse(multicastIPstr);
                IPEndPoint groupEP = new IPEndPoint(multicastIP, port);

                string type = cmbTypes.SelectedItem!.ToString()!;

                string fullMessage = $"[{type}] {txtMessage.Text}";

                byte[] data = Encoding.UTF8.GetBytes(fullMessage);

                rtxtMessagePool.AppendText(fullMessage + "\n");

                await senderClient.SendAsync(data, groupEP);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
