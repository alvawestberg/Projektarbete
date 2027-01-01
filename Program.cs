using System;
using HighwaytoDone_projektgrupp1.Models;
using HighwaytoDone_projektgrupp1.Services;
using Task = HighwaytoDone_projektgrupp1.Models.Task;

namespace HighwaytoDone_projektgrupp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TaskManager taskManager = new TaskManager();

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Highway to Done ===");
                Console.WriteLine("1. Create task");
                Console.WriteLine("2. Show tasks");
                Console.WriteLine("0. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter title: ");
                        string title = Console.ReadLine() ?? "";

                        Console.Write("Enter description: ");
                        string description = Console.ReadLine() ?? "";
                        Console.WriteLine("Choose priority:");
                        Console.WriteLine("1. Low");
                        Console.WriteLine("2. Medium");
                        Console.WriteLine("3. High");

                        int priority;

                        while (!int.TryParse(Console.ReadLine(), out priority)
                               || priority < 1 || priority > 3)
                        {
                            Console.WriteLine("Invalid priority. Choose 1, 2 or 3.");
                        }

                        Console.WriteLine("Choose category:");
                        Console.WriteLine("1. Tickets");
                        Console.WriteLine("2. Travel");
                        Console.WriteLine("3. Other");

                        int category;

                        while (!int.TryParse(Console.ReadLine(), out category)
                             || category < 1 || category > 3)
                        {
                            Console.WriteLine("Invalid category. Choose 1, 2 or 3.");
                        }

                        Console.Write("Enter deadline (yyyy-MM-dd) or press Enter to skip: ");

                        DateTime? deadline = null;
                        string deadlineInput = Console.ReadLine() ?? "";

                        while (deadlineInput != "")
                        {
                            if (DateTime.TryParseExact(deadlineInput, "yyyy-MM-dd",

                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None,
                            out DateTime date))
                            {
                                deadline = date;
                                break;
                            }

                            Console.Write("Invalid date. Try again or press Enter to skip: ");
                            deadlineInput = Console.ReadLine() ?? "";
                        }

                        Task newTask = new Task();

                        newTask.Title = title;
                        newTask.Description = description;
                        newTask.Priority = (Priority)priority;
                        newTask.Category = (Category)category;
                        newTask.Deadline = deadline;

                        taskManager.AddTask(newTask);

                        Console.WriteLine("Task created successfully!");
                        break;


                    case "2":
                        Console.WriteLine("==All tasks===");

                        if (taskManager.GetTasks().Count == 0)
                        {
                            Console.WriteLine("No tasks found.");
                        }
                        else
                        {
                            foreach (Task task in taskManager.GetTasks())
                            {
                                Console.WriteLine($"ID: {task.Id}");
                                Console.WriteLine($"Title: {task.Title}");
                                Console.WriteLine($"Description: {task.Description}");
                                Console.WriteLine($"Priority: {task.Priority}");
                                Console.WriteLine($"Category: {task.Category}");
                                Console.WriteLine($"Status: {task.Status}");
                                Console.WriteLine($"Deadline: {task.Deadline?.ToString("yyyy-MM-dd") ?? "No deadline"}");
                                Console.WriteLine("--------------------");
                            }
                        }
                    break;
                    case "0":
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




