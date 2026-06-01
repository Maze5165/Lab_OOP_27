using System;
using System.IO;
using System.Windows.Forms;

namespace Lab_OOP_27
{
    public partial class Form1 : Form
    {
        private string currentPath = "";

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
            DriveInfo[] systemDrives = DriveInfo.GetDrives();
            for (int i = 0; i < systemDrives.Length; i++)
            {
                comboBox1.Items.Add(systemDrives[i].Name);
            }
        }

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DriveInfo selectedDrive = new DriveInfo(comboBox1.SelectedItem.ToString());
            if (selectedDrive.IsReady)
            {
                currentPath = selectedDrive.RootDirectory.FullName;

                label1.Text = string.Format("Тип: {0}\nУсього місця: {1}\nВільно: {2}\nНазва: {3}",
                    selectedDrive.DriveType, selectedDrive.TotalSize, selectedDrive.TotalFreeSpace, selectedDrive.VolumeLabel);

                LoadDirectoriesAndFiles();
            }
        }

        private void LoadDirectoriesAndFiles()
        {
            try
            {
                listBox1.Items.Clear();
                listBox2.Items.Clear();

                string fFolder = "*";
                if (textBox1.Text.Length > 0)
                {
                    fFolder = textBox1.Text;
                }

                string fFile = "*.*";
                if (textBox2.Text.Length > 0)
                {
                    fFile = textBox2.Text;
                }

                string[] dirs = Directory.GetDirectories(currentPath, fFolder);
                for (int i = 0; i < dirs.Length; i++)
                {
                    listBox1.Items.Add(Path.GetFileName(dirs[i]));
                }

                string[] files = Directory.GetFiles(currentPath, fFile);
                for (int j = 0; j < files.Length; j++)
                {
                    listBox2.Items.Add(Path.GetFileName(files[j]));
                }

                label2.Text = string.Format("Знайдено папок: {0} | Знайдено файлів: {1}", dirs.Length, files.Length);
            }
            catch
            {
                label1.Text = "Помилка доступу до каталогу.";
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
                    string targetPath = Path.Combine(currentPath, listBox1.SelectedItem.ToString());
                    DirectoryInfo dInfo = new DirectoryInfo(targetPath);
                    label1.Text = string.Format("Каталог: {0}\nСтворено: {1}\nДоступ: {2}\nШлях: {3}",
                        dInfo.Name, dInfo.CreationTime, dInfo.LastAccessTime, dInfo.FullName);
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
                    string targetPath = Path.Combine(currentPath, listBox2.SelectedItem.ToString());
                    FileInfo fInfo = new FileInfo(targetPath);
                    label1.Text = string.Format("Файл: {0}\nВага: {1} b\nСтворено: {2}\nТип: {3}",
                        fInfo.Name, fInfo.Length, fInfo.CreationTime, fInfo.Extension);
                }
                catch { }
            }
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                string parent = Path.GetDirectoryName(currentPath);
                if (!string.IsNullOrEmpty(parent))
                {
                    currentPath = parent;
                    LoadDirectoriesAndFiles();
                }
            }
            catch { }
        }

        private void Filters_TextChanged(object sender, EventArgs e)
        {
            if (currentPath != "")
            {
                LoadDirectoriesAndFiles();
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}