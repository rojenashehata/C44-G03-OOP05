using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Interface.Question02
{
    public class BasicAuthenticationService : IAuthenticationService
    {
        List<User> users = new List<User>()//<Passward,User>
        {
            new User(1,"Ali","123",Role.admin),
            new User(2,"Ahmed","234",Role.employee),
        };
        //compares the provided username and password with the stored credentials.
        //It returns true if the user is authenticated and false otherwise.
        public bool AuthenticateUser(string username,string password)
        {
            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].UserName == username && users[i].Password == password)
                {
                    return true;
                }
            }
            return false;
        }
        // checks if the user with the given username has the specified role.
        // It returns true if the user is authorized and false otherwise.
        public bool AuthorizeUser(string userName,Role role)
        {
            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].UserName == userName && users[i].Role==role)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
