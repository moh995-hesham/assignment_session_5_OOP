using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace assignment_session_5_OOP.Interface_Q_2_
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? user {  get; set; }
        public bool AuthenticateUser(string x, string y)
        { Username = x; Password = y;
            if (Username != null && Password != null)
            {
                if (Username == "mohamed123" && Password == "0128047Moh")
                { return true; }

                else if (Username == "Ahmed123" && Password == "012861620BI")
                {
                    return true;

                }
            }
           

           
            return false;

        }

    


        public bool AuthorizeUser(string x, string v)
        {
            Username = x; 
            user = v;
            if (Username != null && user != null)
            {
                if (Username == "mohamed123" && user == "manager") { return true; }
                else if (Username == "Ahmed123" && user == "deverlop") { return true; }
            }
            return false;
            
        }
        public BasicAuthenticationService()
        {
             

        }
    }
}
