namespace ai
{
    partial class setting
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            reloadHTML = new Button();
            startServer = new Button();
            serverDetails = new Label();
            close = new Button();
            groupBox2 = new GroupBox();
            hide = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(reloadHTML);
            groupBox1.Controls.Add(startServer);
            groupBox1.Controls.Add(serverDetails);
            groupBox1.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 152);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "伺服器設定";
            // 
            // reloadHTML
            // 
            reloadHTML.FlatStyle = FlatStyle.System;
            reloadHTML.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            reloadHTML.Location = new Point(179, 37);
            reloadHTML.Name = "reloadHTML";
            reloadHTML.Size = new Size(167, 50);
            reloadHTML.TabIndex = 2;
            reloadHTML.Text = "重新讀取 HTML";
            reloadHTML.UseVisualStyleBackColor = true;
            reloadHTML.Click += reloadHTML_Click;
            // 
            // startServer
            // 
            startServer.FlatStyle = FlatStyle.System;
            startServer.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            startServer.Location = new Point(6, 37);
            startServer.Name = "startServer";
            startServer.Size = new Size(167, 50);
            startServer.TabIndex = 1;
            startServer.Text = "啟動伺服器";
            startServer.UseVisualStyleBackColor = true;
            startServer.Click += startServer_Click;
            // 
            // serverDetails
            // 
            serverDetails.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            serverDetails.Location = new Point(6, 116);
            serverDetails.Name = "serverDetails";
            serverDetails.Size = new Size(764, 24);
            serverDetails.TabIndex = 0;
            serverDetails.Text = "啟動一個區域網路伺服器以使用 GSmart ONLINE API";
            // 
            // close
            // 
            close.FlatStyle = FlatStyle.System;
            close.Location = new Point(678, 372);
            close.Name = "close";
            close.Size = new Size(110, 49);
            close.TabIndex = 1;
            close.Text = "完成";
            close.UseVisualStyleBackColor = true;
            close.Click += close_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(hide);
            groupBox2.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            groupBox2.Location = new Point(12, 170);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(776, 101);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "視窗設定";
            // 
            // hide
            // 
            hide.FlatStyle = FlatStyle.System;
            hide.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            hide.Location = new Point(6, 37);
            hide.Name = "hide";
            hide.Size = new Size(250, 50);
            hide.TabIndex = 3;
            hide.Text = "隱藏至 System Tray";
            hide.UseVisualStyleBackColor = true;
            hide.Click += hide_Click;
            // 
            // setting
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 433);
            Controls.Add(groupBox2);
            Controls.Add(close);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "setting";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "設定";
            Load += setting_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label serverDetails;
        private Button startServer;
        private Button close;
        private Button reloadHTML;
        private GroupBox groupBox2;
        private Button hide;
    }
}