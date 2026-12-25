using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Media;
using Microsoft.Win32;
using System.Security.Principal;

namespace FileSwapper
{
    static class Program
    {
        public static string Name = "File Swapper v1.0";
        public static bool IsAdministrator = new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
        public static bool IsWindowsXP = Environment.OSVersion.Version.Major == 5;
        public static bool HasTakeownPrivileges = false;

        public static List<string> ExcludedFiles = new List<string>();
        public static List<string> ExcludedFolders = new List<string>();

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            if (IsAdministrator) Functions.GetPrivileges();

            if ((Registry.GetValue("HKEY_CURRENT_USER\\Software\\File Swapper", "NoDisclaimer", 0) is int i && i == 1) ||
                new Warning().ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainWindow());
            }
        }
    }
}