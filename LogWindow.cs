using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace FileSwapper
{
    public enum LogWarningLevel
    {
        Info,
        Warning,
        Error
    };

    public partial class LogWindow : Form
    {
        public LogWindow()
        {
            InitializeComponent();

            Rectangle work = Screen.PrimaryScreen.WorkingArea;

            this.Text = $"Processing... - {Program.Name}";
            this.Font = SystemFonts.MessageBoxFont;
            this.Location = new Point(work.Left + 25, work.Top + 25);
        }

        private void trackBar1_ValueChanged(object sender, EventArgs e)
        {
            this.Opacity = (double)trackBar1.Value / 10.0;
        }

        public void Report(string msg, LogWarningLevel level)
        {
            string levelStr = "";

            if (level == LogWarningLevel.Info)
                levelStr = "[INFO]";
            else if (level == LogWarningLevel.Warning)
                levelStr = "[WARN]";
            else if (level == LogWarningLevel.Error)
                levelStr = "[ERROR]";

            StringBuilder sb = new StringBuilder(richTextBox1.Text);
            sb.AppendLine($"{DateTime.Now} {levelStr} {msg}");
            richTextBox1.Text = sb.ToString();

            richTextBox1.SelectionStart = richTextBox1.TextLength;
            richTextBox1.ScrollToCaret();

            Application.DoEvents();
        }

        public void AllowClose()
        {
            this.FormClosing -= LogWindow_FormClosing;
        }

        private void LogWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
        }

        private void save_Click(object sender, EventArgs e)
        {
            DateTime time = DateTime.Now;
            File.WriteAllText($"{time.Hour}-{time.Minute}-{time.Second}_{time.Day}-{time.Month}-{time.Year}.log", richTextBox1.Text);
        }
    }
}
