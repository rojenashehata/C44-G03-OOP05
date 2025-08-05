using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Interface.Question02
{
    public interface IAuthenticationService
    {
//compares the provided username and password with the stored credentials.It returns true 
//if the user is authenticated and false otherwise.
        public bool AuthenticateUser(string username, string password);

   
//        checks if the user with the given username has the specified role.It returns true if 
//the user is authorized and false otherwise.
        public bool AuthorizeUser(string username,Role role);
    }
}
