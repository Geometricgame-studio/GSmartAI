using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ai
{
    public partial class setting : Form
    {
        public setting(Form1 parent)
        {
            InitializeComponent();

            this.Owner = parent;
        }

        private void startServer_Click(object sender, EventArgs e)
        {
            if (this.Owner is Form1 parent)
            {
                parent.startServer();
                this.Close();
            }
        }

        private void close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void setting_Load(object sender, EventArgs e)
        {
            if (this.Owner is Form1 parent)
            {
                if (parent.isServerStarted)
                {
                    startServer.Enabled = false;

                    string hostName = Dns.GetHostName();
                    IPHostEntry hostEntry = Dns.GetHostEntry(hostName);
                    var ipAddress = hostEntry.AddressList.FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);

                    serverDetails.Text = "區域網路伺服器已啟動在: " + ipAddress + ":80";
                }
            }
        }

        private void reloadHTML_Click(object sender, EventArgs e)
        {
            if (this.Owner is Form1 parent)
            {
                try
                {
                    parent.htmlPage = File.ReadAllText(@"C:\GAI\server\index.html");
                }
                catch (Exception) { }
            }
        }

        private void hide_Click(object sender, EventArgs e)
        {
            if (this.Owner is Form1 parent)
            {
                parent.hideWindow();

                this.Close();
            }
        }
    }
}
