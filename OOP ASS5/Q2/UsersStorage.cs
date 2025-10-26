using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_ASS5.Q2
{
     internal class UsersStorage
    {
        private User[]? users =new User[10];
        public User this[int index]
        {
            get { return users?[index] ?? new User("",0,0); }
            set { users[index] = value; }
        }

        public int Length
        {
            get { return users?.Length ?? 0; }
        }
    }
}
