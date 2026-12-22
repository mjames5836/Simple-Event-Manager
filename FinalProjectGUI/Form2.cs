using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProjectGUI
{
    public partial class Form2 : Form
    {
        public string EventName
        {
            get { return textBox1.Text; }
            set { textBox1.Text = value; }
        }
        public string EventTime
        {
            get { return textBox2.Text; }
            set { textBox2.Text = value; }
        }
        public string EventPlace
        {
            get { return textBox3.Text; }
            set { textBox3.Text = value; }
        }
        public string EventType
        {
            get { return comboBox1.Text; }
            set { comboBox1.Text = value; }
        }
        public string EventNotes
        {
            get { return textBox5.Text; }
            set { textBox5.Text = value; }
        }

        public bool EnableReminder { get; set; }
        public DateTime ReminderTime { get; set; }
        public Color EventColor { get; set; } = Color.White;

        public Form2()
        {
            InitializeComponent();

            Button btnOptions = new Button();
            btnOptions.Text = "Optional Features";
            btnOptions.Size = new Size(111, 34);
            btnOptions.Anchor = AnchorStyles.None;
            btnOptions.Click += new EventHandler(btnOptionalFeatures_Click);

            this.tableLayoutPanel1.Controls.Add(btnOptions, 2, 4);
        }

        private void btnOptionalFeatures_Click(object sender, EventArgs e)
        {
            OptionalFeaturesForm options = new OptionalFeaturesForm();

            if (options.ShowDialog() == DialogResult.OK)
            {
                this.EnableReminder = options.EnableReminder;
                this.ReminderTime = options.ReminderTime;
                this.EventColor = options.EventColor;
                MessageBox.Show("Optional features saved!", "Success");
            }
        }

        private void save_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void cancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}