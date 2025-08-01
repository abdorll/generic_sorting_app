# 🧠 Intelligent Generic Sorting Application: A Console App (with Extensible Architecture)

## 📌 Overview
This project is a C# console-based application that organizes and sorts tasks based on different user-defined criteria such as due dates, priority, and task length. It simulates a real-world productivity assistant with extensibility in mind.

## ⚙️ Prerequisites

Before running the application or tests, ensure you have:

- [.NET 9.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0) or later installed.
- Visual Studio 2022+ or VS Code with the C# extension.

To verify, run:

```bash
dotnet --version
```
Should output something like: 9.0.xxx


## ⚙️ Prerequisites
Install the following dependencies via NuGet before running:
```
dotnet add package xunit
dotnet add package xunit.runner.visualstudio
dotnet add package Microsoft.NET.Test.Sdk
```

## 📂 Project Structure
```
SortingApp/
├── 📂 Demos/
│ └── 📄 SortDemo.cs # Demonstrates sorting logic in action
│
├── 📂 Models/
│ ├── 📄 Person.cs # Model representing a person with attributes like Name, Age
│ └── 📄 TaskItem.cs # Model representing a task with priority and description
│
├── 📂 Services/
│ ├── 📄 Logger.cs # Handles logging of sorting activity and errors
│ └── 📄 Sorter.cs # Contains generic sorting algorithm logic
│
├── 📂 Utilities/
│ └── 📄 Comparators.cs # Custom IComparer implementations for various models
│
├── 📄 Program.cs # Entry point for running the application
└── 📄 SortingApp.csproj # Project configuration file

SortingApp.Tests/
└── 📄 SorterTests.cs # Unit tests for verifying the sorting logic
```

## 🧠 Core Intuition and Design
This project emphasizes separation of concerns using a modular architecture:
- **Model-Driven Design**: Each task is represented by a `Task` model with rich attributes.
- **Strategy Pattern** for sorting: Sorting logic is abstracted via comparators.
- **Logger Utility**: Every process step logs info to ensure transparency.
- **Date Formatting Localization**: Dates are printed in `DD-MM-YYYY` format for clarity.
- **Unit Testing with xUnit**: Validates sorting behavior for various criteria.


## 🚀 Features
- ✅ Sort tasks by due date, priority, or title length
- ✅ Logging of task sorting process
- ✅ Friendly emoji-enhanced console output
- ✅ Unit-tested sorting logic with xUnit
- ✅ Fully formatted dates (DD-MM-YYYY)


## ⚙️ How to Run
1. Clone the repository
```bash
git clone https://github.com/CSC-UNILAG/generic-sorting-algorithm-abdorll.git
cd SortingApp

dotnet run --project SortingApp
```
## 📌 Sample Output
```bash
  🚀 Starting SortingApp...
ℹ️  📝 Sorting tasks by tag count (ascending)...
✅ ✅ Sorting completed!
✅ Exercise | Priority: 2 | Tags: Routine
✅ Study Algorithms | Priority: 1 | Tags: Personal, Learning
✅ Complete Project | Priority: 3 | Tags: Work, Urgent, Busy
ℹ️
📅 Sorting tasks by due date...
✅ ✅ Sorting completed!
🗓️ Complete Project – Due: 31-07-2025
🗓️ Exercise – Due: 01-08-2025
🗓️ Study Algorithms – Due: 02-08-2025
ℹ️  
🧠 Sorting people by creativity score...
✅ ✅ Sorting completed!
🎨 Yusuf – Creativity: 5 | Skills: Python, AI
🎨 Ali – Creativity: 4 | Skills: Java, Flutter
🎨 Zainab – Creativity: 3 | Skills: C#, LINQ
ℹ️
🧓 Sorting people by age descending...
✅ ✅ Sorting completed!
👴 Ali – Age: 24
👴 Yusuf – Age: 22
👴 Zainab – Age: 20
ℹ️  🏁 Done!
```

## 🧪 Testing Philosophy
Unit tests are located in the `SortingApp.Tests` directory.

### Testing Framework: xUnit.net v2.8.2+
### How to Run Tests
From the root directory (cd to `SortingApp.Tests`), execute:
````
dotnet test
`````
### Sample Output:
```
Restore complete (1.8s)
SortingApp succeeded (0.9s)
SortingApp.Tests succeeded (0.8s)
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v2.8.2+699d445a1a (64-bit .NET 9.0.6)
[xUnit.net 00:00:00.26]   Discovering: SortingApp.Tests
[xUnit.net 00:00:00.37]   Discovered:  SortingApp.Tests
[xUnit.net 00:00:00.37]   Starting:    SortingApp.Tests
✅ Sorting completed!
✅ Sorting completed!
✅ Sorting completed!
✅ Sorting completed!
[xUnit.net 00:00:00.59]   Finished:    SortingApp.Tests

Test summary: total: 4, failed: 0, succeeded: 4, skipped: 0, duration: 3.3s

```




## 📚 Key Learnings
- Implemented a real-world application of sorting algorithms using C#
- Applied software engineering principles like modularity and testability
- Improved understanding of comparators, delegates, and strategy pattern
- Practiced writing clean and maintainable code


## 🔮 Potential Improvements
- Add user input via console
- Store tasks in a local file or database
- Implement GUI version using WinForms/WPF

## 🙋 Author

**Abdullah Opadeji**  
👨‍💻 Computer Science Student, University of Lagos  
🌍 Passionate about building real-world apps with Flutter and C#  
📫 [LinkedIn](https://www.linkedin.com/in/abdullah-opadeji-06385b20b/) | [GitHub](https://github.com/abdorll)



[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/Wt7_7Z4c)
