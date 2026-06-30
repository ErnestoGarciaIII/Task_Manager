using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace TaskManager
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class TaskStore
    {
        private readonly string _filePath;
        private List<TaskItem> _tasks;

        public TaskStore(string filePath)
        {
            _filePath = filePath;
            _tasks = File.Exists(_filePath)
                ? JsonSerializer.Deserialize<List<TaskItem>>(File.ReadAllText(_filePath)) ?? new List<TaskItem>()
                : new List<TaskItem>();
        }

        public void Save() => File.WriteAllText(_filePath, JsonSerializer.Serialize(_tasks, new JsonSerializerOptions { WriteIndented = true }));

        public TaskItem Add(string title)
        {
            var task = new TaskItem { Id = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1, Title = title };
            _tasks.Add(task);
            Save();
            return task;
        }

        public bool Complete(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;
            task.IsCompleted = true;
            Save();
            return true;
        }

        public bool Delete(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task == null) return false;
            _tasks.Remove(task);
            Save();
            return true;
        }

        public IEnumerable<TaskItem> GetAll() => _tasks.OrderBy(t => t.Id);
    }

    public class Program
    {
        static void Main(string[] args)
        {
            var store = new TaskStore("tasks.json");
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n1) Add  2) List  3) Complete  4) Delete  5) Exit");
                Console.Write("Choice: ");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Title: ");
                        var title = Console.ReadLine() ?? "";
                        var added = store.Add(title);
                        Console.WriteLine($"Added task #{added.Id}");
                        break;
                    case "2":
                        foreach (var t in store.GetAll())
                            Console.WriteLine($"[{(t.IsCompleted ? "x" : " ")}] {t.Id}: {t.Title} ({t.CreatedAt:g})");
                        break;
                    case "3":
                        Console.Write("Id: ");
                        if (int.TryParse(Console.ReadLine(), out int cid))
                            Console.WriteLine(store.Complete(cid) ? "Marked complete." : "Not found.");
                        break;
                    case "4":
                        Console.Write("Id: ");
                        if (int.TryParse(Console.ReadLine(), out int did))
                            Console.WriteLine(store.Delete(did) ? "Deleted." : "Not found.");
                        break;
                    case "5":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}