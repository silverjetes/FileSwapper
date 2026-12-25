
namespace FileSwapper
{
    partial class MainWindow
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
            this.directory = new System.Windows.Forms.TextBox();
            this.select = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.exclusions = new System.Windows.Forms.Button();
            this.start = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.matchingExtHelp = new System.Windows.Forms.LinkLabel();
            this.filterByExt = new System.Windows.Forms.CheckBox();
            this.takeownHelp = new System.Windows.Forms.LinkLabel();
            this.takeown = new System.Windows.Forms.CheckBox();
            this.recursiveHelp = new System.Windows.Forms.LinkLabel();
            this.recursive = new System.Windows.Forms.CheckBox();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.showLogs = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // directory
            // 
            this.directory.Location = new System.Drawing.Point(6, 19);
            this.directory.Name = "directory";
            this.directory.Size = new System.Drawing.Size(188, 20);
            this.directory.TabIndex = 1;
            // 
            // select
            // 
            this.select.Location = new System.Drawing.Point(6, 45);
            this.select.Name = "select";
            this.select.Size = new System.Drawing.Size(188, 23);
            this.select.TabIndex = 1;
            this.select.Text = "Select...";
            this.select.UseVisualStyleBackColor = true;
            this.select.Click += new System.EventHandler(this.select_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.exclusions);
            this.groupBox1.Controls.Add(this.directory);
            this.groupBox1.Controls.Add(this.select);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(201, 106);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Directory";
            // 
            // exclusions
            // 
            this.exclusions.Location = new System.Drawing.Point(7, 74);
            this.exclusions.Name = "exclusions";
            this.exclusions.Size = new System.Drawing.Size(188, 23);
            this.exclusions.TabIndex = 2;
            this.exclusions.Text = "Exclusions...";
            this.exclusions.UseVisualStyleBackColor = true;
            this.exclusions.Click += new System.EventHandler(this.exclusions_Click);
            // 
            // start
            // 
            this.start.Location = new System.Drawing.Point(12, 223);
            this.start.Name = "start";
            this.start.Size = new System.Drawing.Size(120, 23);
            this.start.TabIndex = 4;
            this.start.Text = "Start";
            this.start.UseVisualStyleBackColor = true;
            this.start.Click += new System.EventHandler(this.start_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.matchingExtHelp);
            this.groupBox2.Controls.Add(this.filterByExt);
            this.groupBox2.Controls.Add(this.takeownHelp);
            this.groupBox2.Controls.Add(this.takeown);
            this.groupBox2.Controls.Add(this.recursiveHelp);
            this.groupBox2.Controls.Add(this.recursive);
            this.groupBox2.Location = new System.Drawing.Point(13, 124);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 93);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Options";
            // 
            // matchingExtHelp
            // 
            this.matchingExtHelp.AutoSize = true;
            this.matchingExtHelp.Location = new System.Drawing.Point(6, 42);
            this.matchingExtHelp.Name = "matchingExtHelp";
            this.matchingExtHelp.Size = new System.Drawing.Size(19, 13);
            this.matchingExtHelp.TabIndex = 5;
            this.matchingExtHelp.TabStop = true;
            this.matchingExtHelp.Text = "[?]";
            this.matchingExtHelp.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.matchingExtHelp_LinkClicked);
            // 
            // filterByExt
            // 
            this.filterByExt.AutoSize = true;
            this.filterByExt.Location = new System.Drawing.Point(31, 42);
            this.filterByExt.Name = "filterByExt";
            this.filterByExt.Size = new System.Drawing.Size(110, 17);
            this.filterByExt.TabIndex = 4;
            this.filterByExt.Text = "Filter by extension";
            this.filterByExt.UseVisualStyleBackColor = true;
            // 
            // takeownHelp
            // 
            this.takeownHelp.AutoSize = true;
            this.takeownHelp.Location = new System.Drawing.Point(6, 65);
            this.takeownHelp.Name = "takeownHelp";
            this.takeownHelp.Size = new System.Drawing.Size(19, 13);
            this.takeownHelp.TabIndex = 3;
            this.takeownHelp.TabStop = true;
            this.takeownHelp.Text = "[?]";
            this.takeownHelp.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.takeownHelp_LinkClicked);
            // 
            // takeown
            // 
            this.takeown.AutoSize = true;
            this.takeown.Checked = true;
            this.takeown.CheckState = System.Windows.Forms.CheckState.Checked;
            this.takeown.Location = new System.Drawing.Point(31, 65);
            this.takeown.Name = "takeown";
            this.takeown.Size = new System.Drawing.Size(102, 17);
            this.takeown.TabIndex = 2;
            this.takeown.Text = "Take ownership";
            this.takeown.UseVisualStyleBackColor = true;
            // 
            // recursiveHelp
            // 
            this.recursiveHelp.AutoSize = true;
            this.recursiveHelp.Location = new System.Drawing.Point(6, 19);
            this.recursiveHelp.Name = "recursiveHelp";
            this.recursiveHelp.Size = new System.Drawing.Size(19, 13);
            this.recursiveHelp.TabIndex = 1;
            this.recursiveHelp.TabStop = true;
            this.recursiveHelp.Text = "[?]";
            this.recursiveHelp.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.recursiveHelp_LinkClicked);
            // 
            // recursive
            // 
            this.recursive.AutoSize = true;
            this.recursive.Location = new System.Drawing.Point(31, 19);
            this.recursive.Name = "recursive";
            this.recursive.Size = new System.Drawing.Size(74, 17);
            this.recursive.TabIndex = 0;
            this.recursive.Text = "Recursive";
            this.recursive.UseVisualStyleBackColor = true;
            // 
            // folderBrowserDialog1
            // 
            this.folderBrowserDialog1.Description = "Select the folder where processing will occur.";
            // 
            // showLogs
            // 
            this.showLogs.AutoSize = true;
            this.showLogs.Checked = true;
            this.showLogs.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showLogs.Location = new System.Drawing.Point(138, 227);
            this.showLogs.Name = "showLogs";
            this.showLogs.Size = new System.Drawing.Size(75, 17);
            this.showLogs.TabIndex = 6;
            this.showLogs.Text = "Show logs";
            this.showLogs.UseVisualStyleBackColor = true;
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(225, 267);
            this.Controls.Add(this.showLogs);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.start);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainWindow";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "File Swapper";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button select;
        private System.Windows.Forms.TextBox directory;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button start;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox recursive;
        private System.Windows.Forms.LinkLabel recursiveHelp;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.LinkLabel takeownHelp;
        private System.Windows.Forms.CheckBox takeown;
        private System.Windows.Forms.LinkLabel matchingExtHelp;
        private System.Windows.Forms.CheckBox filterByExt;
        private System.Windows.Forms.CheckBox showLogs;
        private System.Windows.Forms.Button exclusions;
    }
}

