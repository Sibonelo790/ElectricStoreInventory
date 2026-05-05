using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricStoreInventory
{
    public class Login
    {
        public string Username { get; init; }
        public string Password { get; init; }

        public Login(string username, string password)
        {
            Username = username;
            Password = password;
        }

        public bool Authenticate(string username, string password)
        {
            // 1. Check if the inputs provided are valid strings
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("Login failed: Username or Password cannot be empty.");
                return false;
            }

            //compare existing username and passowrd in object to user typed username and password
            bool isUsernameMatch = Username.ToLower() == username.ToLower();
            bool isPasswordMatch = Password == password;

            if (isUsernameMatch && isPasswordMatch)
            {
                Console.WriteLine("Login Successful!");
                return true;
            }
            else
            {
                Console.WriteLine("Invalid username or password.");
                return false;
            }
        }
    }
}
