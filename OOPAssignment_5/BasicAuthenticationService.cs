using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPAssignment_5
{
    public class BasicAuthenticationService : IAuthenticationService
    {
        private readonly Dictionary<string, (string Password, List<string> Roles)> users =
            new Dictionary<string, (string, List<string>)>
            {
            { "alice", ("password123", new List<string> { "Admin", "User" }) },
            { "bob", ("bobpass", new List<string> { "User" }) },
            { "charlie", ("charliepwd", new List<string>()) }
            };

        public bool AuthenticateUser(string username, string password)
        {
            if (users.ContainsKey(username))
            {
                return users[username].Password == password;
            }
            return false;
        }

        public bool AuthorizeUser(string username, string role)
        {
            if (users.ContainsKey(username))
            {
                return users[username].Roles.Contains(role);
            }
            return false;
        }
    }
}
