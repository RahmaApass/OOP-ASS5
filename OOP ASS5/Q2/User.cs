using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_ASS5.Q2
{
    internal class User
    {
        #region properties
        public string? UserName { get; set; }
        public int Password { get; set; }
        public Role UserRole { get; set; }
        #endregion
        #region constructor
        public User(string userName, int password, Role userRole)
        {
            UserName = userName;
            Password = password;
            UserRole = userRole;
        }
        #endregion
        #region methods
        public override string? ToString()
        {
            return $"UserName: {UserName}, Password: {Password}, UserRole: {UserRole}";
        }
        #endregion
    }
}
