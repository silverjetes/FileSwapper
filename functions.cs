using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using static FileSwapper.Imports;
using System.Windows.Forms;
using System.Security.AccessControl;
using System.Security.Principal;
using System.IO;

namespace FileSwapper
{
    class Functions
    {
        public static void GetPrivileges()
        {
            foreach (string privilege in new[] { "SeTakeOwnershipPrivilege", "SeRestorePrivilege" })
            {
                if (!OpenProcessToken(GetCurrentProcess(), TOKEN_ADJUST_PRIVILEGES | TOKEN_QUERY, out IntPtr hToken))
                    return;

                if (!LookupPrivilegeValueW(null, privilege, out LUID luid))
                {
                    CloseHandle(hToken);
                    MessageBox.Show($"Failed to find {privilege}.\nFile Swapper might have limited functionality.", Program.Name,
                        MessageBoxButtons.OK, MessageBoxIcon.Hand);

                    if (privilege == "SeTakeOwnershipPrivilege")
                        Program.HasTakeownPrivileges = false;

                    continue;
                }

                TOKEN_PRIVILEGES tp = new TOKEN_PRIVILEGES
                {
                    PrivilegeCount = 1,
                    Privileges = new LUID_AND_ATTRIBUTES
                    {
                        Luid = luid,
                        Attributes = SE_PRIVILEGE_ENABLED
                    }
                };

                if (!AdjustTokenPrivileges(hToken, false, ref tp, (uint)Marshal.SizeOf(typeof(TOKEN_PRIVILEGES)), IntPtr.Zero, out _))
                {
                    CloseHandle(hToken);
                    MessageBox.Show($"Failed to obtain {privilege}.\nFile Swapper might have limited functionality.", Program.Name,
                        MessageBoxButtons.OK, MessageBoxIcon.Hand);

                    if (privilege == "SeTakeOwnershipPrivilege")
                        Program.HasTakeownPrivileges = false;

                    continue;
                }

                if (privilege == "SeTakeOwnershipPrivilege")
                    Program.HasTakeownPrivileges = true;

                CloseHandle(hToken);
            }
        }

        public static bool TakeOwnership(string file)
        {
            try
            {
                FileInfo fi = new FileInfo(file);
                FileSecurity fs = fi.GetAccessControl();

                fs.SetOwner(WindowsIdentity.GetCurrent().User);
                fi.SetAccessControl(fs);

                fs.AddAccessRule(new FileSystemAccessRule(WindowsIdentity.GetCurrent().User, FileSystemRights.FullControl, AccessControlType.Allow));
                fi.SetAccessControl(fs);

                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool IsSystemFolder(string path)
        {
            Environment.SpecialFolder[] sysFolders =
            {
                Environment.SpecialFolder.Windows,
                Environment.SpecialFolder.ProgramFiles,
                Environment.SpecialFolder.ProgramFilesX86,
                Environment.SpecialFolder.System,
                Environment.SpecialFolder.SystemX86
            };

            foreach (Environment.SpecialFolder folder in sysFolders)
            {
                if (string.Equals(path, Environment.GetFolderPath(folder), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
