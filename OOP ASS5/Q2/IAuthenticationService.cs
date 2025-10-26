using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_ASS5.Q2
{
    internal interface IAuthenticationService
    {
        public bool AuthenticateUser(string name ,int password);
        public bool AuthorizeUser(string username,Role role);
    }
}
