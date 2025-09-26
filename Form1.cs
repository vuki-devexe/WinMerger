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

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        public void About_Process(int procid) {
            try
            {
                Process p = Process.GetProcessById(procid);
                string message =
                    $"Process Name: {p.ProcessName}{Environment.NewLine}" +
                    $"Process ID: {p.Id}{Environment.NewLine}" +
                    $"Process Main Window Title: {p.MainWindowTitle}{Environment.NewLine}" +
                    $"Process Used memory: {Math.Round((double)p.WorkingSet64 / 1024 / 1024, 2)}{Environment.NewLine}" +
                    $"Process Time launched: {p.StartTime}{Environment.NewLine}" +
                    $"Process Handle Count: {p.HandleCount}";
                MessageBox.Show(message, $"Info about selected process: {p.ProcessName}", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception e){
                MessageBox.Show(e.ToString());
            }
        }

        private void Refresh_Click(object sender, EventArgs e)
        {
            refresh_processes();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            refresh_processes();
        }

        private void Processes_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                ListViewItem item = Processes.GetItemAt(e.X, e.Y);
                if (item != null)
                {
                    item.Selected = true;
                    ProcessesContextMenu.Show(Processes, e.Location);
                }
                else
                {

                }
            }
        }

        private void WinSpyGet_Click(object sender, EventArgs e)
        {
            Process.Start("start https://github.com/strobejb/winspy/releases/");

        }

        private void infoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Processes.FocusedItem == null)
            {
                return;
            }
            int procid = Convert.ToInt32(Processes.FocusedItem.Tag);
            About_Process(procid);
        }
    }
}
