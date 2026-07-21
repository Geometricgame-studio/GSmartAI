using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ai
{
    public partial class chooseModel : Form
    {
        public chooseModel()
        {
            InitializeComponent();
        }

        private void choose_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            fbd.Multiselect = false;

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                folderPath.Text = fbd.SelectedPath;
            }
        }

        private void reload_Click(object sender, EventArgs e)
        {
            load();
        }

        private void load()
        {
            modelList.Controls.Clear();

            DirectoryInfo di = new DirectoryInfo(folderPath.Text);

            FileInfo[] files = di.GetFiles();

            int i = 0;
            foreach (FileInfo file in files)
            {
                if (file.Extension != ".gguf") continue;

                Button b = new Button();

                b.Text = file.Name + " - " + (file.Length / 1000 / 1000 / 1000) + "GB";
                b.Name = file.FullName;
                b.Size = new Size(modelList.Width - 24, 60);
                b.FlatStyle = FlatStyle.Flat;
                b.Location = new Point(12, i * 65);

                if (Program.modelPath == file.FullName)
                {
                    b.Font = new Font("Microsoft JhengHei UI", 12, FontStyle.Bold);
                    b.Text = "正在使用 - " + b.Text;
                }
                else b.Font = new Font("Microsoft JhengHei UI", 12);

                b.Click += new EventHandler(choose_mod);

                modelList.Controls.Add(b);

                i++;
            }
        }

        private void chooseModel_Load(object sender, EventArgs e)
        {
            load();
        }

        private void folderPath_TextChanged(object sender, EventArgs e)
        {
            if (Directory.Exists(folderPath.Text)) load();
        }

        private void choose_mod(object sender, EventArgs e)
        {
            if (File.Exists(((Button)sender).Name))
            {
                Program.modelPath = ((Button)sender).Name;

                this.DialogResult = DialogResult.OK;
            }
            else MessageBox.Show("模型檔案不存在", "找不到模型檔", MessageBoxButtons.OK, MessageBoxIcon.Error);

            this.Close();
        }
    }
}
