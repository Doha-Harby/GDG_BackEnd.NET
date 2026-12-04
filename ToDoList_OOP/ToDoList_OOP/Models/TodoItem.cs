
namespace ToDoList_OOP.Models
{
    public class TodoItem
    {
        public string Title { get; set; }
        public bool IsDone { get; set; }
        public int Priority { get; set; }
        public TodoItem(string title, int priority = 1)
        {
            Title = title;
            IsDone = false;
            Priority = priority;
        }
        public void ToggleDone()
        {
            IsDone = !IsDone;
        }
    }
}
