using shoppimgCart;
using System;
using System.Collections.Generic;

namespace ShoppingCart
{
    public class Cart
    {
        private List<Product> products = new List<Product>();

        public void AddProduct(Product p)
        {
            products.Add(p);
            Console.WriteLine($"{p.Name} added to cart.");
        }

        public void RemoveProduct(int id)
        {
            products.RemoveAll(p => p.Id == id);
            Console.WriteLine($"Product with ID {id} removed from cart.");
        }

        public double CalculateTotal()
        {
            double total = 0;
            foreach (var p in products)
            {
                total += p.Price;
            }
            return total;
        }

        public void DisplayCart()
        {
            Console.WriteLine("\nItems in your cart:");
            foreach (var p in products)
            {
                Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: ₹{p.Price}");
            }
        }
    }
}
