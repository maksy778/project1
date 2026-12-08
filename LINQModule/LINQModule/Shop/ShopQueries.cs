using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LINQModule.Shop
{
    public class ShopQueries
    {
        // 1. Знайти товари певної категорії
        public static List<Product> FindByCategory(
            List<Product> products, string category)
        {
            return products
                .Where(p => p.Category == category)
                .ToList();
        }

        // 2. Знайти товари дорожчі за задану ціну
        public static List<Product> FindExpensive(
            List<Product> products, decimal price)
        {
            return products
                .Where(p => p.Price > price)
                .ToList();
        }

        // 3. Відсортувати товари за ціною
        public static List<Product> SortByPrice(
            List<Product> products)
        {
            return products
                .OrderBy(p => p.Price)
                .ToList();
        }

        // 4. Знайти три найдорожчі товари
        public static List<Product> TopThree(
            List<Product> products)
        {
            return products
                .OrderByDescending(p => p.Price)
                .Take(3)
                .ToList();
        }

        // 5. Порахувати кількість покупців
        public static int CountCustomers(
            List<Customer> customers)
        {
            return customers.Count();
        }

        // 6. Знайти середню ціну товарів
        public static decimal AveragePrice(
            List<Product> products)
        {
            if (products.Count == 0)
                return 0;

            return products.Average(p => p.Price);
        }

        // 7. Згрупувати товари за категоріями
        public static List<string> GroupByCategory(
            List<Product> products)
        {
            return products
                .GroupBy(p => p.Category)
                .Select(g => g.Key + ": " + g.Count())
                .ToList();
        }

        // 8. Знайти замовлення конкретного покупця
        public static List<Order> FindCustomerOrders(
            List<Order> orders, int customerId)
        {
            return orders
                .Where(o => o.CustomerId == customerId)
                .ToList();
        }
    }
}
