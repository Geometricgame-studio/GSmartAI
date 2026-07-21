using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ai
{
    public partial class ChatBubble : UserControl, IMessageFilter
    {
        public ChatBubble()
        {
            InitializeComponent();

            System.Windows.Forms.Application.AddMessageFilter(this);

            this.Disposed += (s, e) => System.Windows.Forms.Application.RemoveMessageFilter(this);
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private const int WM_MOUSEWHEEL = 0x020A;

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_MOUSEWHEEL && m.HWnd == msg.Handle)
            {
                if (this.Parent != null)
                {
                    SendMessage(this.Parent.Handle, m.Msg, (int)m.WParam, (int)m.LParam);
                    return true;
                }
            }
            return false;
        }

        string lastLoadingText = "";
        bool isUserMessage = false;
        public void SetMessage(string text, bool isUser, int containerWidth)
        {
            if (text.StartsWith("<LOADING>...<LOADING>"))
            {
                timer1.Start();

                loading_icon.Visible = true;
                loading_text.Visible = true;

                if (lastLoadingText != text.Replace("<LOADING>...<LOADING>", "")) time = 0;

                lastLoadingText = text.Replace("<LOADING>...<LOADING>", "");

                loading_text.Text = text.Replace("<LOADING>...<LOADING>", "");
                msg.Visible = false;

                this.Size = new Size(loading_icon.Width + 10 + loading_text.Width, Math.Max(55, loading_text.Height));

                return;
            }

            timer1.Stop();

            loading_icon.Visible = false;
            loading_text.Visible = false;
            msg.Visible = true;

            this.Width = containerWidth;

            msg.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            int maxWidth = (int)(this.Width * 0.8);

            msg.RightMargin = maxWidth - 15;

            using (Graphics g = msg.CreateGraphics())
            {
                string[] lines = text.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

                int maxLineWidth = 0;
                foreach (string line in lines)
                {
                    Size lineSize = TextRenderer.MeasureText(g, line, msg.Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.Default);
                    if (lineSize.Width > maxLineWidth)
                    {
                        maxLineWidth = lineSize.Width;
                    }
                }

                int paddingWidth = 10;

                if (maxLineWidth + paddingWidth < maxWidth)
                {
                    msg.Width = maxLineWidth + paddingWidth;
                }
                else
                {
                    msg.Width = maxWidth;
                }
            }

            msg.Text = text;

            isUserMessage = isUser;

            if (isUser)
            {
                msg.BackColor = Color.FromArgb(144, 238, 144);
                msg.ForeColor = Color.Black;

                msg.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                msg.Location = new Point(this.Width - msg.Width - 20, 15);
            }
            else
            {
                msg.BackColor = Color.White;
                msg.ForeColor = Color.Black;

                msg.Location = new Point(10, 15);
            }

            this.Height = msg.Height + 15;
        }

        public void UpdateLayout(int newContainerWidth)
        {
            this.Width = newContainerWidth;

            if (isUserMessage)
            {
                if (msg.Right > this.Width - 10)
                {
                    msg.Left = this.Width - msg.Width - 20;
                }
            }
        }

        int time = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            time++;

            if (time < 15) loading_text.Text = lastLoadingText.Replace("<LOADING>...<LOADING>", "") + " (" + time + "秒)";
            else loading_text.Text = lastLoadingText.Replace("<LOADING>...<LOADING>", "") + " (" + time + "秒，回覆時間較久，請耐心等候...)";

            this.Size = new Size(loading_icon.Width + 10 + loading_text.Width, Math.Max(55, loading_text.Height));
        }

        private void msg_ContentsResized(object sender, ContentsResizedEventArgs e)
        {
            RichTextBox rtb = (RichTextBox)sender;

            int paddingWidth = 20;
            int paddingHeight = 10;
            int maxWidth = (int)(this.Width * 0.8);
            
            int targetWidth = e.NewRectangle.Width + paddingWidth;

            rtb.Width = Math.Min(targetWidth, maxWidth);
            rtb.Height = e.NewRectangle.Height + paddingHeight;
        }
    }
}
