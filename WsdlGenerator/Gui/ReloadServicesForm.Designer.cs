namespace WsdlGenerator.Gui
{
    partial class ReloadServicesForm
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
            this.serviceTreeView = new System.Windows.Forms.TreeView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.closeButton = new System.Windows.Forms.Button();
            this.reloadButton = new System.Windows.Forms.Button();
            this.reloadAllButton = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // serviceTreeView
            // 
            this.serviceTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.serviceTreeView.CheckBoxes = true;
            this.serviceTreeView.Location = new System.Drawing.Point(6, 19);
            this.serviceTreeView.Name = "serviceTreeView";
            this.serviceTreeView.Size = new System.Drawing.Size(481, 289);
            this.serviceTreeView.TabIndex = 0;
            this.serviceTreeView.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.ServiceTreeViewAfterCheck);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.serviceTreeView);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(493, 314);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Uuendatavad teenused";
            // 
            // closeButton
            // 
            this.closeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.closeButton.Location = new System.Drawing.Point(430, 332);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(75, 23);
            this.closeButton.TabIndex = 2;
            this.closeButton.Text = "Sulge";
            this.closeButton.UseVisualStyleBackColor = true;
            // 
            // reloadButton
            // 
            this.reloadButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.reloadButton.Enabled = false;
            this.reloadButton.Location = new System.Drawing.Point(349, 332);
            this.reloadButton.Name = "reloadButton";
            this.reloadButton.Size = new System.Drawing.Size(75, 23);
            this.reloadButton.TabIndex = 3;
            this.reloadButton.Text = "Uuenda";
            this.reloadButton.UseVisualStyleBackColor = true;
            this.reloadButton.Click += new System.EventHandler(this.ReloadButtonClick);
            // 
            // reloadAllButton
            // 
            this.reloadAllButton.Location = new System.Drawing.Point(12, 332);
            this.reloadAllButton.Name = "reloadAllButton";
            this.reloadAllButton.Size = new System.Drawing.Size(137, 23);
            this.reloadAllButton.TabIndex = 4;
            this.reloadAllButton.Text = "Uuenda kõik teenused";
            this.reloadAllButton.UseVisualStyleBackColor = true;
            this.reloadAllButton.Click += new System.EventHandler(this.ReloadAllButtonClick);
            // 
            // openFileDialog
            // 
            this.openFileDialog.FileName = "TeenusteSpetsifikatsioonid.xls";
            this.openFileDialog.Filter = "Microsoft Office Excel files (.xls)|*.xls";
            this.openFileDialog.Title = "Open Spec File";
            // 
            // ReloadServicesForm
            // 
            this.AcceptButton = this.reloadButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(517, 367);
            this.Controls.Add(this.reloadAllButton);
            this.Controls.Add(this.reloadButton);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Name = "ReloadServicesForm";
            this.Text = "Teenuste uuendamine";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ReloadServicesFormFormClosed);
            this.Load += new System.EventHandler(this.ReloadServicesFormLoad);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TreeView serviceTreeView;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button reloadButton;
        private System.Windows.Forms.Button reloadAllButton;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
    }
}