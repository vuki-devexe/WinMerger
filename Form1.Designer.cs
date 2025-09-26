
namespace WinMerger
{
    partial class WinMergerForm1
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
            this.components = new System.ComponentModel.Container();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.Refresh = new System.Windows.Forms.Button();
            this.Processes = new System.Windows.Forms.ListView();
            this.Process_Label1 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.Testbtn1 = new System.Windows.Forms.Button();
            this.Testbtn2 = new System.Windows.Forms.Button();
            this.input1 = new System.Windows.Forms.TextBox();
            this.inputhint1 = new System.Windows.Forms.Label();
            this.inputhint2 = new System.Windows.Forms.Label();
            this.input2 = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.aboutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ProcessesContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.setProcessIDTo1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setProcessIDTo2 = new System.Windows.Forms.ToolStripMenuItem();
            this.asdToolStripMenuItem = new System.Windows.Forms.ToolStripSeparator();
            this.infoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.WinSpyGet = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.ProcessesContextMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 28);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 451);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.WinSpyGet);
            this.tabPage1.Controls.Add(this.inputhint2);
            this.tabPage1.Controls.Add(this.input2);
            this.tabPage1.Controls.Add(this.inputhint1);
            this.tabPage1.Controls.Add(this.input1);
            this.tabPage1.Controls.Add(this.Testbtn2);
            this.tabPage1.Controls.Add(this.Testbtn1);
            this.tabPage1.Controls.Add(this.checkBox1);
            this.tabPage1.Controls.Add(this.Process_Label1);
            this.tabPage1.Controls.Add(this.Processes);
            this.tabPage1.Controls.Add(this.Refresh);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 422);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 422);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // Refresh
            // 
            this.Refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.Refresh.Location = new System.Drawing.Point(10, 393);
            this.Refresh.Name = "Refresh";
            this.Refresh.Size = new System.Drawing.Size(123, 23);
            this.Refresh.TabIndex = 1;
            this.Refresh.Text = "Manual Refresh";
            this.Refresh.UseVisualStyleBackColor = true;
            this.Refresh.Click += new System.EventHandler(this.Refresh_Click);
            // 
            // Processes
            // 
            this.Processes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.Processes.HideSelection = false;
            this.Processes.Location = new System.Drawing.Point(10, 32);
            this.Processes.Name = "Processes";
            this.Processes.Size = new System.Drawing.Size(268, 355);
            this.Processes.TabIndex = 2;
            this.Processes.UseCompatibleStateImageBehavior = false;
            this.Processes.View = System.Windows.Forms.View.Tile;
            this.Processes.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Processes_MouseDown);
            // 
            // Process_Label1
            // 
            this.Process_Label1.AutoSize = true;
            this.Process_Label1.Location = new System.Drawing.Point(8, 12);
            this.Process_Label1.Name = "Process_Label1";
            this.Process_Label1.Size = new System.Drawing.Size(74, 17);
            this.Process_Label1.TabIndex = 3;
            this.Process_Label1.Text = "Processes";
            // 
            // checkBox1
            // 
            this.checkBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(139, 395);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(115, 21);
            this.checkBox1.TabIndex = 4;
            this.checkBox1.Text = "All Processes";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // Testbtn1
            // 
            this.Testbtn1.Location = new System.Drawing.Point(284, 364);
            this.Testbtn1.Name = "Testbtn1";
            this.Testbtn1.Size = new System.Drawing.Size(75, 23);
            this.Testbtn1.TabIndex = 5;
            this.Testbtn1.Text = "1";
            this.Testbtn1.UseVisualStyleBackColor = true;
            // 
            // Testbtn2
            // 
            this.Testbtn2.Location = new System.Drawing.Point(365, 364);
            this.Testbtn2.Name = "Testbtn2";
            this.Testbtn2.Size = new System.Drawing.Size(75, 23);
            this.Testbtn2.TabIndex = 6;
            this.Testbtn2.Text = "2";
            this.Testbtn2.UseVisualStyleBackColor = true;
            // 
            // input1
            // 
            this.input1.Location = new System.Drawing.Point(284, 52);
            this.input1.Name = "input1";
            this.input1.Size = new System.Drawing.Size(322, 22);
            this.input1.TabIndex = 7;
            // 
            // inputhint1
            // 
            this.inputhint1.AutoSize = true;
            this.inputhint1.Location = new System.Drawing.Point(281, 32);
            this.inputhint1.Name = "inputhint1";
            this.inputhint1.Size = new System.Drawing.Size(211, 17);
            this.inputhint1.TabIndex = 8;
            this.inputhint1.Text = "1. Program that will be attached:";
            // 
            // inputhint2
            // 
            this.inputhint2.AutoSize = true;
            this.inputhint2.Location = new System.Drawing.Point(281, 82);
            this.inputhint2.Name = "inputhint2";
            this.inputhint2.Size = new System.Drawing.Size(349, 17);
            this.inputhint2.TabIndex = 10;
            this.inputhint2.Text = "2. Program where the program above will be attached.";
            // 
            // input2
            // 
            this.input2.Location = new System.Drawing.Point(284, 102);
            this.input2.Name = "input2";
            this.input2.Size = new System.Drawing.Size(322, 22);
            this.input2.TabIndex = 9;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.helpToolStripMenuItem1,
            this.aboutToolStripMenuItem});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(55, 24);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new System.EventHandler(this.aboutToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem1
            // 
            this.helpToolStripMenuItem1.Name = "helpToolStripMenuItem1";
            this.helpToolStripMenuItem1.Size = new System.Drawing.Size(224, 26);
            this.helpToolStripMenuItem1.Text = "Help";
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.exitToolStripMenuItem.Text = "Exit";
            // 
            // ProcessesContextMenu
            // 
            this.ProcessesContextMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.ProcessesContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setProcessIDTo1ToolStripMenuItem,
            this.setProcessIDTo2,
            this.asdToolStripMenuItem,
            this.infoToolStripMenuItem});
            this.ProcessesContextMenu.Name = "ProcessesContextMenu";
            this.ProcessesContextMenu.Size = new System.Drawing.Size(202, 82);
            // 
            // setProcessIDTo1ToolStripMenuItem
            // 
            this.setProcessIDTo1ToolStripMenuItem.Name = "setProcessIDTo1ToolStripMenuItem";
            this.setProcessIDTo1ToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.setProcessIDTo1ToolStripMenuItem.Text = "Set Process ID to 1";
            // 
            // setProcessIDTo2
            // 
            this.setProcessIDTo2.Name = "setProcessIDTo2";
            this.setProcessIDTo2.Size = new System.Drawing.Size(210, 24);
            this.setProcessIDTo2.Text = "Set Process ID to 2";
            // 
            // asdToolStripMenuItem
            // 
            this.asdToolStripMenuItem.Name = "asdToolStripMenuItem";
            this.asdToolStripMenuItem.Size = new System.Drawing.Size(207, 6);
            // 
            // infoToolStripMenuItem
            // 
            this.infoToolStripMenuItem.Name = "infoToolStripMenuItem";
            this.infoToolStripMenuItem.Size = new System.Drawing.Size(210, 24);
            this.infoToolStripMenuItem.Text = "Info";
            this.infoToolStripMenuItem.Click += new System.EventHandler(this.infoToolStripMenuItem_Click);
            // 
            // WinSpyGet
            // 
            this.WinSpyGet.Location = new System.Drawing.Point(284, 393);
            this.WinSpyGet.Name = "WinSpyGet";
            this.WinSpyGet.Size = new System.Drawing.Size(156, 23);
            this.WinSpyGet.TabIndex = 11;
            this.WinSpyGet.Text = "Get WinSpy";
            this.WinSpyGet.UseVisualStyleBackColor = true;
            this.WinSpyGet.Click += new System.EventHandler(this.WinSpyGet_Click);
            // 
            // WinMergerForm1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 479);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "WinMergerForm1";
            this.Text = "Vuki\'s Window Merger";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ProcessesContextMenu.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button Testbtn2;
        private System.Windows.Forms.Button Testbtn1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label Process_Label1;
        private System.Windows.Forms.ListView Processes;
        private System.Windows.Forms.Button Refresh;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label inputhint2;
        private System.Windows.Forms.TextBox input2;
        private System.Windows.Forms.Label inputhint1;
        private System.Windows.Forms.TextBox input1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip ProcessesContextMenu;
        private System.Windows.Forms.ToolStripMenuItem setProcessIDTo1ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem setProcessIDTo2;
        private System.Windows.Forms.ToolStripSeparator asdToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem infoToolStripMenuItem;
        private System.Windows.Forms.Button WinSpyGet;
    }
}

