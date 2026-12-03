using System.Globalization;
using ShopCart.Models;

namespace ShopCart
{
    public static class CalculatrTotal
    {
        public static void Execute(List<Product> products)
        {
            const NumberStyles priceStyle = NumberStyles.Number & ~NumberStyles.AllowThousands;
            decimal total = 0m;

            foreach (Product product in products)
            {
                string? priceText = product.Price?.Replace(',', '.');

                if (!decimal.TryParse(priceText, priceStyle, CultureInfo.InvariantCulture, out decimal price))
                {
                    Console.WriteLine($"Некорректная цена товара «{product.Name}»: {product.Price}");
                    return;
                }

                total += price;
            }

            int count = products.Count;
            decimal average = count == 0 ? 0m : total / count;

            Console.WriteLine($"Общая стоимость: {total:F2}");
            Console.WriteLine($"Количество товаров: {count}");
            Console.WriteLine($"Средняя стоимость товара: {average:F2}");
        }
    }
}
