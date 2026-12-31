using c_advanced_session02.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session02.Services
{

        public static class ReportGenerator
        {
            // Action<Product>:
            // the caller decides the format, this method only drives the loop.
            public static void PrintReport(List<Product> products, Action<Product> action)
            {
                foreach (Product product in products)
                {
                    action(product);
                }
            }
            //  Func<Product, TResult> — it takes one Product and returns a new value.
            
            //  new report formats are added without touching this method.
            public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transform)
            {
                List<TResult> result = new();
                foreach (Product product in products)
                {
                    result.Add(transform(product));
                }
                return result;
            }

            //  Predicate<Product> => "does this item match?".

            public static List<Product> FilterProducts(List<Product> products, Predicate<Product> match)
            {
                List<Product> result = new();
                foreach (Product product in products)
                {
                    if (match(product))
                        result.Add(product);
                }
                return result;
            }
        }
    }

