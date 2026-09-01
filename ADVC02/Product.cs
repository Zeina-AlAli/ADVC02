using System;
using System.Collections.Generic;
using System.Text;

namespace ADVC02
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; } // "Electronics", "Clothing", "Food", "Books"
        public double Price { get; set; }
        public int Stock { get; set; }

        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter) // SearchProducts method  
        {
            List<Product> result = new();

            foreach (var p in products)
            {
                if (filter(p))
                {
                    result.Add(p);

                }
            }
            return result;
        }

        //public bool ElectronicCategory(List<Product> products) => Category == "Electronics";
        //public bool CheaperThan50(List<Product> products) => Price < 50;
        //public bool InStock(List<Product> products) => Stock > 0;
        //public bool ClothingUnder1oo(List<Product> products) => Category == "Clothing" && Price <100;

        public static void PrintReport(List<Product> products, Action<Product> action) // print report method
        {
            foreach (var product in products)
            {
                action(product);
            }
        }


        public static List<string> TransformProducts(List<Product> products, Func<Product, string> transformer) // Transform Peoduct Method
        {
            List<string> result = new();
            foreach (var product in products)
            {
                result.Add(transformer(product));
            }
            return result;
        }

        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> filter)
        {
            List<Product> result = new();

            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }
    }
}
