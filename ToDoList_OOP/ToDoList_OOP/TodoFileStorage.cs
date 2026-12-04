using System.Text.Json;
using ToDoList_OOP.Models;

namespace ToDoList_OOP
{
    public class TodoFileStorage
    {
        private readonly string _filePath;

        private List<TodoItem>? _cachedItems;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true
        };

        public TodoFileStorage(string filePath)
        {
            _filePath = filePath;
        }

        public List<TodoItem> LoadItems()
        {
            if (_cachedItems != null)
            {
                return _cachedItems;
            }

            if (!File.Exists(_filePath))
            {
                _cachedItems = new List<TodoItem>();
                return _cachedItems;
            }

            string json = File.ReadAllText(_filePath);

            _cachedItems =
                JsonSerializer.Deserialize<List<TodoItem>>(json)
                ?? new List<TodoItem>();

            return _cachedItems;
        }

        public void SaveItems(List<TodoItem> items)
        {
            _cachedItems = items;

            string json = JsonSerializer.Serialize(
                items,
                _jsonOptions
            );

            File.WriteAllText(_filePath, json);
        }
    }
}
