using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricStoreInventory
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string username = "";
            string password = "";

            List<Login> auth = new List<Login>
            {
                new Login("BossOne", "PowerGrid99!"),
                new Login("StockMaster", "Warehouse2026"),
                new Login("SalesExpert", "SellMore123"),
                new Login("TechSupport", "RebootFixit"),
                new Login("DemoUser", "StoreGuest")
            };

            Console.WriteLine("*** Electronics Inventory System ***\nLogin: ");

            Console.WriteLine("Please enter your username: ");
            username = Console.ReadLine() ?? "";

            Console.WriteLine("Please enter your password: ");
            password = Console.ReadLine() ?? "";

            bool isAuthenticated = false;

            // Loop through all records to authenticate
            foreach (var login in auth)
            {
                if (login.Authenticate(username, password))
                {
                    isAuthenticated = true;
                    break;
                }
            }

            if (isAuthenticated)
            {
                Console.WriteLine("Welcome to the system!");
                // Start your inventory logic loop here...
            }
            else
            {
                Console.WriteLine("Access Denied: Incorrect credentials.");
            }
        }
    }
}