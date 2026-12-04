using ToDoList_OOP.Models;

namespace ToDoList_OOP
{

    public class TodoList
    {
        private readonly List<TodoItem> _items;
        private readonly TodoFileStorage _storage;

        public TodoList(TodoFileStorage storage)
        {
            _storage = storage;
            _items = _storage.LoadItems();
        }

        public void Add(string title, int priority)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Task title cannot be empty.");
                return;
            }

            if (priority < 1 || priority > 3)
            {
                Console.WriteLine("Priority must be between 1 and 3.");
                return;
            }

            _items.Add(new TodoItem(title, priority));

            _storage.SaveItems(_items);

            Console.WriteLine("Task added successfully!");
        }

        public void ToggleDone(int taskNumber)
        {
            int index = taskNumber - 1;

            if (index < 0 || index >= _items.Count)
            {
                Console.WriteLine("Invalid task number.");
                return;
            }

            _items[index].ToggleDone();

            _storage.SaveItems(_items);

            Console.WriteLine("Task completed successfully!");
        }

        public void ShowAll()
        {
            if (_items.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            for (int i = 0; i < _items.Count; i++)
            {
                TodoItem item = _items[i];

                string status = item.IsDone ? "x" : " ";

                Console.WriteLine(
                    $"{i + 1}. [{status}] {item.Title} | Priority: {item.Priority}"
                );
            }
        }
    }
}
