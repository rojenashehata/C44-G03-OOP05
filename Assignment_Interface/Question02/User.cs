using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Interface.Question02
{
    public class User
    {
      
        
        public User( int id, string username, string password, Role role)
        {
            Id = id;
            UserName = username;
            Password = password;
            Role = role;
        }

        public int Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public Role Role { get; set; }

       
    }
}
