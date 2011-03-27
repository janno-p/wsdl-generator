namespace WsdlGenerator.Gui
{
    partial class MainForm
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
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.databaseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.localToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.remoteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.importDataFromExcelFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.exportInputToSQLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportOutputSQLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportAllToSQLToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem3 = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.preferencesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.createOutputXml = new System.Windows.Forms.Button();
            this.createInputXml = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.structureTreeView = new System.Windows.Forms.TreeView();
            this.contentNameComboBox = new System.Windows.Forms.ComboBox();
            this.contentTypeComboBox = new System.Windows.Forms.ComboBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.revisionLoader = new System.ComponentModel.BackgroundWorker();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.panel1 = new System.Windows.Forms.Panel();
            this.notificationBar1 = new WsdlGenerator.Gui.NotificationBar();
            this.menuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(904, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.databaseToolStripMenuItem,
            this.toolStripSeparator4,
            this.importDataFromExcelFileToolStripMenuItem,
            this.toolStripSeparator1,
            this.exportInputToSQLToolStripMenuItem,
            this.exportOutputSQLToolStripMenuItem,
            this.exportAllToSQLToolStripMenuItem,
            this.toolStripSeparator2,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(35, 20);
            this.fileToolStripMenuItem.Text = "&File";
            // 
            // databaseToolStripMenuItem
            // 
            this.databaseToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.localToolStripMenuItem,
            this.remoteToolStripMenuItem});
            this.databaseToolStripMenuItem.Name = "databaseToolStripMenuItem";
            this.databaseToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.databaseToolStripMenuItem.Text = "&Database";
            // 
            // localToolStripMenuItem
            // 
            this.localToolStripMenuItem.Name = "localToolStripMenuItem";
            this.localToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.localToolStripMenuItem.Text = "&Local";
            this.localToolStripMenuItem.Click += new System.EventHandler(this.LocalToolStripMenuItemClick);
            // 
            // remoteToolStripMenuItem
            // 
            this.remoteToolStripMenuItem.Name = "remoteToolStripMenuItem";
            this.remoteToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.remoteToolStripMenuItem.Text = "&Remote";
            this.remoteToolStripMenuItem.Click += new System.EventHandler(this.RemoteToolStripMenuItemClick);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(227, 6);
            // 
            // importDataFromExcelFileToolStripMenuItem
            // 
            this.importDataFromExcelFileToolStripMenuItem.Name = "importDataFromExcelFileToolStripMenuItem";
            this.importDataFromExcelFileToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.importDataFromExcelFileToolStripMenuItem.Text = "Import Data from &Excel File ...";
            this.importDataFromExcelFileToolStripMenuItem.Click += new System.EventHandler(this.ImportDataFromExcelFileToolStripMenuItemClick);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(227, 6);
            // 
            // exportInputToSQLToolStripMenuItem
            // 
            this.exportInputToSQLToolStripMenuItem.Name = "exportInputToSQLToolStripMenuItem";
            this.exportInputToSQLToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.exportInputToSQLToolStripMenuItem.Text = "Export &Input to SQL ...";
            this.exportInputToSQLToolStripMenuItem.Click += new System.EventHandler(this.ExportInputToSqlToolStripMenuItemClick);
            // 
            // exportOutputSQLToolStripMenuItem
            // 
            this.exportOutputSQLToolStripMenuItem.Name = "exportOutputSQLToolStripMenuItem";
            this.exportOutputSQLToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.exportOutputSQLToolStripMenuItem.Text = "Export &Output SQL ...";
            this.exportOutputSQLToolStripMenuItem.Click += new System.EventHandler(this.ExportOutputSqlToolStripMenuItemClick);
            // 
            // exportAllToSQLToolStripMenuItem
            // 
            this.exportAllToSQLToolStripMenuItem.Name = "exportAllToSQLToolStripMenuItem";
            this.exportAllToSQLToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.exportAllToSQLToolStripMenuItem.Text = "Export &All to SQL ...";
            this.exportAllToSQLToolStripMenuItem.Click += new System.EventHandler(this.ExportAllToSqlToolStripMenuItemClick);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(227, 6);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(230, 22);
            this.exitToolStripMenuItem.Text = "E&xit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitToolStripMenuItemClick);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.toolStripMenuItem3,
            this.toolStripSeparator3,
            this.preferencesToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.editToolStripMenuItem.Text = "&Edit";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(164, 22);
            this.toolStripMenuItem1.Text = "&Web services ...";
            this.toolStripMenuItem1.Click += new System.EventHandler(this.WebServicesToolStripMenuItemClick);
            // 
            // toolStripMenuItem3
            // 
            this.toolStripMenuItem3.Name = "toolStripMenuItem3";
            this.toolStripMenuItem3.Size = new System.Drawing.Size(164, 22);
            this.toolStripMenuItem3.Text = "Simple &Types ...";
            this.toolStripMenuItem3.Click += new System.EventHandler(this.SimpleTypesToolStripMenuItemClick);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(161, 6);
            // 
            // preferencesToolStripMenuItem
            // 
            this.preferencesToolStripMenuItem.Name = "preferencesToolStripMenuItem";
            this.preferencesToolStripMenuItem.Size = new System.Drawing.Size(164, 22);
            this.preferencesToolStripMenuItem.Text = "&Preferences ...";
            this.preferencesToolStripMenuItem.Click += new System.EventHandler(this.PreferencesToolStripMenuItemClick);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.createOutputXml);
            this.splitContainer1.Panel1.Controls.Add(this.createInputXml);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.structureTreeView);
            this.splitContainer1.Panel1.Controls.Add(this.contentNameComboBox);
            this.splitContainer1.Panel1.Controls.Add(this.contentTypeComboBox);
            this.splitContainer1.Panel1MinSize = 200;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.textBox1);
            this.splitContainer1.Size = new System.Drawing.Size(904, 556);
            this.splitContainer1.SplitterDistance = 247;
            this.splitContainer1.TabIndex = 1;
            // 
            // createOutputXml
            // 
            this.createOutputXml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.createOutputXml.Location = new System.Drawing.Point(94, 521);
            this.createOutputXml.Name = "createOutputXml";
            this.createOutputXml.Size = new System.Drawing.Size(75, 23);
            this.createOutputXml.TabIndex = 6;
            this.createOutputXml.Text = "Väljund";
            this.createOutputXml.UseVisualStyleBackColor = true;
            this.createOutputXml.Click += new System.EventHandler(this.CreateOutputXmlClick);
            // 
            // createInputXml
            // 
            this.createInputXml.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.createInputXml.Location = new System.Drawing.Point(12, 521);
            this.createInputXml.Name = "createInputXml";
            this.createInputXml.Size = new System.Drawing.Size(75, 23);
            this.createInputXml.TabIndex = 5;
            this.createInputXml.Text = "Sisend";
            this.createInputXml.UseVisualStyleBackColor = true;
            this.createInputXml.Click += new System.EventHandler(this.CreateInputXmlClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Content name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Content type:";
            // 
            // structureTreeView
            // 
            this.structureTreeView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.structureTreeView.Location = new System.Drawing.Point(12, 66);
            this.structureTreeView.Name = "structureTreeView";
            this.structureTreeView.Size = new System.Drawing.Size(232, 449);
            this.structureTreeView.TabIndex = 4;
            this.structureTreeView.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this.StructureTreeViewNodeMouseDoubleClick);
            // 
            // contentNameComboBox
            // 
            this.contentNameComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.contentNameComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.contentNameComboBox.Enabled = false;
            this.contentNameComboBox.FormattingEnabled = true;
            this.contentNameComboBox.Location = new System.Drawing.Point(95, 39);
            this.contentNameComboBox.Name = "contentNameComboBox";
            this.contentNameComboBox.Size = new System.Drawing.Size(149, 21);
            this.contentNameComboBox.TabIndex = 3;
            this.contentNameComboBox.SelectedIndexChanged += new System.EventHandler(this.ContentNameComboBoxSelectedIndexChanged);
            // 
            // contentTypeComboBox
            // 
            this.contentTypeComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.contentTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.contentTypeComboBox.FormattingEnabled = true;
            this.contentTypeComboBox.Location = new System.Drawing.Point(95, 12);
            this.contentTypeComboBox.Name = "contentTypeComboBox";
            this.contentTypeComboBox.Size = new System.Drawing.Size(149, 21);
            this.contentTypeComboBox.TabIndex = 2;
            this.contentTypeComboBox.SelectedIndexChanged += new System.EventHandler(this.ContentTypeComboBoxSelectedIndexChanged);
            // 
            // textBox1
            // 
            this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textBox1.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(186)));
            this.textBox1.Location = new System.Drawing.Point(0, 0);
            this.textBox1.MaxLength = 0;
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(653, 556);
            this.textBox1.TabIndex = 0;
            // 
            // openFileDialog
            // 
            this.openFileDialog.FileName = "TeenusteSpetsifikatsioonid.xls";
            this.openFileDialog.Filter = "Microsoft Office Excel files (.xls)|*.xls";
            this.openFileDialog.Title = "Open Spec File";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.splitContainer1);
            this.panel1.Controls.Add(this.notificationBar1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 24);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(904, 556);
            this.panel1.TabIndex = 2;
            // 
            // notificationBar1
            // 
            this.notificationBar1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.notificationBar1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.notificationBar1.Dock = System.Windows.Forms.DockStyle.Top;
            this.notificationBar1.Location = new System.Drawing.Point(0, 0);
            this.notificationBar1.Name = "notificationBar1";
            this.notificationBar1.Size = new System.Drawing.Size(904, 0);
            this.notificationBar1.TabIndex = 1;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(904, 580);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.Text = "Wsdl Generator";
            this.Load += new System.EventHandler(this.MainFormLoad);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem preferencesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TreeView structureTreeView;
        private System.Windows.Forms.ComboBox contentNameComboBox;
        private System.Windows.Forms.ComboBox contentTypeComboBox;
        private System.Windows.Forms.ToolStripMenuItem importDataFromExcelFileToolStripMenuItem;
        private System.Windows.Forms.Button createOutputXml;
        private System.Windows.Forms.Button createInputXml;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exportOutputSQLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportInputToSQLToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportAllToSQLToolStripMenuItem;
        private System.ComponentModel.BackgroundWorker revisionLoader;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.Panel panel1;
        private NotificationBar notificationBar1;
        private System.Windows.Forms.ToolStripMenuItem databaseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem localToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem remoteToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    }
}