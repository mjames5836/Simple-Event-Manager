using System;
using System.Drawing;

namespace FinalProjectGUI
{
    public class EventData
    {
        public string Name { get; set; }
        public string Time { get; set; }
        public string Place { get; set; }
        public string Type { get; set; }
        public string Notes { get; set; }

        // Optional Features
        public bool HasReminder { get; set; }
        public DateTime ReminderTime { get; set; }
        public Color EventColor { get; set; } = Color.White;

        // This determines what the ListBox displays
        public override string ToString()
        {
            return $"{Name} - {Time}" + (HasReminder ? " (Reminder On)" : "");
        }
    }
}