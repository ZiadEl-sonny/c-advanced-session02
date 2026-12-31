using c_advanced_session02.Models;
using c_advanced_session02.Services;

namespace c_advanced_session02
{
    internal class Program
    {

        private static bool _firstSection = true;
        public static void Main()
        {
            List<Product> catalog = ProductCatalog.GetProducts();
            // <=============================  01 : Smart Product Search =============================>
            // One method, four different lambdas. Func<Product, bool> carries the condition, so the
            // search engine itself stays untouched no matter how many filters are added later.
            PrintSection("Electronics");
            PrintProducts(ProductSearch.SearchProducts(catalog, p => p.Category == "Electronics"));
            PrintSection("Under $50");
            PrintProducts(ProductSearch.SearchProducts(catalog, p => p.Price < 50));
            PrintSection("In Stock");
            PrintProducts(ProductSearch.SearchProducts(catalog, p => p.Stock > 0));
            PrintSection("Clothing Under $100");
            PrintProducts(ProductSearch.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100));

        }


        private static void PrintProducts(List<Product> products)
        {
            foreach (Product product in products)
                Console.WriteLine($"{product.Name} - ${product.Price} (Stock: {product.Stock})");
        }
        private static void PrintSection(string title)
        {
            if (!_firstSection)
                Console.WriteLine();
            _firstSection = false;
            Console.WriteLine($"--- {title} ---");
        }



    }

    }

    

