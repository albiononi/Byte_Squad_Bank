using System;
using System.Collections.Generic;
using System.Text;

namespace Byte_Squad_Bank.Modules
{
    // Systemägaren ärver från User.
    public class SystemOwner : User
    {
        public SystemOwner(int userID, string username)
            : base(userID, username)
        {
        }
    }
}
