using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricStoreInventory
{
    public interface IProduct
    {
        string ProductName { get; set; }
        string Brand { get; set; }
        int ProductId { get; set; }
        double Price { get; set; }
        string Model { get; set; }

        void DisplayProduct();
    }
}
