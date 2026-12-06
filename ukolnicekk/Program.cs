using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

namespace ToDoList
{
    // Třída reprezentující jeden úkol
    public class Task
    {
        public string Description { get; set; } // Popis úkolu
        public bool IsComplete { get; set; }    // Jestli je hotový
        public int Priority { get; set; }       // Priorita (1–3)

        // Konstruktor pro vytvoření úkolu
        public Task(string description, int priority)
        {
            Description = description;
            IsComplete = false; // při vytvoření není hotový
            Priority = priority;
        }

        // Označí úkol jako hotový
        public void CompleteTask()
        {
            IsComplete = true;
        }
    }

    // Třída pro správu seznamu úkolů
    public class ToDoList
    {
        private List<Task> tasks = new List<Task>(); // seznam úkolů
        private string filePath = "ukolnicek.txt";   // soubor pro uložení

        // Konstruktor – načte úkoly ze souboru (pokud existuje)
        public ToDoList()
        {
            if (File.Exists(filePath))
            {
                LoadTasks();
            }
            else
            {
                tasks = new List<Task>();
            }
        }

        // Načtení úkolů ze souboru
        private void LoadTasks()
        {
            tasks = File.ReadAllLines(filePath).Select(line =>
                {
                    var parts = line.Split('|'); // rozdělí řádek podle |

                    var desc = parts.Length > 0 ? parts[0] : string.Empty;
                    var isComplete = parts.Length > 1 && bool.TryParse(parts[1], out var ic) ? ic : false;
                    var priority = parts.Length > 2 && int.TryParse(parts[2], out var p) ? p : 0;

                    // vytvoří nový úkol
                    return new Task(desc, priority) { IsComplete = isComplete };
                }).ToList();
        
            SortTasks(); // seřadí úkoly podle priority
        }

        // Uložení úkolů do souboru
        private void SaveTasks()
        {
            File.WriteAllLines(filePath, tasks.Select(t => $"{t.Description}|{t.IsComplete}|{t.Priority}"));
        }

        // Seřazení úkolů podle priority
        private void SortTasks()
        {
            tasks = tasks.OrderBy(t => t.Priority).ToList();
        }

        // Hlavička aplikace (statistiky)
        private void DisplayHeader()
        {
            int total = tasks.Count; // celkový počet
            int done = tasks.Count(t => t.IsComplete); // hotové úkoly
            int percent = total == 0 ? 0 : (done * 100 / total); // procenta

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=====================================");
            Console.WriteLine("      MOJE ÚKOLY (Procedurální)      ");
            Console.WriteLine("=====================================");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Celkem: {total} | Hotovo: {done} ({percent}%)");

            Console.WriteLine("-------------------------------------");
        }

        // Zobrazení všech úkolů
        public void DisplayTasks()
        {
            DisplayHeader();

            for (int i = 0; i < tasks.Count; i++)
            {
                var task = tasks[i];

                // Nastavení barvy podle dokončení
                Console.ForegroundColor = task.IsComplete ? ConsoleColor.Gray : ConsoleColor.White;
                Console.Write($"{i + 1}. ");

                Console.Write(task.IsComplete ? "[X] " : "[ ] ");

                string priorityText = "";
                ConsoleColor priorityColor = ConsoleColor.White;

                // Nastavení textu a barvy priority
                switch (task.Priority)
                {
                    case 1:
                        priorityText = "(Nízká)";
                        priorityColor = ConsoleColor.Cyan;
                        break;
                    case 2:
                        priorityText = "(Střední)";
                        priorityColor = ConsoleColor.Yellow;
                        break;
                    case 3:
                        priorityText = "(Vysoká)";
                        priorityColor = ConsoleColor.Red;
                        break;
                }

                Console.ForegroundColor = priorityColor;
                Console.Write($"{priorityText} ");

                Console.ForegroundColor = task.IsComplete ? ConsoleColor.DarkGray : priorityColor;
                Console.WriteLine(task.Description);
            }

            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("-------------------------------------");
        }

        // Přidání úkolu
        public void AddTask(Task task)
        {
            tasks.Add(task);
            SortTasks();
            SaveTasks();
        }

        // Označení úkolu jako hotového
        public void CompleteTask(int taskNumber)
        {
            if (taskNumber >= 0 && taskNumber < tasks.Count)
            {
                tasks[taskNumber].CompleteTask();
                SaveTasks();
            }
        }

        // Smazání úkolu
        public void RemoveTask(int taskNumber)
        {
            if (taskNumber >= 0 && taskNumber < tasks.Count)
            {
                tasks.RemoveAt(taskNumber);
                SaveTasks();
            }
        }

        // Úprava úkolu
        public void EditTask(int taskNumber)
        {
            if (taskNumber >= 0 && taskNumber < tasks.Count)
            {
                Console.WriteLine("Zadejte nový popis úkolu:");
                var newDescription = Console.ReadLine() ?? tasks[taskNumber].Description;

                Console.WriteLine("Zadejte novou prioritu úkolu:");
                if (int.TryParse(Console.ReadLine(), out var newPriority))
                {
                    tasks[taskNumber].Description = newDescription;
                    tasks[taskNumber].Priority = newPriority;

                    SortTasks();
                    SaveTasks();
                }
                else
                {
                    Console.WriteLine("Neplatná priorita. Úprava zrušena.");
                }
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            ToDoList toDoList = new ToDoList(); // vytvoření seznamu

            while (true) // nekonečný cyklus aplikace
            {
                Console.Clear();
                toDoList.DisplayTasks();

                // menu
                Console.WriteLine("1. Přidat úkol");
                Console.WriteLine("2. Dokončit úkol");
                Console.WriteLine("3. Zobrazit všechny úkoly");
                Console.WriteLine("4. Upravit úkol");
                Console.WriteLine("5. Odebrat úkol");
                Console.WriteLine("6. Konec");

                var option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        Console.WriteLine("Zadejte popis úkolu:");
                        var description = Console.ReadLine() ?? string.Empty;

                        Console.WriteLine("Zadejte prioritu úkolu:");
                        if (int.TryParse(Console.ReadLine(), out var priority))
                        {
                            toDoList.AddTask(new Task(description, priority));
                        }
                        else
                        {
                            Console.WriteLine("Neplatná priorita. Úkol nebyl přidán.");
                        }
                        Console.Clear();
                        break;

                    case "2":
                        Console.WriteLine("Zde je seznam vašich úkolů:");
                        toDoList.DisplayTasks();

                        Console.WriteLine("Zadejte číslo úkolu k dokončení:");
                        if (int.TryParse(Console.ReadLine(), out var taskNumber))
                        {
                            toDoList.CompleteTask(taskNumber - 1); // -1 protože index začíná od 0
                        }
                        Console.Clear();
                        break;

                    case "3":
                        toDoList.DisplayTasks();
                        Console.ReadLine(); // pauza
                        Console.Clear();
                        break;

                    case "4":
                        Console.WriteLine("Zde je seznam vašich úkolů:");
                        toDoList.DisplayTasks();

                        Console.WriteLine("Zadejte číslo úkolu k úpravě:");
                        if (int.TryParse(Console.ReadLine(), out var editTaskNumber))
                        {
                            toDoList.EditTask(editTaskNumber - 1);
                        }
                        Console.Clear();
                        break;

                    case "5":
                        Console.WriteLine("Zde je seznam vašich úkolů:");
                        toDoList.DisplayTasks();

                        Console.WriteLine("Zadejte číslo úkolu k odebrání:");
                        if (int.TryParse(Console.ReadLine(), out var removeNumber))
                        {
                            toDoList.RemoveTask(removeNumber - 1);
                        }
                        Console.Clear();
                        break;

                    case "6":
                        return; // ukončí program

                    default:
                        Console.WriteLine("Neplatný vstup, zkuste to znovu.");
                        Console.ReadLine();
                        Console.Clear();
                        break;
                }
            }
        }
    }
}