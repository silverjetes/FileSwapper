using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace FileSwapper
{
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();

            this.Text = Program.Name;
            this.Font = SystemFonts.MessageBoxFont;
            this.Icon = SystemIcons.Application;

            if (!Program.IsAdministrator || Program.IsWindowsXP || !Program.HasTakeownPrivileges)
            {
                takeown.Checked = false;
                takeown.Enabled = false;
            }
        }

        private void recursiveHelp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Does file processing in all subfolders of the specified folder. Might take a while to process folders with a huge count of items.",
                recursive.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void takeownHelp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string addition = "";

            if (!Program.HasTakeownPrivileges)
                addition = "(*Failed to get SeTakeOwnershipPrivilege; this option is not available)\n\n";
            if (!Program.IsAdministrator)
                addition = "(*You need to relaunch File Swapper with Administrator permissions for this option to be available)\n\n";
            if (Program.IsWindowsXP)
                addition = "(*You're on Windows XP, so this option has no effect)\n\n";

            MessageBox.Show($"{addition}Take ownership of the files being processed to increase the chance of the renaming being succesful. Requires Administrator permissions.", takeown.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void matchingExtHelp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show("Only swap files that share the same extension.", filterByExt.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void select_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK) return;
            directory.Text = folderBrowserDialog1.SelectedPath;
        }

        private void start_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(directory.Text))
            {
                MessageBox.Show("Please select a folder first!", Program.Name, MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }

            if (!Directory.Exists(directory.Text))
            {
                MessageBox.Show("The specified folder does not exist!", Program.Name, MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }

            if (Program.ExcludedFolders.Contains(directory.Text))
            {
                if (MessageBox.Show(
                    $"The specified folder is in your exclusions list!\nWould you like to remove {directory.Text} from exclusions and start anyway?",
                    Program.Name, MessageBoxButtons.OKCancel, MessageBoxIcon.Hand) != DialogResult.OK) return;

                Program.ExcludedFolders.Remove(directory.Text);
            }

            bool isSystemFolder = Functions.IsSystemFolder(directory.Text);
            bool isDriveRoot = new DirectoryInfo(directory.Text).Parent == null;

            bool isRestricted = isSystemFolder || isDriveRoot;

            if (isRestricted && !Program.IsAdministrator && !Program.IsWindowsXP)
            {
                MessageBox.Show("This is a system folder. You need Administrator permissions in order to process it.",
                    Program.Name, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"All file names in {directory.Text} will be swapped. Continue?" +
                (isSystemFolder ?
                "\n\nWARNING: THIS IS A SYSTEM FOLDER, AND CONTINUING MIGHT MAKE YOUR OPERATING SYSTEM UNSTABLE!!! CONTINUE AT YOUR OWN RISK." : "") +
                (isDriveRoot ?
                "\n\nWARNING: THIS IS A DRIVE ROOT, AND CONTINUING MIGHT CORRUPT THE WHOLE DRIVE AND MAKE YOUR OPERATING SYSTEM UNSTABLE!!! CONTINUE AT YOUR OWN RISK." : ""),

                Program.Name, MessageBoxButtons.YesNo, isRestricted ? MessageBoxIcon.Warning : MessageBoxIcon.Question,
                isRestricted ? MessageBoxDefaultButton.Button2 : MessageBoxDefaultButton.Button1) != DialogResult.Yes) return;

            foreach (Control c in this.Controls)
                c.Enabled = false;
            this.FormClosing += MainWindow_FormClosing;

            Engine engine = new Engine(recursive.Checked, filterByExt.Checked, takeown.Checked, showLogs.Checked ? new LogWindow() : null);

            engine.Begin(directory.Text);

            this.FormClosing -= MainWindow_FormClosing;
            foreach (Control c in this.Controls)
                c.Enabled = true;
        }

        private void MainWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            MessageBox.Show("You cannot exit File Swapper during active file procesing.", Program.Name,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void exclusions_Click(object sender, EventArgs e)
        {
            new ExclusionsWindow().ShowDialog();
        }
    }
}
