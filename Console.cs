using System;
using System.Collections.Generic;
using System.IO;

namespace TodoApp
{
    class Program
    {
        static List<string> tasks = new List<string>();
        static string filePath = "todos.txt";

        static void Main(string[] args)
        {
            LoadTasks();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== To-Do List ===");
                DisplayTasks();
                Console.WriteLine("\nCommands: (a)dd, (c)omplete, (r)emove, (s)ave & quit, (q)uit without save");
                Console.Write("Choose: ");
                string input = Console.ReadLine()?.ToLower();

                if (input == "a" || input == "add")
                    AddTask();
                else if (input == "c" || input == "complete")
                    CompleteTask();
                else if (input == "r" || input == "remove")
                    RemoveTask();
                else if (input == "s" || input == "save")
                {
                    SaveTasks();
                    Console.WriteLine("Saved! Press any key to exit...");
                    Console.ReadKey();
                    break;
                }
                else if (input == "q" || input == "quit")
                    break;
            }
        }

        static void DisplayTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks yet. Add one!");
                return;
            }

            for (int i = 0; i < tasks.Count; i++)
            {
                string status = tasks[i].StartsWith("[x]") ? "DONE" : "PENDING";
                Console.WriteLine($"{i + 1}. {tasks[i]} ({status})");
            }
        }

        static void AddTask()
        {
            Console.Write("Enter task: ");
            string task = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(task))
                tasks.Add(task);
        }

        static void CompleteTask()
        {
            Console.Write("Enter task number to complete: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= tasks.Count)
                tasks[num - 1] = "[x] " + tasks[num - 1].TrimStart("[x] ".ToCharArray());
        }

        static void RemoveTask()
        {
            Console.Write("Enter task number to remove: ");
            if (int.TryParse(Console.ReadLine(), out int num) && num > 0 && num <= tasks.Count)
                tasks.RemoveAt(num - 1);
        }

        static void LoadTasks()
        {
            if (File.Exists(filePath))
                tasks.AddRange(File.ReadAllLines(filePath));
        }

        static void SaveTasks()
        {
            File.WriteAllLines(filePath, tasks);
        }
    }
}