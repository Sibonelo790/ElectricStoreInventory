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

            //Check if entered login details exist or not
            foreach (var login in auth)
            {
                if (login.Authenticate(username, password))
                {
                    isAuthenticated = true;
                    break;
                }
            }

            //After loop check result
            if (isAuthenticated)
            {
                Console.WriteLine("Welcome to the system!");
                // Start your inventory logic here...

                while(options.ToLower() != "z")
                {
                    Console.WriteLine("Choose type of product\n" +
                   "1. Phones\n" +
                   "2. Laptops\n" +
                   "3. TV\n" +
                   "or Z to quit");
                    options = Console.ReadLine() ?? "";

                    if (options == "1") //If user chose phones
                    {
                        string options1 = "";

                        Console.WriteLine("1. Display product details\n" +
                            "2. Add a product\n" +
                            "3. Delete a product");

                        options1 = Console.ReadLine() ?? "";
                        switch (options1)
                        {
                            case "1":
                                foreach (var phone in phoneList) phone.DisplayProduct();
                                break;

                            case "2":
                                AddProducts<Phones>(phoneList, options);
                                break;
                            case "3":
                                Console.WriteLine("Enter the product id of the product you wish to delete: ");
                                
                                if(int.TryParse(Console.ReadLine(), out int productId))
                                {
                                    DeleteProducts<Phones>(phoneList, options, productId);
                                }
                                break;
                        }
                    }

                        if(options == "2") //If user chose laptops
                        {
                            string loptions = "";

                            Console.WriteLine("1. Display product details\n" +
                                "2. Add a product\n" +
                                "3. Delete a product");

                            loptions = Console.ReadLine() ?? "";
                            switch (loptions)
                            {
                                case "1":
                                    foreach (var laptop in laptopList) laptop.DisplayProduct();
                                    break;

                                case "2":
                                    AddProducts<Laptops>(laptopList, options);
                                    break;
                                case "3":
                                    Console.WriteLine("Enter the product id of the product you wish to delete: ");
                                    if(int.TryParse(Console.ReadLine(), out int productId))
                                    {
                                        DeleteProducts<Laptops>(laptopList, options, productId);
                                    }
                                    break;
                            }   
                        }

                    if (options == "3") //If user chose TVs
                    {
                        string toptions = "";

                        Console.WriteLine("1. Display product details\n" +
                            "2. Add a product\n" +
                            "3. Delete a product");

                        toptions = Console.ReadLine() ?? "";
                        switch (toptions)
                        {
                            case "1":
                                foreach (var tv in tvList)
                                {
                                    tv.DisplayProduct();
                                }
                                break;

                            case "2":
                                AddProducts<Television>(tvList, options);
                                break;
                            case "3":
                                Console.WriteLine("Enter the product id of the product you wish to delete: ");
                                if(int.TryParse(Console.ReadLine(), out int productId))
                                {
                                    DeleteProducts<Television>(tvList, options, productId);
                                }
                                break;
                        }
                    }

                    Console.WriteLine("Enter Z to quit or any other key to continue...");
                    options = Console.ReadLine() ?? "";
                }
            }
            else
            {
                // We only print this ONCE if NO users in the whole list matched
                Console.WriteLine("Access Denied: Incorrect credentials.");
            }

        }

        //Method for adding products to inventory
        public static void AddProducts<T>(List<T> products, string options) 
        {
            switch (options)
            {
                case "1": //Chose phones
                    
                    Console.WriteLine("\n--- Add a New Phone ---");

                    Console.Write("Enter Product Name: ");
                    string name = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Product ID (Integer): ");
                    int id = int.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Enter Price: ");
                    double price = double.Parse(Console.ReadLine() ?? "0.0");

                    Console.Write("Enter Brand: ");
                    string brand = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Model: ");
                    string model = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Network Type (e.g., 5G, LTE): ");
                    string network = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Operating System: ");
                    string os = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Storage Capacity (GB): ");
                    int storage = int.Parse(Console.ReadLine() ?? "0");
             
                    //Try to cast the list to List<Phones>
                    if (products is List<Phones> phoneList)
                    {
                        phoneList.Add(new Phones(name, id, price, brand, model, network, os, storage));
                        Console.WriteLine("Phone successfully added!");
                    }
                    
                    Console.WriteLine("Phone successfully added!");
                    break;

                case "2": //Chose laptops

                    Console.WriteLine("\n--- Add a New Laptop ---");

                    Console.Write("Enter Product Name: ");
                    string lName = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Brand: ");
                    string lBrand = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Product ID: ");
                    int lId = int.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Enter Price: ");
                    double lPrice = double.Parse(Console.ReadLine() ?? "0.0");

                    Console.Write("Enter Model: ");
                    string lModel = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Operating System: ");
                    string lOS = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter CPU (e.g., Intel i7, M2): ");
                    string lCpu = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Storage (GB): ");
                    int lStorage = int.Parse(Console.ReadLine() ?? "0");

                    // Instantiate and add to the list via pattern matching
                    if (products is List<Laptops> laptopList)
                    {
                        laptopList.Add(new Laptops(lName, lBrand, lId, lPrice, lModel, lOS, lCpu, lStorage));
                        Console.WriteLine("Laptop successfully added to inventory!");
                    }
                    break;

                case "3": //Chose TVs
                    Console.WriteLine("\n--- Add a New Television ---");

                    Console.Write("Enter Product Name: ");
                    string tName = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Brand: ");
                    string tBrand = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Product ID: ");
                    int tId = int.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Enter Price: ");
                    double tPrice = double.Parse(Console.ReadLine() ?? "0.0");

                    Console.Write("Enter Model: ");
                    string tModel = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Display Technology (e.g., OLED, QLED): ");
                    string tTech = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Resolution (e.g., 4K, 8K): ");
                    string tRes = Console.ReadLine() ?? "Unknown";

                    Console.Write("Enter Size (inches): ");
                    int tSize = int.Parse(Console.ReadLine() ?? "0");

                    Console.Write("Enter Sound Technology (e.g., Dolby Atmos): ");
                    string tSound = Console.ReadLine() ?? "Unknown";

                    if (products is List<Television> tvList)
                    {
                        tvList.Add(new Television(tName, tBrand, tId, tPrice, tModel, tTech, tRes, tSize, tSound));
                        Console.WriteLine("Television successfully added!");
                    }
                    break;
                default:
                    Console.WriteLine("Incorrect input!");
                    break;
            }
        }

        //Generic method to delete products
        public static void DeleteProducts<T>(List<T> products,string options, int productID) where T : IProduct
        {
            T? itemToDelete = default;

            foreach (var item in products)
            {
                if (item.ProductId == productID)
                {
                    itemToDelete = item;
                    break;
                }
            }

            if(itemToDelete != null)
            {
                products.Remove(itemToDelete);
                Console.WriteLine($"Product ID: {productID} has been successfully deleted!");
            }
            else
            {
                Console.WriteLine("Product not found!");
            }
        }
    }
}
