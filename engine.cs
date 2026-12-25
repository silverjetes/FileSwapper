using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using static FileSwapper.Imports;
using System.Security.AccessControl;
using System.Security.Principal;

namespace FileSwapper
{
    class Engine
    {
        public bool InProgress = false;

        public bool Recursive = false;
        public bool FilterExt = false;
        public bool TakeOwn = false;
        public LogWindow Logs = null;

        private bool Cancelled = false;

        public Engine(bool recursive, bool filterExt, bool takeown, LogWindow logWindow)
        {
            Recursive = recursive;
            FilterExt = filterExt;
            TakeOwn = takeown;
            Logs = logWindow;
        }

        public void Begin(string startingDir)
        {
            Logs?.Show();
            InProgress = true;

            this.Enumerate($"{startingDir}\\");

            InProgress = false;
            Cancelled = false;
            Logs?.Report(Cancelled ? "Cancelled" : "Finished", LogWarningLevel.Info);
            Logs?.AllowClose();
        }

        public void Cancel()
        {
            Cancelled = true;
        }

        public void Enumerate(string dir)
        {
            var found = new Dictionary<string, List<string>> { };

            IntPtr hFile = FindFirstFileW($"{dir}*.*", out WIN32_FIND_DATAW findData);
            if (hFile == INVALID_HANDLE_VALUE) return;

            Logs?.Report($"Beginning enumeration for {dir}", LogWarningLevel.Info);

            do
            {
                if (string.Equals(findData.cFileName, ".") ||
                    string.Equals(findData.cFileName, "..") ||
                    (findData.dwFileAttributes & FILE_ATTRIBUTE_REPARSE_POINT) != 0) continue;

                string fileName = $"{dir}{findData.cFileName}";

                if (Program.ExcludedFiles.Contains(fileName) || Program.ExcludedFolders.Contains(fileName))
                {
                    Logs?.Report($"{fileName} is excluded, skipping...", LogWarningLevel.Info);
                    continue;
                }

                if ((findData.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) != 0)
                {
                    if (Recursive) this.Enumerate($"{fileName}\\");
                }
                else
                {
                    string key = FilterExt ? Path.GetExtension(fileName) : "*";
                    
                    if (!found.TryGetValue(key, out var names))
                    {
                        names = new List<string>();
                        found[key] = names;
                    }
                    names.Add(fileName);
                }
            } while (FindNextFileW(hFile, out findData));

            FindClose(hFile);

            Logs?.Report($"Finished enumeration for {dir} ({found.Values.Sum(list => list.Count)} entries found), beginning processing", LogWarningLevel.Info);
            Process(found);

            Logs?.Report($"Finished processing for {dir}", LogWarningLevel.Info);
        }

        public void Process(Dictionary<string, List<string>> found)
        {
            if (Cancelled) return;

            Random r = new Random();

            foreach (string ext in found.Keys)
            {
                if (found[ext].Count < 2)
                {
                    Logs?.Report($"The directory {Path.GetDirectoryName(found[ext][0])} has less than 2 \"{ext}\" files, skipping", LogWarningLevel.Info);
                    continue;
                }

                for (int i = 0; i < found[ext].Count - 1; i++)
                {
                    string file1 = found[ext][r.Next(found[ext].Count)];
                    string file2;

                    do
                    {
                        file2 = found[ext][r.Next(found[ext].Count)];
                    } while (string.Equals(file1, file2));

                    if (TakeOwn)
                    {
                        foreach (string file in new[] { file1, file2 })
                        {
                            if (!Functions.TakeOwnership(file))
                                Logs?.Report($"Failed to take ownership of {file}; swapping is very likely to fail", LogWarningLevel.Warning);
                        }
                    }

                    try
                    {
                        string temp1 = $"{Path.GetDirectoryName(file1)}\\{Path.GetRandomFileName()}";
                        File.Move(file1, temp1);

                        File.Move(file2, file1);
                        File.Move(temp1, file2);
                    }
                    catch (Exception ex)
                    {
                        Logs?.Report($"Failed to swap {file1} and {file2}: {ex.Message}", LogWarningLevel.Error);
                    }
                }

                Logs?.Update();
            }
        }
    }
}
