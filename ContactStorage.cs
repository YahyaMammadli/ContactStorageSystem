using CContact;
using System.Text.Json;

namespace CContactStorageSystem
{




    interface ILoger
    {
        void Log(string message);
    }



    class ContactStorage : ILoger
    {
        private List<Contact> contacts;
        private string dataFilePath;
        private string logFilePath;





        


        public ContactStorage()
        {
            dataFilePath = "contacts.json";
            logFilePath = "log.txt";
            contacts = new List<Contact>();
            LoadContacts();
        }

        private void LoadContacts()
        {
            if (File.Exists(dataFilePath))
            {
                string json = File.ReadAllText(dataFilePath);

                List<Contact> loadedContacts = JsonSerializer.Deserialize<List<Contact>>(json);

                if (loadedContacts != null)
                {
                    contacts = loadedContacts;
                    ((ILoger)this).Log($"Loaded {contacts.Count} contacts from file");
                }

                else
                {
                    contacts = new List<Contact>();
                    ((ILoger)this).Log("File was empty or corrupted! Created empty list");
                }
            }

            else
            {
                ((ILoger)this).Log("File not found! Created empty list");
            }
        }

        public void SaveContacts()
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            string json = JsonSerializer.Serialize(contacts, options);
            File.WriteAllText(dataFilePath, json);

            ((ILoger)this).Log($"Saved {contacts.Count} contacts to file");
            Console.Write("Data saved successfully!\n");
        }

        public void AddContact()
        {
            Console.Write("Enter name => ");

            string name = Console.ReadLine();

            string phone;
            
            bool validPhone = false;

            do
            {
                Console.Write("Enter phone (only numbers and +) => ");
                phone = Console.ReadLine();

                validPhone = phone.All(c => char.IsDigit(c) || c == '+' || c == ' ' || c == '-' || c == '(' || c == ')');

                if (!validPhone)
                {
                    Console.Write("Invalid phone number! Use only numbers, spaces, -, (, ) and +\n");
                }


            } while (!validPhone);

            string favoriteInput;
            
            bool validInput = false;

            do
            {
                Console.Write("Add to favorites? (y/n) => ");
            
                favoriteInput = Console.ReadLine().ToLower();

                validInput = favoriteInput == "y" || favoriteInput == "n";

                if (!validInput)
                {
                    Console.Write("Invalid input! Please enter 'y' or 'n'\n");
                }

            } while (!validInput);

            bool isFavorite = favoriteInput == "y";

            Contact newContact = new Contact();

            newContact.Name = name;

            newContact.Phone = phone;

            newContact.IsFavorite = isFavorite;

            contacts.Add(newContact);

            ((ILoger)this).Log($"Added contact: {name}");

            Console.Write("Contact added successfully!\n");


        }

        public void ShowAllContacts()
        {
            if (contacts.Count == 0)
            {
                Console.Write("Contact list is empty\n");
                return;
            }

            List<Contact> sortedContacts = contacts.OrderByDescending(c => c.IsFavorite).ThenBy(c => c.Name).ToList();   // Простите, но я не стал запариватся с сортировкой вручную, я загуглил эти методы, надеюсь так можно было =)

            Console.Write("\n" + new string('=', 45) + "\n");    // Прикольная фишка но, (C++ Лучше!!!)

            Console.Write("CONTACT LIST\n");

            Console.Write(new string('=', 45) + "\n");

            Console.Write("★ - favorite contact\n");

            Console.Write(new string('-', 45) + "\n");


            foreach (Contact contact in sortedContacts)
            {
                Console.Write(contact.ToString() + "\n");
            }

            Console.Write(new string('=', 45) + "\n");
            
            Console.Write($"Total contacts: {contacts.Count}\n");

            ((ILoger)this).Log($"Displayed all contacts (total: {contacts.Count})");
        }

        public void SearchContact()
        {
            Console.Write("Enter name to search => ");
            string searchName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchName))
            {
                Console.Write("No search name entered\n");
                return;
            }

            List<Contact> foundContacts = contacts.Where(c => c.Name.Contains(searchName, StringComparison.OrdinalIgnoreCase)).OrderByDescending(c => c.IsFavorite).ThenBy(c => c.Name).ToList();

            if (foundContacts.Count == 0)
            {
                Console.Write($"No contacts found with name '{searchName}'\n");
                return;
            }

            Console.Write($"\nFound {foundContacts.Count} contacts\n");

            Console.Write(new string('-', 45) + "\n");

            foreach (Contact contact in foundContacts)
            {
                Console.Write(contact.ToString() + "\n");
            }

            ((ILoger)this).Log($"Search performed for '{searchName}', found {foundContacts.Count} contacts");







        }

        void ILoger.Log(string message)
        {
            string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}";

            File.AppendAllText(logFilePath, logMessage + "\n");
        }
    }




}




