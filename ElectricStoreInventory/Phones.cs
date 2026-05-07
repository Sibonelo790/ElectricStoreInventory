using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricStoreInventory
{
    public class Phones : IProduct
    {
        public string ProductName { get; set; } 
        public int ProductId {  get; set; }
        public double Price {  get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string NetworkType { get; set; }
        public string OperatingSystem { get; set; }
        public int Storage {  get; set; }

        public Phones(string productName, int productId, double price, string brand, string model, string networkType, string operatingSystem, int storage)
        {
            ProductName = productName;
            ProductId = productId;
            Price = price;
            Brand = brand;
            Model = model;
            NetworkType = networkType;
            OperatingSystem = operatingSystem;
            Storage = storage;
        }

        public void DisplayProduct()
        {
            Console.WriteLine($"Product Name: {ProductName}\n" +
                $"Product ID: {ProductId}\n" +
                $"Brand: {Brand}\n" +
                $"Price: {Price:C}\n" +
                $"Model: {Model}\n" +
                $"Network Type: {NetworkType}\n" +
                $"Operating System: {OperatingSystem}\n" +
                $"Storage: {Storage}GB");
        }
    }
}
