namespace ai
{
    partial class chooseModel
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
            modelList = new Panel();
            folderPath = new TextBox();
            reload = new Button();
            choose = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // modelList
            // 
            modelList.AutoScroll = true;
            modelList.Location = new Point(12, 56);
            modelList.Name = "modelList";
            modelList.Size = new Size(826, 378);
            modelList.TabIndex = 0;
            // 
            // folderPath
            // 
            folderPath.Font = new Font("Microsoft JhengHei UI", 12F);
            folderPath.Location = new Point(12, 440);
            folderPath.Name = "folderPath";
            folderPath.PlaceholderText = "輸入模型資料夾路徑...";
            folderPath.Size = new Size(731, 38);
            folderPath.TabIndex = 0;
            folderPath.Text = "C:\\GAI\\Models";
            folderPath.TextChanged += folderPath_TextChanged;
            // 
            // choose
            // 
            choose.FlatStyle = FlatStyle.System;
            choose.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            choose.Location = new Point(749, 440);
            choose.Name = "choose";
            choose.Size = new Size(89, 38);
            choose.TabIndex = 1;
            choose.Text = "選擇";
            choose.UseVisualStyleBackColor = true;
            choose.Click += choose_Click;
            // 
            // reload
            // 
            reload.FlatStyle = FlatStyle.System;
            reload.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            reload.Location = new Point(12, 6);
            reload.Name = "reload";
            reload.Size = new Size(117, 44);
            reload.TabIndex = 2;
            reload.Text = "重新載入";
            reload.UseVisualStyleBackColor = true;
            reload.Click += reload_Click;
            // 
            // button1
            // 
            button1.DialogResult = DialogResult.Cancel;
            button1.FlatStyle = FlatStyle.System;
            button1.Font = new Font("Microsoft JhengHei UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 136);
            button1.Location = new Point(721, 6);
            button1.Name = "button1";
            button1.Size = new Size(117, 44);
            button1.TabIndex = 4;
            button1.Text = "取消 (&C)";
            button1.UseVisualStyleBackColor = true;
            // 
            // chooseModel
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 490);
            Controls.Add(button1);
            Controls.Add(reload);
            Controls.Add(choose);
            Controls.Add(folderPath);
            Controls.Add(modelList);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "chooseModel";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "選擇 AI 模型";
            Load += chooseModel_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel modelList;
        private TextBox folderPath;
        private Button choose;
        private Button reload;
        private Button button1;
    }
}