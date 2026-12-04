
using ToDoList_OOP;

string filePath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "todos.json"
);

TodoFileStorage storage = new TodoFileStorage(filePath);

TodoList todoList = new TodoList(storage);

bool isRunning = true;

while (isRunning)
{
    Console.WriteLine("\n===== TODO APP =====");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. Show All Tasks");
    Console.WriteLine("3. Toggle Task Status");
    Console.WriteLine("4. Exit");

    Console.Write("\nChoose an option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Enter task title: ");
            string? title = Console.ReadLine();

            Console.Write("Enter priority (1 = Low, 2 = Medium, 3 = High): ");

            if (int.TryParse(Console.ReadLine(), out int priority))
            {
                todoList.Add(title ?? "", priority);
            }
            else
            {
                Console.WriteLine("Invalid priority.");
            }

            break;

        case "2":
            todoList.ShowAll();
            break;

        case "3":
            Console.Write("Enter task number: ");

            if (int.TryParse(Console.ReadLine(), out int taskNumber))
            {
                todoList.ToggleDone(taskNumber);
            }
            else
            {
                Console.WriteLine("Invalid task number.");
            }

            break;

        case "4":
            isRunning = false;
            Console.WriteLine("Goodbye!");
            break;

        default:
            Console.WriteLine("Invalid option. Try again.");
            break;
    }
}