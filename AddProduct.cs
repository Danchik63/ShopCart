using ShopCart.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopCart
{
    public class AddProduct
    {
        public static Product Execute(string name, string price)
        {
            return new Product()
            {
                Name = name,
                Price = price
            };
        }
    }
}
