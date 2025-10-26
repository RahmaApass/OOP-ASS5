using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OOP_ASS5.Q2
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        #region fields
        private UsersStorage? usersStorage;
        #endregion
        #region constructor
        public BasicAuthenticationService(UsersStorage usersStorage)
        {
            this.usersStorage = usersStorage;
        }
        #endregion
        #region methods
        public bool AuthenticateUser(string name, int password)
        {
            bool found = false;
            for (int i=0;i<usersStorage!.Length;i++)
            {
                if (usersStorage[i] == null)
                    break;
                if (usersStorage![i].UserName == name && usersStorage[i].Password == password)
                {
                    found = true;
                    break;
                }
            }
            return found;
        }

        public bool AuthorizeUser(string username, Role role)
        {
            
            bool found = false;
            for (int i = 0; i < usersStorage!.Length; i++)
            {
                if (usersStorage[i] == null)
                break;
                if (usersStorage![i].UserName == username && usersStorage[i].UserRole == role)
                {
                    found = true;
                    break;
                }
            }
            return found;
        }
        #endregion
    }
}
