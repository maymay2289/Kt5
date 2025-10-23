using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ктшка5
{
    internal class Program
    {
        // аля зоомагазин
        static void Main(string[] args)
        { 
            Product product1 = new Product("Кошечка", 50000);
            Product product2 = new Product("Собачка", 80000);
            Product product3 = new Product("Попугайчик", 10000);

            Cart myCart = new Cart();
            myCart.AddProduct(product1);
            myCart.AddProduct(product2);
            myCart.AddProduct(product3);
            myCart.ShowCart();
            int total = myCart.GetTotal();
            Console.WriteLine($"\nобщая сумма на {total} рублей");
        }

    }
    public class Product
    {
        public string Name { get; set; }
        public int Price { get; set; }
        public Product(string name, int price)
        {
            Name = name;
            Price = price;
        }
    }
    public class Cart
    {
        private List<Product> products = new List<Product>();
        public void AddProduct(Product product)
        {
            products.Add(product);
            Console.WriteLine($"товар'{product.Name}'оформлен");
        }
        public int GetTotal()
        {
            int total = 0;
          
            for (int i = 0; i < products.Count; i++)
            {
                total += products[i].Price; // номер животного
            }
            return total;
        }
        public void ShowCart()
        {
            Console.WriteLine("Итог:");

            Console.Write("\n");

            for (int i = 0; i < products.Count; i++) 
            {
                Console.WriteLine($"{i + i}.{products[i].Name} - {products[i].Price} рублей");
            }
        }
    }

}