using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    internal class UserManagement
    {
        // detta är listan där vi sparar alla användare 
        private List<User> users = new List<User>();

        // används för att ge varje användare sitt eget 
        private int nextUserID = 1;

        // skapar en användare beroende på vilken roll vi väljer
        public User? CreateUser(string username, string role)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            username = username.Trim();

            // kollar så att användarnamnet inte redan finns
            foreach (User existingUser in users)
            {
                if (existingUser.Username.Equals(username,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }
            }

            User user;

            // Skapar rätt användartyp.
            if (role == "Customer")
            {
                user = new PrivateCustomer(nextUserID, username);
            }
            else if (role == "Admin")
            {
                user = new Admin(nextUserID, username);
            }
            else if (role == "SystemOwner")
            {
                user = new SystemOwner(nextUserID, username);
            }
            else
            {
                return null;
            }

            // Sparar användaren och ökar ID till nästa gång.
            users.Add(user);
            nextUserID++;

            return user;
        }

        // Visar alla användare i listan.
        public void ShowUsers()
        {
            Console.WriteLine("\n Alla användare");

            foreach (User user in users)
            {
                Console.WriteLine(
                    $"ID: {user.UserID} | Namn: {user.Username} | Roll: {user.GetType().Name}");
            }
        }

        // ändrar användarnamnet för en användare
        public bool ChangeUsername(int userID, string newUsername)
        {
            if (string.IsNullOrWhiteSpace(newUsername))
            {
                return false;
            }

            newUsername = newUsername.Trim();

            // Kontrollerar så att ingen annan har samma namn
            foreach (User user in users)
            {
                if (user.UserID != userID &&
                    user.Username.Equals(newUsername,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            // letar efter användaren med rätt id
            foreach (User user in users)
            {
                if (user.UserID == userID)
                {
                    user.ChangeUsername(newUsername);
                    return true;
                }
            }

            return false;
        }
    }
}
