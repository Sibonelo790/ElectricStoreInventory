using System;
using System.Collections.Generic;

namespace ElectricStoreInventory
{
    public static class InventoryManager
    {
        // Method for adding products to inventory
        public static void AddProducts<T>(List<T> products, string options)
        {
            switch (options)
            {
                case "1": // Chose phones
                    Console.WriteLine("\n--- Add a New Phone ---");

                    //Data capturing
                    string name = ConsoleInputReader.ReadRequiredString("Enter Product Name: ", "Product Name cannot be empty.");
                    int id = ConsoleInputReader.ReadInt("Enter Product ID: ", "Invalid ID. Please enter a whole number.");
                    double price = ConsoleInputReader.ReadDouble("Enter Price: ", "Invalid price format. Enter a valid decimal number.");
                    string brand = ConsoleInputReader.ReadRequiredString("Enter Brand Name: ", "Brand Name cannot be empty.");
                    string model = ConsoleInputReader.ReadRequiredString("Enter Model: ", "Model cannot be empty.");
                    string network = ConsoleInputReader.ReadRequiredString("Enter Network Type (e.g., 5G, LTE): ", "Network cannot be empty.");
                    string os = ConsoleInputReader.ReadRequiredString("Enter Operating System: ", "Operating system cannot be empty.");
                    int storage = ConsoleInputReader.ReadInt("Enter Storage Capacity (GB): ", "Invalid storage. Enter a valid whole number.");

                    // Try to cast the list to List<Phones>
                    if (products is List<Phones> phoneList)
                    {
                        phoneList.Add(new Phones(name, id, price, brand, model, network, os, storage));
                        Console.WriteLine("Phone successfully added!");
                    }
                    break;

                case "2": // Chose laptops
                    Console.WriteLine("\n--- Add a New Laptop ---");

                    //Data capturing
                    string lName = ConsoleInputReader.ReadRequiredString("Enter Product Name: ", "Product Name cannot be empty.");
                    string lBrand = ConsoleInputReader.ReadRequiredString("Enter Brand: ", "Brand cannot be empty.");
                    int lId = ConsoleInputReader.ReadInt("Enter Product ID: ", "Invalid ID.");
                    double lPrice = ConsoleInputReader.ReadDouble("Enter Price: ", "Invalid price.");
                    string lModel = ConsoleInputReader.ReadRequiredString("Enter Model: ", "Model cannot be empty.");
                    string lOS = ConsoleInputReader.ReadRequiredString("Enter Operating System: ", "OS cannot be empty.");
                    string lCpu = ConsoleInputReader.ReadRequiredString("Enter CPU: ", "CPU cannot be empty.");
                    int lStorage = ConsoleInputReader.ReadInt("Enter Storage (GB): ", "Invalid storage format.");

                    if (products is List<Laptops> laptopList)
                    {
                        laptopList.Add(new Laptops(lName, lBrand, lId, lPrice, lModel, lOS, lCpu, lStorage));
                        Console.WriteLine("Laptop successfully added to inventory!");
                    }
                    break;

                case "3": // Chose TVs
                    Console.WriteLine("\n--- Add a New Television ---");

                    string tName = ConsoleInputReader.ReadRequiredString("Enter Product Name: ", "Name cannot be empty.");
                    string tBrand = ConsoleInputReader.ReadRequiredString("Enter Brand: ", "Brand cannot be empty.");
                    int tId = ConsoleInputReader.ReadInt("Enter Product ID: ", "Invalid ID.");
                    double tPrice = ConsoleInputReader.ReadDouble("Enter Price: ", "Invalid price.");
                    string tModel = ConsoleInputReader.ReadRequiredString("Enter Model: ", "Model cannot be empty.");
                    string tTech = ConsoleInputReader.ReadRequiredString("Enter Display Tech: ", "Tech field cannot be empty.");
                    string tRes = ConsoleInputReader.ReadRequiredString("Enter Resolution: ", "Resolution cannot be empty.");
                    int tSize = ConsoleInputReader.ReadInt("Enter Size (inches): ", "Invalid size format.");
                    string tSound = ConsoleInputReader.ReadRequiredString("Enter Sound Tech: ", "Sound tech cannot be empty.");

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

        // Generic method to delete products
        public static void DeleteProducts<T>(List<T> products, string options, int productID) where T : IProduct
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

            if (itemToDelete != null)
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