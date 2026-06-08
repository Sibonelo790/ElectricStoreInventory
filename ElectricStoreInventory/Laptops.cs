using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricStoreInventory
{
    public class Laptops : IProduct
    {
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public int ProductId { get; set; }
        public double Price { get; set; }
        public string Model { get; set; }
        public string OperatingSystem { get; set; }
        public string CPU { get; set; }
        public int Storage {  get; set; }

        public Laptops(string pName, string brand, int pId, double price, string model, string oSystem, string cpu, int storage) 
        {
            ProductName = pName;
            Brand = brand;
            ProductId = pId;
            Price = price;
            Model = model;
            OperatingSystem = oSystem;
            CPU = cpu;
            Storage = storage;
        }

        public void DisplayProduct()
        {
            Console.WriteLine("--------------------------------------------");
            Console.WriteLine($"[Laptop] {Brand} {Model}");
            Console.WriteLine($"ID: {ProductId} | Name: {ProductName}");
            Console.WriteLine($"Price: {Price:C}");
            Console.WriteLine($"Specs: {CPU}, {Storage}GB SSD, {OperatingSystem}");
            Console.WriteLine("--------------------------------------------");
        }


    }
}
