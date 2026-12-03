using ShopCart.Models;

namespace ShopCart
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>();
            Console.WriteLine("\n===== SHOP CART =====");
            Console.WriteLine("1. Добавить товар");
            Console.WriteLine("2. Посмотреть корзину");
            Console.WriteLine("3. Расчитать стоимость");
            Console.WriteLine("0. Выход");

            Console.WriteLine("Выберете действие > ");

            switch(Console.ReadLine())
            {
                case "1":
                    Console.WriteLine("Введите имя товара");
                    string name = Console.ReadLine();

                    Console.WriteLine("Введите цену товара");
                    string price = Console.ReadLine();

                    products.Add(new Product
                    {
                        Name = name,
                        Price = price
                    });
                    Console.WriteLine("Товар добавлен в корзину!");
                    break;

                case "2":

                    break;

                case "3":

                    break;

                case "0":
                    return;

                default: 
                    Console.WriteLine("Неизвестная команда");
                    break;
            }

        }
    }
}
