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
        public int Quantity {  get; set; }
        public double Price {  get; set; }
    }
}
