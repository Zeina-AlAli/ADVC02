using System.ComponentModel.DataAnnotations;

namespace ADVC02
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Product> catalog = new()
            {
                 new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                 new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
                 new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                 new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                 new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                 new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                 new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                 new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                 new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                 new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
            };

            #region Task 01 : Smart Product Search

            //Console.WriteLine("--- Electronics Products ---");
            //var electronics =Product.SearchProducts(catalog, p => p.Category == "Electronics");
            //foreach (var product in electronics)
            //{
            //    Console.WriteLine($"{product.Name} - ${product.Price} (stock{product.Stock})");

            //}

            //Console.WriteLine(("\n--- Products Cheaper than $50 ---"));
            //var CheaperThan50 = Product.SearchProducts(catalog, p=> p.Price <50);
            //foreach(var product in CheaperThan50)
            //{
            //    Console.WriteLine($"{product.Name} - ${product.Price} (stock{product.Stock})");
            //}

            //Console.WriteLine(("\n--- In Stock ---"));
            //var Instock = Product.SearchProducts(catalog, p => p.Stock>0);
            //foreach(var product in Instock)
            //{
            //    Console.WriteLine($"{product.Name} - ${product.Price} (stock{product.Stock})");
            //}

            //Console.WriteLine(("\n--- Clothing Under $100 ---"));
            //var ClothingUnder100 = Product.SearchProducts(catalog, p => p.Category == "Clothing"&& p.Price < 100);
            //foreach(var product in ClothingUnder100)
            //{
            //    Console.WriteLine($"{product.Name} - ${product.Price} (stock{product.Stock})");
            //}

            #endregion

            #region Task 3.1 : Print Report 

            //Console.WriteLine("--- Short Report ---"); // short report
            //Product.PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price} "));

            //Console.WriteLine("\n--- Detailed Report ---"); // detailed report
            //Product.PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | ${p.Price} | Stock: {p.Stock}"));

            //// The Delegate Type used is Action that takes a Product as input (Product), it is used because it allows us to define a method without returning a value, which is suitable for printing reports  

            #endregion

        }
    }
}
