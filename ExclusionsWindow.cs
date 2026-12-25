using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FileSwapper
{
    public partial class ExclusionsWindow : Form
    {
        public ExclusionsWindow()
        {
            InitializeComponent();

            this.Font = SystemFonts.MessageBoxFont;

            foreach (string file in Program.ExcludedFiles)
                files.Items.Add(file);

            foreach (string folder in Program.ExcludedFolders)
                folders.Items.Add(folder);
        }

        private void selectFiles_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK) return;
            files.Items.Add(openFileDialog1.FileName);
        }

        private void removeFile_Click(object sender, EventArgs e)
        {
            files.Items.Remove(files.SelectedItem);
        }

        private void selectFolders_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK) return;
            folders.Items.Add(folderBrowserDialog1.SelectedPath);
        }

        private void removeFolder_Click(object sender, EventArgs e)
        {
            folders.Items.Remove(folders.SelectedItem);
        }

        private void clearFiles_Click(object sender, EventArgs e)
        {
            files.Items.Clear();
        }

        private void clearFolders_Click(object sender, EventArgs e)
        {
            folders.Items.Clear();
        }

        private void ok_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ExclusionsWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            Program.ExcludedFiles.Clear();
            Program.ExcludedFolders.Clear();

            foreach (var item in files.Items)
            {
                if (item is string itemStr)
                    Program.ExcludedFiles.Add(itemStr);
            }

            foreach (var item in folders.Items)
            {
                if (item is string itemStr)
                    Program.ExcludedFolders.Add(itemStr);
            }
        }
    }
}
