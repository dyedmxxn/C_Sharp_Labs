using System;
using System.Collections.Generic;

namespace Lab4
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, float> catalog = new Dictionary<string, float>
            {
                {"Coffee", 0.69f},
                {"Tea", 4.99f},
                {"Cookies", 1.99f},
                {"Cake", 4.99f},
                {"Sugar", 1.99f}
            };

            List<string> cart = new List<string>();

            bool isShopping = true;
            
            string menu = $"""
                           ========= MENU =========
                           [1] - Show catalog
                           [2] - Show cart
                           [3] - Add item to cart
                           [4] - Remove item from cart
                           [5] - Checkout and exit
                           """;
            
            int answer;
            while(isShopping)
            {
                Console.WriteLine($"{menu}\n");
                answer = IntInput("Choose option: ");
                switch (answer)
                {
                    case 1:
                        ShowCatalog(catalog);
                        break;
                    case 2:
                        ShowCart(cart);
                        break;
                    case 3:
                        AddToCart(catalog, cart);
                        break;
                    case 4:
                        RemoveFromCart(cart, catalog);
                        break;
                    case 5:
                        float check  = CalculateTotal(cart, catalog);
                        string receipt = $"""
                                          ========= CHECK =========
                                          Items in cart: {string.Join(", ", cart)}
                                          Item count: {cart.Count}
                                          Total: {check}
                                          =========================
                                          """;
                        Console.WriteLine(receipt);
                        isShopping = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option, choose again!");
                        break;
                }
            }
        }
        
        private static int IntInput(string text)
        {
            int result;
            do
            {
                Console.Write($"{text}");
            } while(!int.TryParse(Console.ReadLine(), out result));
            return result;
        }

        private static string ItemInput(String text, Dictionary<string, float> catalog)
        {
            string result;
            do
            {
                Console.Write($"{text}");
                result = Console.ReadLine();
            } while (!catalog.ContainsKey(result));
            return result;
        }

        private static void ShowCatalog(Dictionary<string, float> catalog)
        {
            Console.WriteLine("========= CATALOG =========");
            foreach (KeyValuePair<string, float> pair in catalog)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}$");
            }
            Console.WriteLine("==================\n");
        }

        private static void ShowCart(List<string> cart)
        {
            Console.WriteLine($"Your cart: [{string.Join(", ", cart)}]");
        }

        private static void AddToCart(Dictionary<string, float> catalog, List<string> cart)
        {
            ShowCatalog(catalog);
            string itemName = ItemInput("Enter item to add to the cart: ", catalog);
            cart.Add(itemName);
        }

        private static void RemoveFromCart(List<string> cart, Dictionary<string, float> catalog)
        {
            ShowCart(cart);
            string itemName = ItemInput("Enter item to remove from the cart: ", catalog);

            if (cart.Contains(itemName))
            {
                cart.Remove(itemName);
            }
            else
            {
                Console.WriteLine($"There is no item {itemName} in the cart, nothing to delete!");
            }
            
        }

        private static float CalculateTotal(List<string> cart, Dictionary<string, float> catalog)
        {
            float total = 0.0f;
            for (int i = 0; i < cart.Count; i++)
            {
                total += catalog[cart[i]];
            }

            return MathF.Round(total, 2);
        }
    }
}

