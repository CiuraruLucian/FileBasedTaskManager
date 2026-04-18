using System;
using System.IO; // gives access to file operations Like ReadAllText, AppendAllText

namespace Simple_File_Based_Task_Manager
{
    public class Program
    {
        static string filePath = "tasks.txt";
        static void Main(string[] args)
        {
            // Infinite Loop -> keeps the program running until user chooses Exit
            while (true)
            {
                Console.WriteLine("\n1. Add Task");
                Console.WriteLine("2. View Tasks");
                Console.WriteLine("3. Exit");

                Console.WriteLine("Choose: ");
                string choice = Console.ReadLine(); // user input (cam be anything)
                // Decide what to do based on user input
                switch (choice)
                {
                    case "1":
                        AddTask(); // call method to add a task
                        break;
                    case "2":
                        ViewTasks(); // call method to display tasks
                        break;
                    case "3":
                        return; // exits the program completely
                    default:
                        // Handles invalid input (e.g. "abc", "5")
                        Console.WriteLine("Invalid Choice. Please enter : 1, 2 or 3.");
                        break;
                }
            }
        }
        static void AddTask()
        {
            Console.WriteLine("Enter task: ");
            string task = Console.ReadLine(); // user enters task text

            try
            {
                // Append text to file (creates file if it doesn't exist)
                // Environment.NewLine ensures each task goes on a new line
                File.AppendAllText(filePath, task + Environment.NewLine);

                Console.WriteLine("Task saved.");
            }
            catch(UnauthorizedAccessException)
            {
                // Happens if program doesn't have permission to write to file
                Console.WriteLine("Permission denied.");
            }
            catch ( IOException ex )
            {
                // Handles general file-related errors (file Locked, disk issues, etc. )
                Console.WriteLine($"File error: { ex.Message}");
            }
        }
        static void ViewTasks()
        {
            try
            {
                // Check if file exists before trying to read it
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("No tasks found.");
                    return; //exit method early
                }
                // Read all lines from file into an array
                string[] tasks = File.ReadAllLines(filePath);
                Console.WriteLine("\n Tasks: ");

                // Loop through each task and print it
                foreach (var task in tasks)
                {
                    Console.WriteLine("- " + task);
                }
            }
            catch (Exception ex)
            {
                // fallback catch for any unexpected errors
                Console.WriteLine($"Error reading file : {ex.Message}");
            }
        }
    }
}
