# Simple Event Management System

A lightweight, offline desktop calendar and event management application built with **C#** and **.NET 8.0 WinForms** [0.1.7]. Developed as a software architecture project for **SWENG 421**, this application provides an intuitive, account-free way for students and busy professionals to organize daily schedules, categorize events, and receive timely reminders without the clutter of bloated calendar tools [0.1.5, 0.1.6, 0.1.7].

---

## Features

- **Offline & Account-Free:** Runs completely locally with zero internet connection or user account setup required [0.1.7].
- **Full Event Lifecycle (CRUD):** Create, edit, and delete events with fields for title, date, time, location, category, and notes [0.1.8, 0.1.16].
- **Interactive Calendar & List Views:** Browse events by day, week, or month with live UI updates whenever events are added or modified [0.1.8].
- **Event Categorization & Filtering:** Organize events by category (e.g., *School Work*) and filter schedules by category, title keyword, or date range [0.1.8, 0.1.14, 0.1.16].
- **Optional Event Enhancements:** Customize events with color labels and scheduled popup reminders [0.1.8, 0.1.16].
- **Local Persistence:** Automatically saves and loads event data locally so schedules persist safely between sessions [0.1.8, 0.1.10].

---

## Software Architecture & Design Patterns

The system is structured around five core object-oriented design patterns to ensure modularity, extensibility, and clean separation between the UI and domain logic [0.1.10, 0.1.11]:

| Pattern | Implementation | Purpose |
| :--- | :--- | :--- |
| **Factory Method** | `EventFactory` | Encapsulates creation of `IEvent` objects from structured `EventDataInput` form data [0.1.10, 0.1.12]. |
| **Decorator** | `EventDecorator`, `ReminderDecorator`, `ColorLabelDecorator` | Dynamically attaches optional capabilities (reminders and color labels) to base `Event` objects without modifying the core class [0.1.10, 0.1.13]. |
| **Observer** | `EventManager`, `IObserver`, `IObservable`, `ReminderObservable`, `EventObservable` | Automatically updates the WinForms UI when events change and triggers popup notifications when reminder times are reached [0.1.10, 0.1.15]. |
| **Filter** | `IFilter`, `CategoryFilter`, `TitleFilter`, `DateFilter` | Composes modular filtering rules to sort and narrow displayed events by category, keyword, or date range [0.1.10, 0.1.14]. |
| **Two-Phase Termination** | `Terminator`, `NotificationScheduler`, `TaskQueue` | Manages background reminder scheduling cleanly and ensures all events are safely persisted before application shutdown [0.1.10, 0.1.15]. |

---

## Tech Stack

- **Language:** C#
- **Framework:** .NET 8.0 (`net8.0-windows`)
- **UI Toolkit:** Windows Forms (WinForms) [0.1.7]
- **IDE:** Visual Studio 2022

---

## Getting Started

### Prerequisites
- Windows 10 or Windows 11
- [.NET 8.0 SDK](https://microsoft.com)
- Visual Studio 2022 (with the **.NET desktop development** workload installed)

### Running the Application

1. **Clone the repository:**
   ```bash
   git clone https://github.com
   cd Simple-Event-Manager
