using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProjectGUI
{
    public class NotificationForm : Form
    {
        private Label lblMessage;
        private Button btnDismiss;

        public NotificationForm(string eventName, string eventTime)
        {
            this.Text = "Reminder!";
            this.Size = new Size(400, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.TopMost = true; 
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            lblMessage = new Label();
            lblMessage.Text = $"Upcoming Event:\n{eventName}\nat {eventTime}";
            lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            lblMessage.Font = new Font("Arial", 12, FontStyle.Bold);
            lblMessage.Dock = DockStyle.Top;
            lblMessage.Height = 100;
            this.Controls.Add(lblMessage);

            btnDismiss = new Button();
            btnDismiss.Text = "Dismiss";
            btnDismiss.Size = new Size(100, 40);
            btnDismiss.Location = new Point((this.ClientSize.Width - btnDismiss.Width) / 2, 110);
            btnDismiss.Click += (s, e) => { this.Close(); };
            this.Controls.Add(btnDismiss);
        }
    }
}