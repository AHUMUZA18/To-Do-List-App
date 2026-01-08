using System;
using System.Reflection;
namespace ToDoListApp
{
    class Program
    {
        static List<Task> Tasks = new List<Task>(); // new list to store all the tasks the user creates
        static void Main(string[] args)
        {
            

            bool running = true;

            while (running) 
            {
                Console.Clear();
                // main menu loop 

                Console.WriteLine("======Main Menu========");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("-----------------------------------");
                Console.WriteLine("1. Add a task");
                Console.WriteLine("2. View tasks");
                Console.WriteLine("3. Mark a task as completed");
                Console.WriteLine("4. Delete a task");
                Console.WriteLine("5. Exit");
                Console.WriteLine("-----------------------------------");
                Console.ForegroundColor= ConsoleColor.White;
                Console.WriteLine("Choose an option");

                string userInput = Console.ReadLine(); // reading user input

                // switch statement for the option the user picks
                switch (userInput) 
                {
                        case "1":
                        AddTask();
                        Console.WriteLine("Press ENTER to continue...");
                        Console.ReadLine();

                        break;

                        case "2":
                        ViewTasks();
                        Console.WriteLine("Press ENTER to continue...");
                        Console.ReadLine();

                        break;

                        case "3":
                        CompleteTask();
                        Console.WriteLine("Press ENTER to continue...");
                        Console.ReadLine();

                        break;

                        case "4":
                        DeleteTask();
                        Console.WriteLine("Press ENTER to continue...");
                        Console.ReadLine();

                        break;
                        case "5":
                        running = false;
                        Console.WriteLine("Press ENTER to continue...");
                        Console.ReadLine();

                        break;
                        
                        default:
                        Console.WriteLine("Wrong input, please try again");
                        Console.WriteLine("Press ENTER to continue...");
                        Console.ReadLine();

                        break;

                }
               
            }

            
        }
        public static void AddTask()
        {
            Console.WriteLine("Please provide a description");
            string answer = Console.ReadLine();
            Task task1 = new Task(answer);
            Tasks.Add(task1);

            
        }
        public static void ViewTasks()
        {
            for (int i = 0; i < Tasks.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Tasks[i].GetDisplayText()}");
            }
        }
        public static void CompleteTask()
        {
            Console.WriteLine("Enter task Number");
            int answer = Convert.ToInt32(Console.ReadLine());

            if (answer < 1 || answer > Tasks.Count)
            {
                Console.WriteLine("Error");
            }
            else
            {
               int index = answer - 1;

                Task selectedTask = Tasks[index];
                selectedTask.MarkAsCompleted();
                Console.WriteLine("Task is complete");
            }

            
            
        }
        public static void DeleteTask()
        {
            Console.WriteLine("Enter task number");
            int answer = Convert.ToInt32(Console.ReadLine());
            
            if (answer > 0 && answer <= Tasks.Count)
            {
                int index = answer - 1;

                Task chosentask = Tasks[index];
                Tasks.Remove(chosentask);
                Console.WriteLine($"Task at number {answer} has been deleted!!");
            }
            else
            {
                Console.WriteLine("Invalid number");
            }
            
            
        }
    }
    class Task
    {
        // 1. Properties = the data the Task stores
        public string Description { get; set; }
        public bool Iscomplete { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // 2. Constructors = (runs when you create a new Task)
        public Task(string description)
        {
            Description = description;   // every new task starts incomplete
            Iscomplete = false;          // automatically timestamped
            CreatedAt = DateTime.Now;

        }

        // 3. METHODS = (what the Task can do)

        // Mark the Task as completed
        public void MarkAsCompleted()
        {
            Iscomplete = true;
        }

        // Return a formatted string for displaying the task
        public string GetDisplayText()
        {
            string status = Iscomplete ? "[X]" : "[ ]";
            return $"{status} {Description} (added on {CreatedAt})";
        }
   
    }
}