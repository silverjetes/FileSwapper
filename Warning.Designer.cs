
namespace FileSwapper
{
    partial class Warning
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Warning));
            this.icon = new System.Windows.Forms.PictureBox();
            this.warningTitle = new System.Windows.Forms.Label();
            this.warningText = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.cancel = new System.Windows.Forms.Button();
            this.ok = new System.Windows.Forms.Button();
            this.warningOKToProceed = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.icon)).BeginInit();
            this.SuspendLayout();
            // 
            // icon
            // 
            this.icon.Location = new System.Drawing.Point(13, 13);
            this.icon.Name = "icon";
            this.icon.Size = new System.Drawing.Size(32, 32);
            this.icon.TabIndex = 0;
            this.icon.TabStop = false;
            // 
            // warningTitle
            // 
            this.warningTitle.AutoSize = true;
            this.warningTitle.Location = new System.Drawing.Point(51, 22);
            this.warningTitle.Name = "warningTitle";
            this.warningTitle.Size = new System.Drawing.Size(60, 13);
            this.warningTitle.TabIndex = 1;
            this.warningTitle.Text = "WARNING";
            // 
            // warningText
            // 
            this.warningText.AutoSize = true;
            this.warningText.Location = new System.Drawing.Point(51, 48);
            this.warningText.Name = "warningText";
            this.warningText.Padding = new System.Windows.Forms.Padding(0, 0, 10, 10);
            this.warningText.Size = new System.Drawing.Size(428, 101);
            this.warningText.TabIndex = 2;
            this.warningText.Text = resources.GetString("warningText.Text");
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(13, 188);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(115, 17);
            this.checkBox1.TabIndex = 3;
            this.checkBox1.Text = "Do not show again";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // cancel
            // 
            this.cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancel.Location = new System.Drawing.Point(404, 184);
            this.cancel.Margin = new System.Windows.Forms.Padding(3, 10, 10, 10);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(75, 23);
            this.cancel.TabIndex = 4;
            this.cancel.Text = "Cancel";
            this.cancel.UseVisualStyleBackColor = true;
            // 
            // ok
            // 
            this.ok.Location = new System.Drawing.Point(323, 184);
            this.ok.Name = "ok";
            this.ok.Size = new System.Drawing.Size(75, 23);
            this.ok.TabIndex = 5;
            this.ok.Text = "OK";
            this.ok.UseVisualStyleBackColor = true;
            this.ok.Click += new System.EventHandler(this.ok_Click);
            // 
            // warningOKToProceed
            // 
            this.warningOKToProceed.AutoSize = true;
            this.warningOKToProceed.Location = new System.Drawing.Point(51, 149);
            this.warningOKToProceed.Name = "warningOKToProceed";
            this.warningOKToProceed.Size = new System.Drawing.Size(102, 13);
            this.warningOKToProceed.TabIndex = 6;
            this.warningOKToProceed.Text = "Click OK to proceed";
            // 
            // Warning
            // 
            this.AcceptButton = this.ok;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton = this.cancel;
            this.ClientSize = new System.Drawing.Size(495, 222);
            this.Controls.Add(this.warningOKToProceed);
            this.Controls.Add(this.ok);
            this.Controls.Add(this.cancel);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.warningText);
            this.Controls.Add(this.warningTitle);
            this.Controls.Add(this.icon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Warning";
            this.Padding = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "File Swapper";
            ((System.ComponentModel.ISupportInitialize)(this.icon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox icon;
        private System.Windows.Forms.Label warningTitle;
        private System.Windows.Forms.Label warningText;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button cancel;
        private System.Windows.Forms.Button ok;
        private System.Windows.Forms.Label warningOKToProceed;
    }
}