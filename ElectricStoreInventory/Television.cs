using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricStoreInventory
{
    public class Television : IProduct
    {
        public string ProductName { get; set; }
        public string Brand { get; set; }
        public int ProductId { get; set; }
        public double Price { get; set; }
        public string Model { get; set; }
        public string DisplayTech {  get; set; }
        public string Resolution { get; set; } //Picture clarity e.g 4k
        public int Size { get; set; } //in inches
        public string SoundTech { get; set; }

        public Television(string pName, string brand, int pId, double price, string model, string displayTech, string resolution, int size, string soundTech)
        {
            ProductName = pName;
            Brand = brand;
            ProductId = pId;
            Price = price;
            Model = model;
            DisplayTech = displayTech;
            Resolution = resolution;
            Size = size;
            SoundTech = soundTech;
        }

        public void DisplayProduct()
        {

        }
    }
}
