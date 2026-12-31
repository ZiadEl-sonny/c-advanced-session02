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

            // <========================== 03 : Custom Report Generator ===========================>
            // 3.1 Print Reports — Action<Product> => "print this one my way".
            PrintSection("Short Report");
            ReportGenerator.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));
            PrintSection("Detailed Report");
            ReportGenerator.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));


            // 3.2 Transform Products — Func<Product, TResult> => "turn this into something else".
            PrintSection("Summary List");
            List<string> summaries = ReportGenerator.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (string summary in summaries)
                Console.WriteLine(summary);
            PrintSection("Price Labels");
            List<string> labels = ReportGenerator.TransformProducts(catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
            for (int i = 0; i < catalog.Count; i++)
                Console.WriteLine($"{catalog[i].Name}: {labels[i]}");




            // 3.3 Filter Products — Predicate<Product> for "keep the items that match".
            PrintSection("Low-Stock Alert");
            List<Product> lowStock = ReportGenerator.FilterProducts(catalog, p => p.Stock < 20);
            foreach (Product product in lowStock)
                Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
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

    

