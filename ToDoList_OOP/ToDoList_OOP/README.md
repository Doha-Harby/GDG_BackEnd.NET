
# Todo Console Application

A simple To-Do Console Application built using C# and .NET.

## Features

- Add new tasks.
- Display all tasks.
- Mark tasks as completed.
- Assign priority to each task.
- Save tasks automatically using JSON.
- Load previously saved tasks when restarting the application.
- In-memory caching to reduce unnecessary file reads.

## Technologies Used

- C#
- .NET
- System.Text.Json
- File Handling
- Object-Oriented Programming
- In-Memory Caching

## Project Structure

TodoApp/
│
├── Models/
│   └── TodoItem.cs
│
├── Services/
│   ├── TodoList.cs
│   └── TodoFileStorage.cs
│
├── Program.cs
├── todos.json
└── README.md

## How to Run

1. Clone the repository:

   git clone YOUR_REPOSITORY_URL

2. Navigate to the project folder:

   cd TodoApp

3. Run the application:

   dotnet run

## Priority Levels

- 1 = Low
- 2 = Medium
- 3 = High

## Data Storage

Tasks are stored in a JSON file named `todos.json`.

The application loads existing tasks when it starts and saves changes automatically.

An in-memory cache is used to avoid reading the JSON file repeatedly.

## Author

Your Name