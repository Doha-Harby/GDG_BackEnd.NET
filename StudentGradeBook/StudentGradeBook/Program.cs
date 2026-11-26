
List<string> names = new List<string>();
List<int> scores = new List<int>();

while (true)
{
    Console.WriteLine("\n===== Student Grade Book =====");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. List Students");
    Console.WriteLine("3. Calculate Average");
    Console.WriteLine("4. Search Student");
    Console.WriteLine("5. Quit");
    Console.Write("Choose an option: ");

    string choice = Console.ReadLine().Trim();

    if (choice == "1")
    {
        AddStudent(names, scores);
    }
    else if (choice == "2")
    {
        ListStudents(names, scores);
    }
    else if (choice == "3")
    {
        CalculateAverage(scores);
    }
    else if (choice == "4")
    {
        SearchStudent(names, scores);
    }
    else if (choice == "5")
    {
        Console.WriteLine("Goodbye!");
        break;
    }
    else
    {
        Console.WriteLine("Invalid choice. Try again.");
    }
}

static void AddStudent(List<string> names, List<int> scores)
{
    Console.Write("Enter student name: ");
    string name = Console.ReadLine().Trim();

    if (name == "")
    {
        Console.WriteLine("Name cannot be empty!");
        return;
    }

    Console.Write("Enter score (0 - 100): ");
    string input = Console.ReadLine();

    int score;

    if (int.TryParse(input, out score) && score >= 0 && score <= 100)
    {
        names.Add(name);
        scores.Add(score);

        Console.WriteLine("Student added successfully!");
    }
    else
    {
        Console.WriteLine("Invalid score! Score must be between 0 and 100.");
    }
}

static void ListStudents(List<string> names, List<int> scores)
{
    if (names.Count == 0)
    {
        Console.WriteLine("No students found.");
        return;
    }

    Console.WriteLine("\n--- Students List ---");

    for (int i = 0; i < names.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {names[i]} - {scores[i]}");
    }
}

static void CalculateAverage(List<int> scores)
{
    if (scores.Count == 0)
    {
        Console.WriteLine("No scores available.");
        return;
    }

    int sum = 0;

    foreach (int score in scores)
    {
        sum += score;
    }

    double average = (double)sum / scores.Count;

    Console.WriteLine($"Average = {average:F2}");
}

static void SearchStudent(List<string> names, List<int> scores)
{
    Console.Write("Enter student name to search: ");
    string searchName = Console.ReadLine().Trim().ToLower();

    bool found = false;

    for (int i = 0; i < names.Count; i++)
    {
        if (names[i].ToLower().Contains(searchName))
        {
            Console.WriteLine($"Found: {names[i]} - Score: {scores[i]}");
            found = true;
        }
    }

    if (!found)
    {
        Console.WriteLine("Student not found.");
    }
}
