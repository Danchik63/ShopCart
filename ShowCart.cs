using ShopCart.Models;

namespace ShopCart
{
    internal static class ShowCart
    {
        public static void Execute(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine("Корзина пуста.");
                return;
            }

            for (int i = 0; i < products.Count; i++)
            {
                Product product = products[i];
                Console.WriteLine($"{i + 1}. {product.Name} — {product.Price}");
            }
        }
    }
}
