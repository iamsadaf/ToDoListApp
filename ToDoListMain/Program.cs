// See https://aka.ms/new-console-template for more information

using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace ToDoListMain
{
    class ToDoListMain
    {
        public class ToDoItem
        {
            private string status;
            private string description;
            private int id;
            private DateTime createdAt;
            private DateTime updatedAt;
            

            public ToDoItem(string status, string description, int id)
            {
                this.status = status;
                this.description = description;
                this.id = id;
                this.createdAt = DateTime.Now;
                this.updatedAt = createdAt;
                
            }

            public void UpdateStatus(string status)
            {
                this.status = status;
                this.updatedAt = DateTime.Now;
            }

            public void UpdateDescription(string description)
            {
                this.description = description;
                updatedAt = DateTime.Now;
            }
        }
        static void Main(string[] args)
        {
            List<ToDoItem> items= new List<ToDoItem>();
            string option = default;
            MainOptions(option);
            while(option?.ToLower() != "e")
            {
                option = Console.ReadLine();
                if (option == "1")
                {
                    AddTask(items);
                }

                if (option == "2")
                {
                    Console.WriteLine("Which task would you like to update?");
                    int taskToUpdateId = Convert.ToInt32(Console.ReadLine());
                    
                    ToDoItem item = items.FirstOrDefault(i => i.Id == taskToUpdateId);
                    if (items[taskToUpdateId] == null)
                    {
                        Console.WriteLine($"This task doesn't exist. You have only {items.Count} tasks.");
                    }
                    else
                    {
                        Console.WriteLine($"What would you like to update at task  {taskToUpdateId}?\n" +
                                          $"Type 1 for the status.\n" +
                                          $"Type 2 for the description.\n" +
                                          $"Type e to go back");
                        option = Console.ReadLine();
                        while (option == "1")
                        {
                            Console.WriteLine("What is the status of the task?");
                            string newStatus = Console.ReadLine();
                            if (newStatus != "todo" && newStatus != "inProgress" && newStatus != "completed")
                            {  
                                Console.WriteLine("The status is incorrect.");
                            }
                            
                            item.UpdateStatus(newStatus);
                            option = "0";
                        }

                        if (option == "2")
                        {
                            Console.WriteLine("Change the description of the task.");
                            string description = Console.ReadLine();
                            while (string.IsNullOrEmpty(description))
                            {
                                Console.WriteLine("Would you like to delete the task? \n" +
                                                  "Type 1 if yes \n");
                                option = Console.ReadLine();
                                if (option == "1")
                                {
                                    items.Remove(items[taskToUpdateId]);
                                }
                            }
                        }
                        
                    }
            }
                if (option == "3")
                {
                    Console.WriteLine("Which task would you like to delete?");
                    int taskToDelete = Convert.ToInt32(Console.ReadLine());
                    items.RemoveAt(taskToDelete);
                }
                
            }
        }

        static void MainOptions(string option)
        {
            Console.WriteLine("Welcome to your To Do List manager! \n  " +
                              "What would you like to do?\n " + 
                              "Type 1 to add a new task.\n " +
                              "Type 2 to update a task. \n " +
                              "Type 3 to delete a task. \n " +
                              "Type e if you would like to stop.");
            option = Console.ReadLine();
        }

        static void AddTask(List<ToDoItem> item)
        {
            Console.Write("Enter a status: ");
            string status= Console.ReadLine();
                    
            Console.Write("Enter a description: ");
            string description = Console.ReadLine();
                    
            int id = items.Count + 1;
                    
            ToDoItem newItem = new ToDoItem(status, description, id);
            items.Add(newItem);
                    
            Console.WriteLine($"A new task with the {id} has been added to the list.");
        }
    }
}