using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        class Product
        {
            private string name;
            private double price;
            private int stock;

            public string Name
            {
                get { return name; }
                set { name = value; }
            }

            public double Price
            {
                get { return price; }
                set
                {
                    if (value >= 0)
                        price = value;
                    else
                        Console.WriteLine("Price cannot be negative.");
                }
            }

            public int Stock
            {
                get { return stock; }
                set
                {
                    if (value >= 0)
                        stock = value;
                    else
                        Console.WriteLine("Stock cannot be below zero.");
                }
            }

            public Product(string name, double price, int stock)
            {
                Name = name;
                Price = price;
                Stock = stock;
            }

            public void Sell(int quantity)
            {
                if (quantity <= 0)
                {
                    Console.WriteLine("Quantity must be positive.");
                }
                else if (quantity > Stock)
                {
                    Console.WriteLine($"Not enough stock for {Name}.");
                }
                else
                {
                    Stock -= quantity;
                    Console.WriteLine($"{quantity} item(s) sold from {Name}.");
                }
            }

            public void Restock(int quantity)
            {
                if (quantity <= 0)
                {
                    Console.WriteLine("Quantity must be positive.");
                }
                else
                {
                    Stock += quantity;
                    Console.WriteLine($"{quantity} item(s) added to {Name}.");
                }
            }

            public void DisplayDetails()
            {
                Console.WriteLine($"Name: {Name}, Price: {Price}, Stock: {Stock}");
            }

            public string ToFileFormat()
            {
                return $"Name: {Name}, Price: {Price}, Stock: {Stock}";
            }
        }

        static void Main(string[] args)
        {

            Product product1 = new Product("Laptop", 800, 10);
            Product product2 = new Product("Phone", 500, 15);
            Product product3 = new Product("Headphones", 100, 20);

            product1.Sell(2);
            product2.Restock(5);
            product3.Sell(21);

            Console.WriteLine("\nUpdated Product Details:");
            product1.DisplayDetails();
            product2.DisplayDetails();
            product3.DisplayDetails();

            string fileName = "products.txt";

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine(product1.ToFileFormat());
                writer.WriteLine(product2.ToFileFormat());
                writer.WriteLine(product3.ToFileFormat());
            }

            Console.WriteLine("\nProducts saved to file successfully.");

            Console.WriteLine("\nReading products from file:");
            using (StreamReader reader = new StreamReader(fileName))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }
    }
    }

