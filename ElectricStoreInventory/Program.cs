using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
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
            string options = "";

            //Mock details of users for login
            List<Login> auth = new List<Login>
            {
                new Login("BossOne", "PowerGrid99!"),
                new Login("StockMaster", "Warehouse2026"),
                new Login("SalesExpert", "SellMore123"),
                new Login("TechSupport", "RebootFixit"),
                new Login("DemoUser", "StoreGuest")
            };

            // 1. Initialize sample lists with mock data
            List<Phones> phoneInventory = new List<Phones>
            {
                new Phones("Galaxy S24", 101, 799.99, "Samsung", "S24", "5G", "Android 14", 256),
                new Phones("iPhone 15", 102, 899.99, "Apple", "Base", "5G", "iOS 17", 128)
            };

            List<Laptops> laptopInventory = new List<Laptops>
            {
                new Laptops("ThinkPad X1 Carbon", "Lenovo", 201, 1499.99, "Gen 11", "Windows 11", "Intel i7", 512),
                new Laptops("MacBook Air", "Apple", 202, 1199.99, "M3", "macOS", "M3 Chip", 256)
            };

            List<Television> tvInventory = new List<Television>
            {
                new Television("OLED C3", "LG", 301, 1299.99, "OLED65C3", "OLED", "4K", 65, "Dolby Atmos"),
                new Television("Bravia XR", "Sony", 302, 1599.99, "XR65X90L", "LED", "4K", 65, "Acoustic Multi-Audio")
            };

            // --- USER AUTHENTICATION SECTION ---
            Console.WriteLine("*** Electronics Inventory System ***\nLogin: ");
            //Initializing the lists
            List<Phones> phoneList = new List<Phones>
            {
                new Phones("Galaxy S24", 102, 849.99, "Samsung", "Ultra", "5G", "Android", 256),
                new Phones("Pixel 8", 103, 699.00, "Google", "Standard", "5G", "Android", 128),
                new Phones("Xperia 5", 104, 799.50, "Sony", "V", "5G", "Android", 256)
            };

            List<Laptops> laptopList = new List<Laptops>
            {
                new Laptops("MacBook Air", "Apple", 201, 1199.99, "M3", "macOS", "8-Core CPU", 256),
                new Laptops("ThinkPad X1", "Lenovo", 202, 1450.00, "Carbon Gen 11", "Windows 11", "Intel i7", 512),
                new Laptops("ROG Zephyrus", "ASUS", 203, 1899.00, "G14", "Windows 11", "AMD Ryzen 9", 1024)
            };

            List<Television> tvList = new List<Television>
            {
                new Television("Neo QLED", "Samsung", 301, 1299.99, "QN90C", "Mini-LED", "4K", 65, "Dolby Atmos"),
                new Television("OLED C3", "LG", 302, 1699.00, "OLED65C3", "OLED", "4K", 55, "DTS:X"),
                new Television("Bravia XR", "Sony", 303, 2199.99, "A95L", "QD-OLED", "4K", 77, "Acoustic Surface Audio+")
            };

            Console.WriteLine("*** Electronics Inventory System ***\n" +
                "Login: ");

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

            //MAIN INTERFACE ROUTING
            if (isAuthenticated)
            {
                Console.WriteLine("Welcome to the electronics inventory system!");

                Console.WriteLine("Enter: \n" +
                    "1. Add products\n" +
                    "2. Delete products");
                string menu = Console.ReadLine() ?? "";

                if(menu == "1")
                {
                    Console.WriteLine("Select Product Type:\n" +
                        "1. Phones\n2. Laptops\n3. Television");
                    string productType = Console.ReadLine() ?? "";

                    switch(productType)
                    {
                        case "1":
                            InventoryManager.AddProducts(phoneInventory, "1");
                            break;
                        case "2":
                            InventoryManager.AddProducts(laptopInventory, "2");
                            break;
                        case "3":
                            InventoryManager.AddProducts(tvInventory, "3");
                            break;
                        default:
                            Console.WriteLine("Invalid product type selected.");
                            break;
                    }
                }
                else if(menu == "2")
                {
                    Console.WriteLine("Select Product Type:\n" +
                       "1. Phones\n2. Laptops\n3. Television");
                    string productType = Console.ReadLine() ?? "";

                    Console.WriteLine("Enter the Product ID to delete: ");
                    if(int.TryParse(Console.ReadLine(), out int idToDelete))
                    {
                        switch(productType)
                        {
                            case "1":
                                InventoryManager.DeleteProducts(phoneInventory, idToDelete);
                                break;
                            case "2":
                                InventoryManager.DeleteProducts(laptopInventory, idToDelete);
                                break;
                            case "3":
                                InventoryManager.DeleteProducts(tvInventory, idToDelete);
                                break;
                            default:
                                Console.WriteLine("Invalid product type selected.");
                                break;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid ID format. Must be an integer.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Access Denied: Incorrect credentials.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}