// Name: Gerik A00334022

using System;

class Program
{

    static string[] todoList = new string[10];


    static int taskCount = 0;

    static void Main()
    {
        int choice = 0;


        while (choice != 8)
        {
            Console.Clear();
            DisplayMenu();

            // VALIDATION 
            Console.Write("Enter your choice: ");
            string input = Console.ReadLine();

            // Check if input is empty
            if (input == "")
            {
                Console.WriteLine("Please enter a number.");
                Console.ReadLine();
                continue;
            }


            bool isNumber = int.TryParse(input, out choice);

            if (!isNumber)
            {
                Console.WriteLine("Invalid number! Try 1–6.");
                Console.ReadLine();
                continue;
            }

            if (choice < 1 || choice > 6)
            {
                Console.WriteLine("Choice must be between 1 and 6.");
                Console.ReadLine();
                continue;
            }

            // menu options
            if (choice == 1)
            {
                AddTask();
            }
            else if (choice == 2)
            {
                ViewAllTasks();
            }
            else if (choice == 3)
            {
                MarkTaskComplete();
            }
            else if (choice == 4)
            {
                DeleteTask();
            }
            else if (choice == 5)
            {
                ViewIncompleteTasks();
            }
            else if (choice == 6)
            {
                ExportTasks();
            }
            else if (choice == 7)
            {
                ImportTasks();
            }
        }
    }


    // DISPLAY MENU

    static void DisplayMenu()
    {
        Console.WriteLine("=== TODO List Manager ===");
        Console.WriteLine("1. Add a task");
        Console.WriteLine("2. View all tasks");
        Console.WriteLine("3. Mark task as complete");
        Console.WriteLine("4. Delete a task");
        Console.WriteLine("5. View incomplete tasks only");
        Console.WriteLine("6. Export tasks to txt file");
        Console.WriteLine("7. Import tasks from txt file");
        Console.WriteLine("8. Exit");
    }

    // OPTION 1: ADD TASK

    static void AddTask()
    {
        Console.Clear();

        if (taskCount >= 10)
        {
            Console.WriteLine("Task list is full!");
            Console.ReadLine();
            return;
        }

        Console.Write("Enter new task: ");
        string newTask = Console.ReadLine();


        while (newTask == "")
        {
            Console.Write("Task cannot be empty. Enter again: ");
            newTask = Console.ReadLine();
        }

        todoList[taskCount] = newTask;
        taskCount++;

        Console.WriteLine("Task added successfully!");
        Console.ReadLine();
    }


    // OPTION 2: VIEW ALL TASKS

    static void ViewAllTasks()
    {
        Console.Clear();

        if (taskCount == 0)
        {
            Console.WriteLine("No tasks yet!");
            Console.ReadLine();
            return;
        }

        for (int i = 0; i < taskCount; i++)
        {
            Console.WriteLine((i + 1) + ". " + todoList[i]);
        }

        Console.ReadLine();
    }

    // OPTION 3: MARK TASK COMPLETE

    static void MarkTaskComplete()
    {
        Console.Clear();

        if (taskCount == 0)
        {
            Console.WriteLine("No tasks to complete!");
            Console.ReadLine();
            return;
        }

        ViewAllTasks();

        Console.Write("Enter task number to mark complete: ");
        string input = Console.ReadLine();

        // validate 
        bool isNumber = int.TryParse(input, out int number);

        if (!isNumber)
        {
            Console.WriteLine("Please enter a number.");
            Console.ReadLine();
            return;
        }

        if (number < 1)
        {
            Console.WriteLine("Number must be at least 1.");
            return;
        }

        if (number > taskCount)
        {
            Console.WriteLine("Number is too large.");
            return;
        }

        int index = number - 1;

        if (todoList[index].StartsWith("[DONE]"))
        {
            Console.WriteLine("Task already completed!");
            Console.ReadLine();
            return;
        }

        todoList[index] = "[DONE] " + todoList[index];

        Console.WriteLine("Task marked complete!");
        Console.ReadLine();
    }


    // OPTION 4: DELETE TASK

    static void DeleteTask()
    {
        Console.Clear();

        if (taskCount == 0)
        {
            Console.WriteLine("No tasks to delete!");
            Console.ReadLine();
            return;
        }

        ViewAllTasks();

        Console.Write("Enter task number to delete: ");
        string input = Console.ReadLine();

        bool isNumber = int.TryParse(input, out int number);

        if (!isNumber)
        {
            Console.WriteLine("Please enter a valid number.");
            Console.ReadLine();
            return;
        }

        if (number < 1)
        {
            Console.WriteLine("Number must be 1 or higher.");
            return;
        }

        if (number > taskCount)
        {
            Console.WriteLine("Number is too high.");
            return;
        }

        int index = number - 1;
        // Shift all tasks left
        for (int i = index; i < taskCount - 1; i++)
        {
            todoList[i] = todoList[i + 1];
        }

        taskCount--;

        Console.WriteLine("Task deleted!");
        Console.ReadLine();
    }


    // OPTION 5: VIEW INCOMPLETE TASKS

    static void ViewIncompleteTasks()
    {
        Console.Clear();

        if (taskCount == 0)
        {
            Console.WriteLine("No tasks yet!");
            Console.ReadLine();
            return;
        }

        int counter = 0;

        for (int i = 0; i < taskCount; i++)
        {
            if (!todoList[i].StartsWith("[DONE]"))
            {
                Console.WriteLine((i + 1) + ". " + todoList[i]);
                counter++;
            }
        }

        if (counter == 0)
        {
            Console.WriteLine("All tasks completed! Great job!");
        }

        Console.ReadLine();
    }
    // OPTION 6: EXPORT TASKS TO TXT
    static void ExportTasks()
    {
        Console.Clear();

        if (taskCount == 0)
        {
            Console.WriteLine("Nothing to export!");
            Console.ReadLine();
            return;
        }

        string fileName = "tasks.txt";
        File.WriteAllLines(fileName, todoList);

        Console.WriteLine("Tasks exported to " + fileName);
        Console.ReadLine();
    }

    // OPTION 7: IMPORT TASKS FROM TXT
    static void ImportTasks()
    {
        Console.Clear();

        string fileName = "tasks.txt";
    }
}

     



