// See https://aka.ms/new-console-template for more information

using System.Text.Json;
using System.Text.Json.Serialization;


namespace ToDoListMain
{
    class ToDoListMain
    {
        public class ToDoItem
        {
            [JsonInclude] private string status;
            [JsonInclude] private string description;
            [JsonInclude] private int id;
            [JsonInclude] private DateTime createdAt;
            [JsonInclude] private DateTime updatedAt;
            
            public ToDoItem() {}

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
            
            public int GetId()
            {
                return id;
            }

            public int SetId(int id)
            {
                this.id = id;
                return id;
            }

            public DateTime GetUpdatedAt()
            {
                this.updatedAt = DateTime.Now;
                return updatedAt;
            }
            
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to your To Do List manager!");
            List<ToDoItem> items = LoadTaskFromFile();
            string option = default;
            
            while(option?.ToLower() != "e")
            {
                ChooseOperation();
                option = Console.ReadLine();
                if (option == "1")
                {
                    AddTask(items);
                    SaveTaskToFile(items);
                }

                if (option == "2")
                {
                    ChangeTask(items);
                    SaveTaskToFile(items);
                }
                if (option == "3")
                {
                    DeleteTask(items);
                    SaveTaskToFile(items);
                }
            }
        }

        static void ChooseOperation()
        {
            Console.WriteLine("What would you like to do?\n" + 
                              "Type 1 to add a new task.\n" +
                              "Type 2 to update a task. \n" +
                              "Type 3 to delete a task. \n" +
                              "Type e if you would like to stop.");
        }

        static void AddTask(List<ToDoItem> item)
        {
            Console.Write("Enter a status (todo / inProgress / completed): ");
            string status= Console.ReadLine();
                    
            Console.Write("Enter a description: ");
            string description = Console.ReadLine();
                    
            int id = item.Count + 1;
                    
            ToDoItem newItem = new ToDoItem(status, description, id);
            item.Add(newItem);
                    
            Console.WriteLine($"A new task with the id:{id} has been added to the list.");
        }

        static void ChangeTask(List<ToDoItem> items)
        {
            Console.WriteLine("Which task would you like to update?");
                    int taskToUpdateId = Convert.ToInt32(Console.ReadLine());
                    
                    ToDoItem item = items.FirstOrDefault(x => x.GetId() == taskToUpdateId);
                    
                    if (item == null)
                    {
                        Console.WriteLine($"This task doesn't exist. You have only {items.Count} tasks.");
                    }
                    else
                    {
                        Console.WriteLine($"What would you like to update at task  {taskToUpdateId}?\n" +
                                          $"Type 1 for the status.\n" +
                                          $"Type 2 for the description.\n" +
                                          $"Type e to go back");
                        string option = Console.ReadLine();
                        while (option == "1")
                        {
                            UpdateStatus(item);
                            option = "0";
                        }

                        if (option == "2")
                        {
                            UpdateDescription(item);
                            
                        }

                        if (option.ToLower() == "e")
                        {
                            Console.WriteLine("No changes has been made.");
                        }
                        
                    }
        }

        static void UpdateStatus(ToDoItem item)
        {
            Console.WriteLine("What is the status of the task? todo / inProgress / completed");
            string newStatus = Console.ReadLine();
            if (newStatus != "todo" && newStatus != "inProgress" && newStatus != "completed")
            {  
                Console.WriteLine("The status is incorrect.");
            }
                            
            item.UpdateStatus(newStatus);
            item.GetUpdatedAt();
            
        }

        static void UpdateDescription(ToDoItem item)
        {
            Console.WriteLine("Change the description of the task.");
            string newDescription= Console.ReadLine();
            
            while (string.IsNullOrEmpty(newDescription))
            {
                Console.WriteLine("The task must have a description!");
            }
            
            item.UpdateDescription(newDescription);
            item.GetUpdatedAt();
            
            Console.WriteLine("The description has been updated.");
        }

        static void DeleteTask(List<ToDoItem> items)
        {
            Console.WriteLine("Which task would you like to delete?");
            int taskToDelete = Convert.ToInt32(Console.ReadLine());
            ToDoItem itemToDelete = items.FirstOrDefault(x => x.GetId() == taskToDelete);
            if (itemToDelete == null)
            {
                Console.WriteLine($"This task doesn't exist. You have only {items.Count} tasks.");
            }

            else
            {
                items.Remove(itemToDelete);
                int newId = 1;
                foreach (var item in items)
                {
                    item.SetId(newId);
                    newId++;
                }
                Console.WriteLine("Task has been deleted");
            }
        }

        static void SaveTaskToFile(List<ToDoItem> items)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(items, options);
            File.WriteAllText("task.json", json);
        }

        static List<ToDoItem> LoadTaskFromFile()
        {
            if (File.Exists(@"task.json"))
            {
                string json = File.ReadAllText(@"task.json");
                return JsonSerializer.Deserialize<List<ToDoItem>>(json);
            }
            else
            {
                return new List<ToDoItem>();
            }
        }
    }
    
}