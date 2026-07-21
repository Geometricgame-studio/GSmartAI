namespace ai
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            input_txt = new TextBox();
            send = new Button();
            chatContainer = new FlowLayoutPanel();
            chats = new Panel();
            settings = new PictureBox();
            modern_tooltip = new ToolTip(components);
            open_sidebar = new PictureBox();
            close_sidebar = new PictureBox();
            loadingPanel = new Panel();
            loadingText = new Label();
            loadingAniTimer = new System.Windows.Forms.Timer(components);
            modelNow = new Button();
            notifyIcon1 = new NotifyIcon(components);
            status = new Label();
            online_chat_option = new ContextMenuStrip(components);
            copyChatID = new ToolStripMenuItem();
            deleteChat = new ToolStripMenuItem();
            selectedName = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripSeparator();
            ((System.ComponentModel.ISupportInitialize)settings).BeginInit();
            ((System.ComponentModel.ISupportInitialize)open_sidebar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)close_sidebar).BeginInit();
            loadingPanel.SuspendLayout();
            online_chat_option.SuspendLayout();
            SuspendLayout();
            // 
            // input_txt
            // 
            input_txt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            input_txt.Enabled = false;
            input_txt.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            input_txt.Location = new Point(212, 480);
            input_txt.Multiline = true;
            input_txt.Name = "input_txt";
            input_txt.Size = new Size(949, 148);
            input_txt.TabIndex = 1;
            input_txt.KeyDown += input_txt_KeyDown;
            // 
            // send
            // 
            send.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            send.Enabled = false;
            send.FlatStyle = FlatStyle.System;
            send.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 136);
            send.Location = new Point(1167, 574);
            send.Name = "send";
            send.Size = new Size(55, 54);
            send.TabIndex = 2;
            send.Text = ">";
            modern_tooltip.SetToolTip(send, "送出");
            send.UseVisualStyleBackColor = true;
            send.Click += send_Click;
            // 
            // chatContainer
            // 
            chatContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chatContainer.AutoScroll = true;
            chatContainer.BackColor = Color.FromArgb(240, 242, 245);
            chatContainer.FlowDirection = FlowDirection.TopDown;
            chatContainer.Location = new Point(126, 44);
            chatContainer.Name = "chatContainer";
            chatContainer.Size = new Size(1243, 430);
            chatContainer.TabIndex = 3;
            chatContainer.WrapContents = false;
            // 
            // chats
            // 
            chats.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            chats.AutoScroll = true;
            chats.BackColor = SystemColors.Control;
            chats.Location = new Point(12, 67);
            chats.Name = "chats";
            chats.Size = new Size(91, 500);
            chats.TabIndex = 0;
            chats.Visible = false;
            // 
            // settings
            // 
            settings.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            settings.Image = (Image)resources.GetObject("settings.Image");
            settings.Location = new Point(12, 573);
            settings.Name = "settings";
            settings.Size = new Size(56, 55);
            settings.SizeMode = PictureBoxSizeMode.Zoom;
            settings.TabIndex = 0;
            settings.TabStop = false;
            modern_tooltip.SetToolTip(settings, "設定");
            settings.Click += settings_Click;
            // 
            // modern_tooltip
            // 
            modern_tooltip.AutomaticDelay = 0;
            modern_tooltip.AutoPopDelay = 0;
            modern_tooltip.BackColor = Color.Black;
            modern_tooltip.ForeColor = Color.WhiteSmoke;
            modern_tooltip.InitialDelay = 0;
            modern_tooltip.OwnerDraw = true;
            modern_tooltip.ReshowDelay = 96;
            modern_tooltip.Draw += modern_tooltip_Draw;
            modern_tooltip.Popup += modern_tooltip_Popup;
            // 
            // open_sidebar
            // 
            open_sidebar.Image = (Image)resources.GetObject("open_sidebar.Image");
            open_sidebar.Location = new Point(12, 12);
            open_sidebar.Name = "open_sidebar";
            open_sidebar.Size = new Size(56, 49);
            open_sidebar.SizeMode = PictureBoxSizeMode.Zoom;
            open_sidebar.TabIndex = 5;
            open_sidebar.TabStop = false;
            modern_tooltip.SetToolTip(open_sidebar, "開啟側邊面板");
            open_sidebar.Click += open_sidebar_Click;
            // 
            // close_sidebar
            // 
            close_sidebar.Image = (Image)resources.GetObject("close_sidebar.Image");
            close_sidebar.Location = new Point(12, 12);
            close_sidebar.Name = "close_sidebar";
            close_sidebar.Size = new Size(56, 49);
            close_sidebar.SizeMode = PictureBoxSizeMode.Zoom;
            close_sidebar.TabIndex = 6;
            close_sidebar.TabStop = false;
            modern_tooltip.SetToolTip(close_sidebar, "關閉側邊面板");
            close_sidebar.Visible = false;
            close_sidebar.Click += close_sidebar_Click;
            // 
            // loadingPanel
            // 
            loadingPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            loadingPanel.Controls.Add(loadingText);
            loadingPanel.Location = new Point(126, 46);
            loadingPanel.Name = "loadingPanel";
            loadingPanel.Size = new Size(1243, 428);
            loadingPanel.TabIndex = 0;
            loadingPanel.Visible = false;
            loadingPanel.VisibleChanged += loadingPanel_VisibleChanged;
            // 
            // loadingText
            // 
            loadingText.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            loadingText.Font = new Font("Microsoft JhengHei UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 136);
            loadingText.Location = new Point(3, 16);
            loadingText.Name = "loadingText";
            loadingText.Size = new Size(1237, 396);
            loadingText.TabIndex = 0;
            loadingText.Text = "正在載入...";
            loadingText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // loadingAniTimer
            // 
            loadingAniTimer.Enabled = true;
            loadingAniTimer.Tick += loadingAniTimer_Tick;
            // 
            // modelNow
            // 
            modelNow.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            modelNow.FlatStyle = FlatStyle.Flat;
            modelNow.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            modelNow.Location = new Point(1167, 530);
            modelNow.Name = "modelNow";
            modelNow.Size = new Size(131, 38);
            modelNow.TabIndex = 7;
            modelNow.Text = "未知";
            modelNow.UseVisualStyleBackColor = true;
            modelNow.Click += modelNow_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "GSmart AI";
            notifyIcon1.Visible = true;
            notifyIcon1.Click += notifyIcon1_Click;
            // 
            // status
            // 
            status.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            status.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            status.Location = new Point(126, 9);
            status.Name = "status";
            status.Size = new Size(1243, 32);
            status.TabIndex = 0;
            status.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // online_chat_option
            // 
            online_chat_option.ImageScalingSize = new Size(24, 24);
            online_chat_option.Items.AddRange(new ToolStripItem[] { selectedName, toolStripMenuItem1, copyChatID, deleteChat });
            online_chat_option.Name = "online_chat_option";
            online_chat_option.Size = new Size(241, 133);
            // 
            // copyChatID
            // 
            copyChatID.Name = "copyChatID";
            copyChatID.Size = new Size(240, 30);
            copyChatID.Text = "複製對話 ID (&C)";
            copyChatID.Click += copyChatID_Click;
            // 
            // deleteChat
            // 
            deleteChat.Name = "deleteChat";
            deleteChat.Size = new Size(240, 30);
            deleteChat.Text = "刪除對話 (&D)";
            deleteChat.Click += deleteChat_Click;
            // 
            // selectedName
            // 
            selectedName.Enabled = false;
            selectedName.Name = "selectedName";
            selectedName.Size = new Size(240, 30);
            selectedName.Text = "新對話";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(237, 6);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1381, 640);
            Controls.Add(status);
            Controls.Add(modelNow);
            Controls.Add(loadingPanel);
            Controls.Add(close_sidebar);
            Controls.Add(open_sidebar);
            Controls.Add(settings);
            Controls.Add(chats);
            Controls.Add(chatContainer);
            Controls.Add(send);
            Controls.Add(input_txt);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(871, 401);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GSmart";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            Resize += Form1_Resize;
            ((System.ComponentModel.ISupportInitialize)settings).EndInit();
            ((System.ComponentModel.ISupportInitialize)open_sidebar).EndInit();
            ((System.ComponentModel.ISupportInitialize)close_sidebar).EndInit();
            loadingPanel.ResumeLayout(false);
            online_chat_option.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox input_txt;
        private Button send;
        private FlowLayoutPanel chatContainer;
        private Panel chats;
        private PictureBox settings;
        private ToolTip modern_tooltip;
        private PictureBox open_sidebar;
        private PictureBox close_sidebar;
        private Panel loadingPanel;
        private Label loadingText;
        private System.Windows.Forms.Timer loadingAniTimer;
        private Button modelNow;
        private NotifyIcon notifyIcon1;
        private Label status;
        private ContextMenuStrip online_chat_option;
        private ToolStripMenuItem copyChatID;
        private ToolStripMenuItem deleteChat;
        private ToolStripMenuItem selectedName;
        private ToolStripSeparator toolStripMenuItem1;
    }
}
