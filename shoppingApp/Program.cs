using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using shoppimgCart;
using ShoppingCart;

namespace shoppingApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cart cart = new Cart();

            Product[] products = new Product[3];
            products[0] = new Product(1, "Laptop", 55000);
            products[1] = new Product(2, "Headphones", 2000);
            products[2] = new Product(3, "Mouse", 800);

            foreach (Product p in products)
            {
                cart.AddProduct(p);
            }

            cart.DisplayCart();

            double total = cart.CalculateTotal();

            Console.WriteLine($"\nTotal Amount: ₹{total}");
        }
    }
}
