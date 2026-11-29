using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    internal class UserApp
    {
        private UserManagement userManagement = new UserManagement();

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n--- Användarhantering ---");
                Console.WriteLine("1. Skapa användare");
                Console.WriteLine("2. Visa användare");
                Console.WriteLine("3. Ändra användarnamn");
                Console.WriteLine("4. Avsluta");
                Console.Write("Välj: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateUser();
                        break;

                    case "2":
                        userManagement.ShowUsers();
                        break;

                    case "3":
                        ChangeUsername();
                        break;

                    case "4":
                        return;

                    default:
                        Console.WriteLine("Ogiltigt val.");
                        break;
                }
            }
        }

        private void CreateUser()
        {
            Console.Write("Användarnamn: ");
            string username = Console.ReadLine() ?? "";

            Console.WriteLine("1. Customer");
            Console.WriteLine("2. Admin");
            Console.WriteLine("3. SystemOwner");
            Console.Write("Välj roll: ");

            string? choice = Console.ReadLine();
            string role = "";

            if (choice == "1")
                role = "Customer";
            else if (choice == "2")
                role = "Admin";
            else if (choice == "3")
                role = "SystemOwner";

            User? user = userManagement.CreateUser(username, role);

            if (user != null)
                Console.WriteLine("Användaren skapades!");
            else
                Console.WriteLine("Kunde inte skapa användaren.");
        }

        private void ChangeUsername()
        {
            Console.Write("Användarens ID: ");

            if (!int.TryParse(Console.ReadLine(), out int userID))
            {
                Console.WriteLine("Ogiltigt ID.");
                return;
            }

            Console.Write("Nytt användarnamn: ");
            string newUsername = Console.ReadLine() ?? "";

            bool changed = userManagement.ChangeUsername(userID, newUsername);

            if (changed)
                Console.WriteLine("Användarnamnet ändrades!");
            else
                Console.WriteLine("Kunde inte ändra användarnamnet.");
        }
    }
}
