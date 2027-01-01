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
                Console.WriteLine("===Highway to Done===");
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
                            Console.WriteLine("invalid priority. Choose 1, 2 or 3.");
                        }



                        Task newTask = new Task();

                        newTask.Title = title;
                        newTask.Description = description;
                        newTask.Priority = (Priority)priority;

                        taskManager.AddTask(newTask);

                        Console.WriteLine("Task created successfully!");
                        break;


                    case "2":
                        Console.WriteLine("Show tasks");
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




