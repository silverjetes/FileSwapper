
namespace FileSwapper
{
    partial class ExclusionsWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.files = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.folders = new System.Windows.Forms.ListBox();
            this.selectFiles = new System.Windows.Forms.Button();
            this.selectFolders = new System.Windows.Forms.Button();
            this.ok = new System.Windows.Forms.Button();
            this.removeFile = new System.Windows.Forms.Button();
            this.removeFolder = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.clearFiles = new System.Windows.Forms.Button();
            this.clearFolders = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(314, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select files and folders that you don\'t want to be processed.\r\nDuring processing," +
    " these items will be skipped and left completely\r\nuntouched.";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 74);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Excluded files:";
            // 
            // files
            // 
            this.files.FormattingEnabled = true;
            this.files.Location = new System.Drawing.Point(15, 93);
            this.files.Name = "files";
            this.files.Size = new System.Drawing.Size(236, 82);
            this.files.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 181);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 13);
            this.label3.TabIndex = 3;
            this.label3.Text = "Excluded folders:";
            // 
            // folders
            // 
            this.folders.FormattingEnabled = true;
            this.folders.Location = new System.Drawing.Point(15, 200);
            this.folders.Name = "folders";
            this.folders.Size = new System.Drawing.Size(236, 82);
            this.folders.TabIndex = 4;
            // 
            // selectFiles
            // 
            this.selectFiles.Location = new System.Drawing.Point(257, 93);
            this.selectFiles.Name = "selectFiles";
            this.selectFiles.Size = new System.Drawing.Size(69, 23);
            this.selectFiles.TabIndex = 5;
            this.selectFiles.Text = "Select...";
            this.selectFiles.UseVisualStyleBackColor = true;
            this.selectFiles.Click += new System.EventHandler(this.selectFiles_Click);
            // 
            // selectFolders
            // 
            this.selectFolders.Location = new System.Drawing.Point(257, 200);
            this.selectFolders.Name = "selectFolders";
            this.selectFolders.Size = new System.Drawing.Size(69, 23);
            this.selectFolders.TabIndex = 6;
            this.selectFolders.Text = "Select...";
            this.selectFolders.UseVisualStyleBackColor = true;
            this.selectFolders.Click += new System.EventHandler(this.selectFolders_Click);
            // 
            // ok
            // 
            this.ok.Location = new System.Drawing.Point(15, 295);
            this.ok.Margin = new System.Windows.Forms.Padding(10);
            this.ok.Name = "ok";
            this.ok.Size = new System.Drawing.Size(317, 23);
            this.ok.TabIndex = 7;
            this.ok.Text = "OK";
            this.ok.UseVisualStyleBackColor = true;
            this.ok.Click += new System.EventHandler(this.ok_Click);
            // 
            // removeFile
            // 
            this.removeFile.Location = new System.Drawing.Point(257, 122);
            this.removeFile.Name = "removeFile";
            this.removeFile.Size = new System.Drawing.Size(69, 23);
            this.removeFile.TabIndex = 8;
            this.removeFile.Text = "Remove";
            this.removeFile.UseVisualStyleBackColor = true;
            this.removeFile.Click += new System.EventHandler(this.removeFile_Click);
            // 
            // removeFolder
            // 
            this.removeFolder.Location = new System.Drawing.Point(257, 229);
            this.removeFolder.Name = "removeFolder";
            this.removeFolder.Size = new System.Drawing.Size(69, 23);
            this.removeFolder.TabIndex = 9;
            this.removeFolder.Text = "Remove";
            this.removeFolder.UseVisualStyleBackColor = true;
            this.removeFolder.Click += new System.EventHandler(this.removeFolder_Click);
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.Description = "Select the folder you want to exclude.";
            // 
            // clearFiles
            // 
            this.clearFiles.Location = new System.Drawing.Point(257, 151);
            this.clearFiles.Name = "clearFiles";
            this.clearFiles.Size = new System.Drawing.Size(69, 23);
            this.clearFiles.TabIndex = 10;
            this.clearFiles.Text = "Clear";
            this.clearFiles.UseVisualStyleBackColor = true;
            this.clearFiles.Click += new System.EventHandler(this.clearFiles_Click);
            // 
            // clearFolders
            // 
            this.clearFolders.Location = new System.Drawing.Point(257, 258);
            this.clearFolders.Name = "clearFolders";
            this.clearFolders.Size = new System.Drawing.Size(69, 23);
            this.clearFolders.TabIndex = 11;
            this.clearFolders.Text = "Clear";
            this.clearFolders.UseVisualStyleBackColor = true;
            this.clearFolders.Click += new System.EventHandler(this.clearFolders_Click);
            // 
            // ExclusionsWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(344, 355);
            this.Controls.Add(this.clearFolders);
            this.Controls.Add(this.clearFiles);
            this.Controls.Add(this.removeFolder);
            this.Controls.Add(this.removeFile);
            this.Controls.Add(this.ok);
            this.Controls.Add(this.selectFolders);
            this.Controls.Add(this.selectFiles);
            this.Controls.Add(this.folders);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.files);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ExclusionsWindow";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Exclusions";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ExclusionsWindow_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox files;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox folders;
        private System.Windows.Forms.Button selectFiles;
        private System.Windows.Forms.Button selectFolders;
        private System.Windows.Forms.Button ok;
        private System.Windows.Forms.Button removeFile;
        private System.Windows.Forms.Button removeFolder;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button clearFiles;
        private System.Windows.Forms.Button clearFolders;
    }
}