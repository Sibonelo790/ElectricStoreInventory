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
        public int Quantity { get; set; }
        public double Price { get; set; }
        public string Model { get; set; }

        public Laptops(string pName, string brand, int pId, int quantity, double price, string model) 
        {
            ProductName = pName;
            Brand = brand;
            ProductId = pId;
            Quantity = quantity;
            Price = price;
            Model = model;
        }


    }
}
