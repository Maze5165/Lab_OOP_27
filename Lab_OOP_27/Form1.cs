using System;
using System.IO;
using System.Reflection.Emit;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab_OOP_27
{
    public partial class Form1 : Form
    {
        string currentPath = "";

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            comboBox1.SelectedIndexChanged += ComboBox1_SelectedIndexChanged;
            listBox1.DoubleClick += ListBox1_DoubleClick;
            listBox1.SelectedIndexChanged += ListBox1_SelectedIndexChanged;
            listBox2.SelectedIndexChanged += ListBox2_SelectedIndexChanged;
            button1.Click += Button1_Click;
            textBox1.TextChanged += Filters_TextChanged;
            textBox2.TextChanged += Filters_TextChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                comboBox1.Items.Add(drive.Name);
            }
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DriveInfo drive = new DriveInfo(comboBox1.SelectedItem.ToString());
            if (drive.IsReady)
            {
                currentPath = drive.RootDirectory.FullName;
                label1.Text = $"Тип: {drive.DriveType}\nЗагальний розмір: {drive.TotalSize}\nВільний простір: {drive.TotalFreeSpace}\nМітка: {drive.VolumeLabel}";
                LoadDirectoriesAndFiles();
            }
        }

        private void LoadDirectoriesAndFiles()
        {
            try
            {
                listBox1.Items.Clear();
                listBox2.Items.Clear();

                string dirFilter = string.IsNullOrWhiteSpace(textBox1.Text) ? "*" : textBox1.Text;
                string fileFilter = string.IsNullOrWhiteSpace(textBox2.Text) ? "*.*" : textBox2.Text;

                DirectoryInfo dirInfo = new DirectoryInfo(currentPath);

                foreach (var dir in dirInfo.GetDirectories(dirFilter))
                {
                    listBox1.Items.Add(dir.Name);
                }

                foreach (var file in dirInfo.GetFiles(fileFilter))
                {
                    listBox2.Items.Add(file.Name);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ListBox1_DoubleClick(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                currentPath = Path.Combine(currentPath, listBox1.SelectedItem.ToString());
                LoadDirectoriesAndFiles();
            }
        }

        private void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                try
                {
                    DirectoryInfo dir = new DirectoryInfo(Path.Combine(currentPath, listBox1.SelectedItem.ToString()));
                    label1.Text = $"Папка: {dir.Name}\nСтворено: {dir.CreationTime}\nОстанній доступ: {dir.LastAccessTime}\nПовний шлях: {dir.FullName}";
                }
                catch { }
            }
        }

        private void ListBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem != null)
            {
                try
                {
                    FileInfo file = new FileInfo(Path.Combine(currentPath, listBox2.SelectedItem.ToString()));
                    label1.Text = $"Файл: {file.Name}\nРозмір: {file.Length} байт\nСтворено: {file.CreationTime}\nРозширення: {file.Extension}";
                }
                catch { }
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                DirectoryInfo dirInfo = new DirectoryInfo(currentPath);
                if (dirInfo.Parent != null)
                {
                    currentPath = dirInfo.Parent.FullName;
                    LoadDirectoriesAndFiles();
                }
            }
            catch { }
        }

        private void Filters_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(currentPath))
            {
                LoadDirectoriesAndFiles();
            }
        }
    }
}