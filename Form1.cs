using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace WinMerger
{
    public partial class WinMergerForm1 : Form
    {
        public WinMergerForm1()
        {
            InitializeComponent();
        }
        public void refresh_processes() {
            Processes.Clear();
            Process[] allProcesses = Process.GetProcesses();

            foreach (Process process in allProcesses) {
                if (checkBox1.Checked == true)
                {
                    if (process.MainWindowTitle != "")
                    {
                        ListViewItem lvi = new ListViewItem(process.MainWindowTitle);

                        lvi.ToolTipText = process.ProcessName;
                        lvi.Tag = process.Id;

                        Processes.Items.Add(lvi);
                    }
                    else
                    {
                        ListViewItem lvi = new ListViewItem(process.ProcessName + $" ({process.Id})");

                        lvi.ToolTipText = process.ProcessName;
                        lvi.Tag = process.Id;

                        Processes.Items.Add(lvi);
                    }
                }
                else
                {
                    if (process.MainWindowTitle != "")
                    {
                        ListViewItem lvi = new ListViewItem(process.MainWindowTitle);
                        lvi.ToolTipText = process.ProcessName;
                        lvi.Tag = process.Id;

                        Processes.Items.Add(lvi);
                    }
                }
            }
        }
        private void inputhint1_Click(object sender, EventArgs e)
        {

        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            refresh_processes();
        }
    }
}
