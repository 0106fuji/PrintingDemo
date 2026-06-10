using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Printing
{
    public class CartItem
    {
        //for 購物車
        public string ProductName { get; set; }

        //for OrderItemsOptions
        public List<Option> options = new List<Option>();

        //for OrderItems
        public int ProductID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }

        //for Orders
        public string PrintFile { get; set; }
        public string Note { get; set; }


    }
}