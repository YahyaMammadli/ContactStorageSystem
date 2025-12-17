using System.Text;
using CContactStorageSystem;


namespace CContactStorage
{
    

    

    class Program
    {
        static void DisplayMenu()
        {
            Console.Write("MENU:\n");
            Console.Write("1 - Show all contacts (sorted)\n");
            Console.Write("2 - Add contact\n");
            Console.Write("3 - Save data\n");
            Console.Write("4 - Search contact by name\n");
            Console.Write("0 - Exit\n");
        }










        static void Main()
        {
            

            Console.Write("=== Contact Storage ===\n");
            Console.Write("Contact management application\n\n");

            ContactStorage storage = new ContactStorage();

            bool running = true;

            while (running)
            {
                DisplayMenu();
                
                Console.Write("Select action => ");

                string input = Console.ReadLine();
                
                int choice;

                if (!int.TryParse(input, out choice))
                {
                    Console.Write("Please enter a number\n\n");
                    continue;
                }

                if (choice == 0)
                {
                    Console.Write("Saving data before exit...\n");
                    
                    storage.SaveContacts();

                    
                    Console.Write("Goodbye!\n");
                    
                    running = false;
                
                }

                else if (choice == 1)
                {
                    storage.ShowAllContacts();
                    
                    Console.Write("\n");
                }

                else if (choice == 2)
                {
                    storage.AddContact();
                    
                    Console.Write("\n");
                }

                else if (choice == 3)
                {
                    storage.SaveContacts();
                    
                    Console.Write("\n");
                }

                else if (choice == 4)
                {
                    storage.SearchContact();
                    
                    Console.Write("\n");
                }

                else
                {
                    Console.Write("Invalid choice! Try again\n\n");
                }

            }
        
        }

    }
}