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
            string? username = "";
            string? password = "";

            List<Login> auth = new List<Login>
            {
                new Login("BossOne", "PowerGrid99!"),
                new Login("StockMaster", "Warehouse2026"),
                new Login("SalesExpert", "SellMore123"),
                new Login("TechSupport", "RebootFixit"),
                new Login("DemoUser", "StoreGuest")
            };

            Console.WriteLine("*** Electronics Inventory System ***\n" +
                "Login: ");

            Console.WriteLine("Please enter your username: ");
            username = Console.ReadLine();

            Console.WriteLine("Please enter your password: ");
            password = Console.ReadLine();

            bool isAuthenticated = false;

            foreach (var login in auth)
            {
                if (login.Authenticate(username, password))
                {
                    isAuthenticated = true;
                    break;
                }

                //After loop check result
                if (isAuthenticated)
                {
                    Console.WriteLine("Welcome to the system!");
                    // Start your inventory logic here...
                }
                else
                {
                    // We only print this ONCE if NO users in the whole list matched
                    Console.WriteLine("Access Denied: Incorrect credentials.");
                }
            }

        }
    }
}
