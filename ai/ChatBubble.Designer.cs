namespace ai
{
    partial class ChatBubble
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChatBubble));
            loading_icon = new PictureBox();
            loading_text = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            msg = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)loading_icon).BeginInit();
            SuspendLayout();
            // 
            // loading_icon
            // 
            loading_icon.Image = (Image)resources.GetObject("loading_icon.Image");
            loading_icon.Location = new Point(0, 0);
            loading_icon.Name = "loading_icon";
            loading_icon.Size = new Size(61, 54);
            loading_icon.SizeMode = PictureBoxSizeMode.Zoom;
            loading_icon.TabIndex = 1;
            loading_icon.TabStop = false;
            // 
            // loading_text
            // 
            loading_text.AutoSize = true;
            loading_text.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            loading_text.Location = new Point(67, 12);
            loading_text.Name = "loading_text";
            loading_text.Size = new Size(218, 30);
            loading_text.TabIndex = 2;
            loading_text.Text = "GSmart 正在思考...";
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // msg
            // 
            msg.BorderStyle = BorderStyle.None;
            msg.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 136);
            msg.Location = new Point(0, 0);
            msg.Name = "msg";
            msg.ReadOnly = true;
            msg.ScrollBars = RichTextBoxScrollBars.None;
            msg.Size = new Size(192, 42);
            msg.TabIndex = 3;
            msg.TabStop = false;
            msg.Text = "";
            msg.WordWrap = false;
            msg.ContentsResized += msg_ContentsResized;
            // 
            // ChatBubble
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(msg);
            Controls.Add(loading_icon);
            Controls.Add(loading_text);
            Name = "ChatBubble";
            Size = new Size(297, 53);
            ((System.ComponentModel.ISupportInitialize)loading_icon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox loading_icon;
        private Label loading_text;
        private System.Windows.Forms.Timer timer1;
        private RichTextBox msg;
    }
}
