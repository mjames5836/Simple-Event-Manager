namespace FinalProjectGUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            monthCalendar1 = new MonthCalendar();
            EventList = new ListBox();
            addEvent = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // monthCalendar1
            // 
            monthCalendar1.CalendarDimensions = new Size(2, 1);
            monthCalendar1.Dock = DockStyle.Top;
            monthCalendar1.Location = new Point(0, 0);
            monthCalendar1.Margin = new Padding(9, 8, 9, 8);
            monthCalendar1.Name = "monthCalendar1";
            monthCalendar1.TabIndex = 0;
            // 
            // EventList
            // 
            EventList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            EventList.FormattingEnabled = true;
            EventList.ItemHeight = 25;
            EventList.Location = new Point(0, 408);
            EventList.Name = "EventList";
            EventList.Size = new Size(621, 154);
            EventList.TabIndex = 1;
            // 
            // addEvent
            // 
            addEvent.Dock = DockStyle.Top;
            addEvent.Location = new Point(0, 253);
            addEvent.Name = "addEvent";
            addEvent.Size = new Size(621, 43);
            addEvent.TabIndex = 2;
            addEvent.Text = "Add";
            addEvent.UseVisualStyleBackColor = true;
            addEvent.Click += addEvent_Click;
            // 
            // button2
            // 
            button2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            button2.Dock = DockStyle.Top;
            button2.Location = new Point(0, 296);
            button2.Name = "button2";
            button2.Size = new Size(621, 50);
            button2.TabIndex = 3;
            button2.Text = "Edit";
            button2.UseVisualStyleBackColor = true;
            button2.Click += editEvent_Click;
            // 
            // button3
            // 
            button3.Dock = DockStyle.Top;
            button3.Location = new Point(0, 346);
            button3.Name = "button3";
            button3.Size = new Size(621, 48);
            button3.TabIndex = 4;
            button3.Text = "Delete";
            button3.UseVisualStyleBackColor = true;
            button3.Click += deleteEvent_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            ClientSize = new Size(621, 565);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(addEvent);
            Controls.Add(EventList);
            Controls.Add(monthCalendar1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Event Manager";
            ResumeLayout(false);
        }

        #endregion

        private MonthCalendar monthCalendar1;
        private ListBox EventList;
        private Button addEvent;
        private Button button2;
        private Button button3;
    }
}
