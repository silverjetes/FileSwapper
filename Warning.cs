using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Media;
using Microsoft.Win32;

namespace FileSwapper
{
    public partial class Warning : Form
    {
        public Warning()
        {
            InitializeComponent();
            SystemSounds.Exclamation.Play();

            this.Font = SystemFonts.MessageBoxFont;
            this.Icon = SystemIcons.Warning;

            icon.Image = SystemIcons.Warning.ToBitmap();
            warningTitle.Font = new Font(this.Font, FontStyle.Bold);
            warningOKToProceed.Font = new Font(this.Font, FontStyle.Bold);
        }

        private void ok_Click(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                Registry.SetValue("HKEY_CURRENT_USER\\Software\\File Swapper", "NoDisclaimer", 1, RegistryValueKind.DWord);

            this.DialogResult = DialogResult.OK;
            Close();
        }
    }
}
