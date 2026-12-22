# Simple Event Management System

A lightweight, offline desktop calendar and event management application built with **C#** and **.NET 8.0 WinForms**. Developed as a software architecture project for **SWENG 421**, this application provides an intuitive, account-free way for students and busy professionals to organize daily schedules, categorize events, and receive timely reminders without the clutter of bloated calendar tools.

---

## Features

- **Offline & Account-Free:** Runs completely locally with zero internet connection or user account setup required.
- **Full Event Lifecycle (CRUD):** Create, edit, and delete events with fields for title, date, time, location, category, and notes.
- **Interactive Calendar & List Views:** Browse events by day, week, or month with live UI updates whenever events are added or modified.
- **Event Categorization & Filtering:** Organize events by category (e.g., *School Work*) and filter schedules by category, title keyword, or date range.
- **Optional Event Enhancements:** Customize events with color labels and scheduled popup reminders.
- **Local Persistence:** Automatically saves and loads event data locally so schedules persist safely between sessions.

---

## Software Architecture & Design Patterns

The system is structured around five core object-oriented design patterns to ensure modularity, extensibility, and clean separation between the UI and domain logic:

| Pattern | Implementation | Purpose |
| :--- | :--- | :--- |
| **Factory Method** | `EventFactory` | Encapsulates creation of `IEvent` objects from structured `EventDataInput` form data. |
| **Decorator** | `EventDecorator`, `ReminderDecorator`, `ColorLabelDecorator` | Dynamically attaches optional capabilities (reminders and color labels) to base `Event` objects without modifying the core class. |
| **Observer** | `EventManager`, `IObserver`, `IObservable`, `ReminderObservable`, `EventObservable` | Automatically updates the WinForms UI when events change and triggers popup notifications when reminder times are reached. |
| **Filter** | `IFilter`, `CategoryFilter`, `TitleFilter`, `DateFilter` | Composes modular filtering rules to sort and narrow displayed events by category, keyword, or date range. |
| **Two-Phase Termination** | `Terminator`, `NotificationScheduler`, `TaskQueue` | Manages background reminder scheduling cleanly and ensures all events are safely persisted before application shutdown. |

---

## Tech Stack

- **Language:** C#
- **Framework:** .NET 8.0 (`net8.0-windows`)
- **UI Toolkit:** Windows Forms (WinForms)
- **IDE:** Visual Studio 2022

---

## Getting Started

### Prerequisites
- Windows 10 or Windows 11
- .NET 8.0 SDK
- Visual Studio 2022 (with the **.NET desktop development** workload installed)

### Running the Application

1. **Clone the repository:**

       git clone https://github.com
       cd Simple-Event-Manager

2. **Open the solution:**
   Double-click `FinalProjectGUI.sln` to open the project in Visual Studio.

3. **Build and Run:**
   Press **`F5`** (or click **Start**) in Visual Studio to build and launch the application.

*Alternatively, run directly from the terminal:*

    dotnet run --project FinalProjectGUI/FinalProjectGUI.csproj

---

## Contributors

- **Corey Rinda**
- **Matthew James**
- **Zachary Schrimmel**
