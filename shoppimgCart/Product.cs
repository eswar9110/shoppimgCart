using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace shoppimgCart
{
    public class Product
    {
        public int Id;
        public string Name;
        public double Price;

        public Product(int id, string name, double price)
        {
            Id = id;
            Name = name;
            Price = price;

        }
        public Product()
        {
            Id = 0;
            Name = "";
            Price = 0.0;
        }
    }
}
