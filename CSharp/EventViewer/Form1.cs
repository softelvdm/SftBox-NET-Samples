using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

using Softelvdm.SftBoxNET;

namespace EventViewer {
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();
            DpiChanged += Form1_DpiChanged;
            listView1.DpiChangedAfterParent += listView1_DpiChangedAfterParent;
        }

        private string strLastEvent = "";
        private bool fLastEventDup = false;

        // This is a small helper routine to show all properties and fields of an object
        private void DumpValues(string title, object o) {

            string s = "";

            if (strLastEvent == title) {
                if (!fLastEventDup) {
                    s = "Additional " + title + " events ... now suppressed";
                    fLastEventDup = true;
                } else
                    return;
            } else {
                strLastEvent = title;
                fLastEventDup = false;

                PropertyInfo[] api = o.GetType().GetProperties();
                foreach (PropertyInfo pi in api)
                    s += pi.Name + "=" + Describe(pi.GetValue(o, new object[] { })) + " ";
                FieldInfo[] afi = o.GetType().GetFields();
                foreach (FieldInfo fi in afi)
                    s += fi.Name + "=" + Describe(fi.GetValue(o)) + " ";
            }

            ListViewItem item = listView1.Items.Add(new ListViewItem(new string[] { title, s }));
            listView1.SelectedItems.Clear();
            item.Selected = true;
            item.EnsureVisible();
        }

        private string Describe(object value) {
            return value == null ? "null" : value.ToString();
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            listView1.Items.Clear();
            strLastEvent = "";
            fLastEventDup = false;
        }

        // The text of the selected item, as the combo box shows it
        private string Selection(SftBox box) {
            return box.SelectedItem == null ? "none" : box.DisplayText(box.SelectedItem);
        }

        // sftBox1 - an edit field with a dropdown; typing completes the name of a fruit

        private void sftBox1_SelectedItemChanged(object sender, EventArgs e) {
            DumpValues("sftBox1.SelectedItemChanged (" + Selection(sftBox1) + ")", e);
        }

        private void sftBox1_SelectionCommitted(object sender, EventArgs e) {
            DumpValues("sftBox1.SelectionCommitted (" + Selection(sftBox1) + ")", e);
        }

        private void sftBox1_SelectedValueChanged(object sender, EventArgs e) {
            DumpValues("sftBox1.SelectedValueChanged", e);
        }

        private void sftBox1_EditTextChanged(object sender, EventArgs e) {
            DumpValues("sftBox1.EditTextChanged (" + sftBox1.Text + ")", e);
        }

        private void sftBox1_TextChanged(object sender, EventArgs e) {
            DumpValues("sftBox1.TextChanged (" + sftBox1.Text + ")", e);
        }

        private void sftBox1_DropDownOpening(object sender, CancelEventArgs e) {
            e.Cancel = checkBlock.Checked;
            DumpValues("sftBox1.DropDownOpening" + (e.Cancel ? " (canceled)" : ""), e);
        }

        private void sftBox1_DropDownOpened(object sender, EventArgs e) {
            DumpValues("sftBox1.DropDownOpened", e);
        }

        private void sftBox1_DropDownClosed(object sender, DropDownClosedEventArgs e) {
            DumpValues("sftBox1.DropDownClosed", e);
        }

        private void sftBox1_DropDownResized(object sender, EventArgs e) {
            DumpValues("sftBox1.DropDownResized (" + sftBox1.DropDownSize.Width + " x " + sftBox1.DropDownSize.Height + ")", e);
        }

        private void sftBox1_Enter(object sender, EventArgs e) {
            DumpValues("sftBox1.Enter", e);
        }

        private void sftBox1_Leave(object sender, EventArgs e) {
            DumpValues("sftBox1.Leave", e);
        }

        private void sftBox1_KeyDown(object sender, KeyEventArgs e) {
            DumpValues("sftBox1.KeyDown", e);
        }

        // sftBox2 - a list of countries with two columns, without an edit field

        private void sftBox2_SelectedItemChanged(object sender, EventArgs e) {
            DumpValues("sftBox2.SelectedItemChanged (" + Selection(sftBox2) + ")", e);
        }

        private void sftBox2_SelectionCommitted(object sender, EventArgs e) {
            DumpValues("sftBox2.SelectionCommitted (" + Selection(sftBox2) + ")", e);
        }

        private void sftBox2_SelectedValueChanged(object sender, EventArgs e) {
            DumpValues("sftBox2.SelectedValueChanged", e);
        }

        private void sftBox2_TextChanged(object sender, EventArgs e) {
            DumpValues("sftBox2.TextChanged (" + sftBox2.Text + ")", e);
        }

        private void sftBox2_DropDownOpening(object sender, CancelEventArgs e) {
            e.Cancel = checkBlock.Checked;
            DumpValues("sftBox2.DropDownOpening" + (e.Cancel ? " (canceled)" : ""), e);
        }

        private void sftBox2_DropDownOpened(object sender, EventArgs e) {
            DumpValues("sftBox2.DropDownOpened", e);
        }

        private void sftBox2_DropDownClosed(object sender, DropDownClosedEventArgs e) {
            DumpValues("sftBox2.DropDownClosed", e);
        }

        private void sftBox2_Enter(object sender, EventArgs e) {
            DumpValues("sftBox2.Enter", e);
        }

        private void sftBox2_Leave(object sender, EventArgs e) {
            DumpValues("sftBox2.Leave", e);
        }

        private void sftBox2_KeyDown(object sender, KeyEventArgs e) {
            DumpValues("sftBox2.KeyDown", e);
        }

        // Windows Forms scales a ListView with its form, but not the widths of its columns.
        private void Form1_DpiChanged(object sender, DpiChangedEventArgs e) {
            foreach (ColumnHeader column in listView1.Columns)
                column.Width = (int)Math.Round(column.Width * e.DeviceDpiNew / (float)e.DeviceDpiOld);
        }

        // Windows Forms gives a ListView its new font without drawing it again.
        private void listView1_DpiChangedAfterParent(object sender, EventArgs e) {
            listView1.Invalidate(true);
        }

        // Windows Forms on .NET Framework lays out a form that opens on a monitor whose scaling differs from the primary monitor's
        // for the primary monitor and never scales it; the message it missed makes it scale for the monitor the window is on.
        // It is sent before the Load event, whose handlers can then measure texts in the scaled font.
        protected override void OnLoad(EventArgs e) {
            int dpi = (int)GetDpiForWindow(Handle);
            if (dpi != DeviceDpi) {
                float factor = dpi / (float)DeviceDpi;
                Size size = SizeFromClientSize(ClientSize);
                RECT bounds = new RECT { left = Left, top = Top, right = Left + (int)Math.Round(size.Width * factor), bottom = Top + (int)Math.Round(size.Height * factor) };
                SendMessage(Handle, WM_DPICHANGED, (IntPtr)(dpi << 16 | dpi), ref bounds);
            }
            base.OnLoad(e);
        }

        // The new window has the frame of its monitor, which leaves more or less room inside than the form was laid out for.
        protected override void CreateHandle() {
            Size client = ClientSize;
            SuspendLayout();
            base.CreateHandle();
            if (GetDpiForWindow(Handle) != DeviceDpi && WindowState == FormWindowState.Normal)
                Size += client - ClientSize;
            ResumeLayout();
        }

        private const int WM_DPICHANGED = 0x02E0;
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT { public int left, top, right, bottom; }
        [DllImport("user32.dll")]
        private static extern uint GetDpiForWindow(IntPtr hwnd);
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, ref RECT lParam);
    }
}
