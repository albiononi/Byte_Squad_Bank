using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    // Administratören ärver från User.
    public class Admin : User
    {
        public Admin(int userID, string username)
            : base(userID, username)
        {
        }
    }
}
