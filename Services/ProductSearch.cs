using c_advanced_session02.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session02.Services
{
    public static class ProductSearch
    {
        //  Func<Product, bool> — it takes one Product and returns a bool.

        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new();
            foreach (Product product in products)
            {
                if (filter(product))
                    result.Add(product);
            }
            return result;
        }
    }
    
}
