using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProjectGUI
{
    public class OptionalFeaturesForm : Form
    {
        // Public properties to retrieve the data later
        public bool EnableReminder { get; private set; }
        public DateTime ReminderTime { get; private set; }
        public Color EventColor { get; private set; } = Color.White;

        // UI Controls
        private CheckBox chkReminder;
        private DateTimePicker dtpTime;
        private Button btnColor;
        private Panel pnlColorPreview;
        private Button btnSave;
        private Button btnCancel;

        public OptionalFeaturesForm()
        {
            this.Text = "Optional Features";
            this.Size = new Size(350, 300);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            chkReminder = new CheckBox();
            chkReminder.Text = "Enable Reminder";
            chkReminder.Location = new Point(30, 30);
            chkReminder.AutoSize = true;
            chkReminder.CheckedChanged += (s, e) => { dtpTime.Enabled = chkReminder.Checked; };
            this.Controls.Add(chkReminder);

            dtpTime = new DateTimePicker();
            dtpTime.Format = DateTimePickerFormat.Time;
            dtpTime.ShowUpDown = true;
            dtpTime.Location = new Point(30, 60);
            dtpTime.Width = 200;
            dtpTime.Enabled = false;
            this.Controls.Add(dtpTime);

            btnColor = new Button();
            btnColor.Text = "Pick Event Color";
            btnColor.Location = new Point(30, 110);
            btnColor.Width = 120;
            btnColor.Click += BtnColor_Click;
            this.Controls.Add(btnColor);

            pnlColorPreview = new Panel();
            pnlColorPreview.Location = new Point(160, 110);
            pnlColorPreview.Size = new Size(70, 23);
            pnlColorPreview.BorderStyle = BorderStyle.Fixed3D;
            pnlColorPreview.BackColor = Color.White;
            this.Controls.Add(pnlColorPreview);

            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(140, 200);
            btnSave.DialogResult = DialogResult.OK;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(230, 200);
            btnCancel.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnCancel);
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            if (cd.ShowDialog() == DialogResult.OK)
            {
                pnlColorPreview.BackColor = cd.Color;
                EventColor = cd.Color;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            EnableReminder = chkReminder.Checked;
            ReminderTime = dtpTime.Value;
        }
    }
}