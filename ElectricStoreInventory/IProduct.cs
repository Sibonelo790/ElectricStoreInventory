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
        int ProductId { get; set; }
        int Quantity { get; set; }
        double Price { get; set; }
    }
}
