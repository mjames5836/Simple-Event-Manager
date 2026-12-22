using System;
using System.Drawing;
using System.Windows.Forms;

namespace FinalProjectGUI
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer notificationTimer;
        private string pendingEventName;
        private string pendingEventTime;

        public Form1()
        {
            InitializeComponent();

            EventList.DrawMode = DrawMode.OwnerDrawFixed;
            EventList.DrawItem += EventList_DrawItem;

            notificationTimer = new System.Windows.Forms.Timer();
            notificationTimer.Interval = 5000;
            notificationTimer.Tick += NotificationTimer_Tick;
        }

        private void addEvent_Click(object sender, EventArgs e)
        {
            using (Form2 addForm = new Form2())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    EventData newEvent = new EventData();
                    newEvent.Name = addForm.EventName;
                    newEvent.Time = addForm.EventTime;
                    newEvent.Place = addForm.EventPlace;
                    newEvent.Type = addForm.EventType;
                    newEvent.Notes = addForm.EventNotes;
                    newEvent.HasReminder = addForm.EnableReminder;
                    newEvent.ReminderTime = addForm.ReminderTime;
                    newEvent.EventColor = addForm.EventColor;

                    EventList.Items.Add(newEvent);

                    if (newEvent.HasReminder)
                    {
                        pendingEventName = newEvent.Name;
                        pendingEventTime = newEvent.Time;
                        notificationTimer.Start();
                    }
                }
            }
        }

        private void editEvent_Click(object sender, EventArgs e)
        {
            if (EventList.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an event to edit.");
                return;
            }

            EventData selectedEvent = (EventData)EventList.SelectedItem;

            using (Form2 editForm = new Form2())
            {
                editForm.EventName = selectedEvent.Name;
                editForm.EventTime = selectedEvent.Time;
                editForm.EventPlace = selectedEvent.Place;
                editForm.EventType = selectedEvent.Type;
                editForm.EventNotes = selectedEvent.Notes;
                editForm.EnableReminder = selectedEvent.HasReminder;
                editForm.ReminderTime = selectedEvent.ReminderTime;
                editForm.EventColor = selectedEvent.EventColor;

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    selectedEvent.Name = editForm.EventName;
                    selectedEvent.Time = editForm.EventTime;
                    selectedEvent.Place = editForm.EventPlace;
                    selectedEvent.Type = editForm.EventType;
                    selectedEvent.Notes = editForm.EventNotes;
                    selectedEvent.HasReminder = editForm.EnableReminder;
                    selectedEvent.ReminderTime = editForm.ReminderTime;
                    selectedEvent.EventColor = editForm.EventColor;

                    int index = EventList.SelectedIndex;
                    EventList.Items.RemoveAt(index);
                    EventList.Items.Insert(index, selectedEvent);
                }
            }
        }

        private void deleteEvent_Click(object sender, EventArgs e)
        {
            if (EventList.SelectedIndex != -1)
            {
                EventList.Items.RemoveAt(EventList.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Please select an event to delete.");
            }
        }

        private void NotificationTimer_Tick(object sender, EventArgs e)
        {
            notificationTimer.Stop();
            NotificationForm notify = new NotificationForm(pendingEventName, pendingEventTime);
            notify.Show();
        }

        private void EventList_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            EventData item = (EventData)EventList.Items[e.Index];

            e.DrawBackground();

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            if (isSelected)
            {
                e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
            }
            else
            {
                using (SolidBrush colorBrush = new SolidBrush(item.EventColor))
                {
                    e.Graphics.FillRectangle(colorBrush, e.Bounds);
                }
            }

            Brush textBrush = isSelected ? SystemBrushes.HighlightText : SystemBrushes.WindowText;

            e.Graphics.DrawString(item.ToString(), e.Font, textBrush, e.Bounds);

            e.DrawFocusRectangle();
        }
    }
}