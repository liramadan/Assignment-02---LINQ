using ASSLINQ;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main()
    {
        #region 1. Get first Product out of Stock 
        //List<Product> products = new List<Product>
        //{
        //    new Product { ProductID = 1, ProductName = "Laptop", UnitsInStock = 10 },
        //    new Product { ProductID = 2, ProductName = "Mouse", UnitsInStock = 0 },   // Out of stock
        //    new Product { ProductID = 3, ProductName = "Keyboard", UnitsInStock = 5 },
        //    new Product { ProductID = 4, ProductName = "Monitor", UnitsInStock = 0 }  // Out of stock
        //};


        //var firstOutOfStock = products.FirstOrDefault(p => p.UnitsInStock == 0);

        //if (firstOutOfStock != null)
        //    Console.WriteLine($"First product out of stock: {firstOutOfStock.ProductName}");
        //else
        //    Console.WriteLine("No product is out of stock.");
        #endregion
        #region 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
        //List<Product> products = new List<Product>
        //{
        //    new Product { ProductID = 1, ProductName = "Mouse", UnitPrice = 200 },
        //    new Product { ProductID = 2, ProductName = "Keyboard", UnitPrice = 500 },
        //    new Product { ProductID = 3, ProductName = "Laptop", UnitPrice = 1500 },
        //    new Product { ProductID = 4, ProductName = "Monitor", UnitPrice = 800 }
        //};

        //Product firstExpensive = products.FirstOrDefault(p => p.UnitPrice > 1000);

        //if (firstExpensive != null)
        //    Console.WriteLine($"First product with price > 1000: {firstExpensive.ProductName} ({firstExpensive.UnitPrice})");
        //else
        //    Console.WriteLine("No product found with price > 1000");
        #endregion
        #region 3. Retrieve the second number greater than 5   Int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

        //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

        //int secondNum = Arr
        //    .Where(n => n > 5)  
        //    .Skip(1)            
        //    .FirstOrDefault();  

        //if (secondNum != 0)
        //    Console.WriteLine($"The second number greater than 5 is: {secondNum}");
        //else
        //    Console.WriteLine("There is no second number greater than 5.");
        #endregion
        #region LINQ - Aggregate Operators 1. Uses Count to get the number of odd numbers in the array Int [] Arr = {5, 4, 1, 3, 9, 8, 6, 7, 2, 0};

        //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


        //int oddCount = Arr.Count(n => n % 2 != 0);

        //Console.WriteLine($"Number of odd numbers = {oddCount}");

        #endregion

        #region 2.Return a list of customers and how many orders each has.

        //List<Customer> customers = new List<Customer>
        //{
        //    new Customer { CustomerID = "A", CustomerName = "Ali" },
        //    new Customer { CustomerID = "B", CustomerName = "Sara" },
        //    new Customer { CustomerID = "C", CustomerName = "Omar" }
        //};

        //List<Order> orders = new List<Order>
        //{
        //    new Order { OrderID = 1,  CustomerID = "A" },
        //    new Order { OrderID = 2,  CustomerID = "B" },
        //    new Order { OrderID = 3,  CustomerID = "C" }
        //};


        //var result = from c in customers
        //             join o in orders
        //             on c.CustomerID equals o.CustomerID into customerOrders
        //             select new
        //             {
        //                 CustomerName = c.CustomerName,
        //                 OrdersCount = customerOrders.Count()
        //             };


        //foreach (var item in result)
        //{
        //    Console.WriteLine($"{item.CustomerName} - Orders: {item.OrdersCount}");
        //}

        #endregion

        #region 3. Return a list of categories and how many products each has


        //List<Product> products = new List<Product>
        //{
        //    new Product { ProductID = 1, ProductName = "Laptop", Category = "1" },
        //    new Product { ProductID = 2, ProductName = "Mobile", Category = "1" },
        //    new Product { ProductID = 3, ProductName = "T-Shirt", Category = "2" },
        //    new Product { ProductID = 4, ProductName = "Novel", Category = "3" },
        //    new Product { ProductID = 5, ProductName = "Notebook", Category = "3" }
        //};


        //var result = products
        //    .GroupBy(p => p.Category)
        //    .Select(g => new
        //    {
        //        Category = g.Key,
        //        ProductsCount = g.Count()
        //    });

        //foreach (var item in result)
        //{
        //    Console.WriteLine($"Category {item.Category} - Products: {item.ProductsCount}");
        //}
        #endregion

        #region 4. Get the total of the numbers in an array. Int [] Arr = {5, 4, 1, 3, 9, 8, 6, 7, 2, 0};
        //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };


        //int total = Arr.Sum();

        //Console.WriteLine($"Total = {total}");
        #endregion

        #region 5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

        //Console.OutputEncoding = Encoding.UTF8; // ✅ يخلي الكونسول يطبع عربي مظبوط

        //try
        //{

        //    string[] words = File.ReadAllLines(@"C:\Users\hp\source\repos\Assignment 02 - LINQ\Assignment 02 - LINQ\bin\Debug\net9.0\dictionary_english.txt");


        //    int totalCharacters = words.Sum(w => w.Length);

        //    Console.WriteLine($"✅ مجموع الحروف في كل الكلمات = {totalCharacters}");
        //}
        //catch (FileNotFoundException)
        //{
        //    Console.WriteLine("❌ الملف غير موجود، تأكد من المسار.");
        //}
        //catch (Exception ex)
        //{
        //    Console.WriteLine($"حدث خطأ: {ex.Message}");
        //}
        #endregion

        #region 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).



        //try
        //{
        //    // اقرأ الكلمات من الملف
        //    string[] words = File.ReadAllLines(@"C:\Users\hp\source\repos\Assignment 02 - LINQ\Assignment 02 - LINQ\bin\Debug\net9.0\dictionary_english.txt");

        //    // هات طول أقصر كلمة
        //    int shortestLength = words.Min(w => w.Length);

        //    Console.WriteLine($"✅ طول أقصر كلمة في القاموس = {shortestLength}");
        //}
        //catch (FileNotFoundException)
        //{
        //    Console.WriteLine("❌ الملف غير موجود، تأكد من المسار.");
        //}
        //catch (Exception ex)
        //{
        //    Console.WriteLine($"حدث خطأ: {ex.Message}");
        //}
        #endregion

        #region 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
        //try
        //{

        //    string[] words = File.ReadAllLines(
        //        @"C:\Users\hp\source\repos\Assignment 02 - LINQ\Assignment 02 - LINQ\bin\Debug\net9.0\dictionary_english.txt");


        //    int longestLength = words.Max(w => w.Length);

        //    Console.WriteLine($"✅ طول أطول كلمة في القاموس = {longestLength}");
        //}
        //catch (FileNotFoundException)
        //{
        //    Console.WriteLine("❌ الملف غير موجود، تأكد من المسار.");
        //}
        //catch (Exception ex)
        //{
        //    Console.WriteLine($"حدث خطأ: {ex.Message}");
        //}


        #endregion
        #region 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

        //try
        //{

        //    string[] words = File.ReadAllLines(
        //        @"C:\Users\hp\source\repos\Assignment 02 - LINQ\Assignment 02 - LINQ\bin\Debug\net9.0\dictionary_english.txt");


        //    double avgLength = words.Average(w => w.Length);

        //    Console.WriteLine($"✅ متوسط طول الكلمات في القاموس = {avgLength:F2}");
        //}
        //catch (FileNotFoundException)
        //{
        //    Console.WriteLine("❌ الملف غير موجود، تأكد من المسار.");
        //}
        //catch (Exception ex)
        //{
        //    Console.WriteLine($"حدث خطأ: {ex.Message}");
        //}

        #endregion

        #region 9. Get the total units in stock for each product category.
        //    var totalUnitsPerCategory = ASSLINQ.ListGenerators.ProductList
        //.GroupBy(p => p.Category)
        //.Select(g => new
        //{
        //    Category = g.Key,
        //    TotalUnitsInStock = g.Sum(p => p.UnitsInStock)
        //});

        //    foreach (var item in totalUnitsPerCategory)
        //    {
        //        Console.WriteLine($"{item.Category} => {item.TotalUnitsInStock}");
        //    }


        #endregion

        #region 10. Get the cheapest price among each category's products
        //var cheapestPricePerCategory = ASSLINQ.ListGenerators.ProductList
        //    .GroupBy(p => p.Category)
        //    .Select(g => new
        //    {
        //        Category = g.Key,
        //        CheapestPrice = g.Min(p => p.UnitPrice)
        //    });

        //foreach (var item in cheapestPricePerCategory)
        //{
        //    Console.WriteLine($"{item.Category} => Cheapest Price: {item.CheapestPrice}");
        //}
        #endregion

        #region 11. Get the products with the cheapest price in each category (Use let)
        //     var cheapestProductsPerCategory =
        //    from p in ASSLINQ.ListGenerators.ProductList
        //    group p by p.Category into g
        //    let minPrice = g.Min(x => x.UnitPrice)
        //    from p2 in g
        //    where p2.UnitPrice == minPrice
        //    select new
        //    {
        //        Category = g.Key,
        //        ProductName = p2.ProductName,
        //        Price = p2.UnitPrice
        //    };

        //foreach (var item in cheapestProductsPerCategory)
        //{
        //    Console.WriteLine($"{item.Category} => {item.ProductName} ({item.Price})");
        //}
        #endregion

        #region 12. Get the most expensive price among each category's products
        //var mostExpensivePricePerCategory = ASSLINQ.ListGenerators.ProductList
        //    .GroupBy(p => p.Category)
        //    .Select(g => new
        //    {
        //        Category = g.Key,
        //        MaxPrice = g.Max(p => p.UnitPrice)
        //    });

        //foreach (var item in mostExpensivePricePerCategory)
        //{
        //    Console.WriteLine($"{item.Category} => Most Expensive Price: {item.MaxPrice}");
        //}
        #endregion

        #region 13. Get the products with the most expensive price in each category
        //var mostExpensiveProductsPerCategory =
        //    from p in ASSLINQ.ListGenerators.ProductList
        //    group p by p.Category into g
        //    let maxPrice = g.Max(x => x.UnitPrice)
        //    from p2 in g
        //    where p2.UnitPrice == maxPrice
        //    select new
        //    {
        //        Category = g.Key,
        //        ProductName = p2.ProductName,
        //        Price = p2.UnitPrice
        //    };

        //foreach (var item in mostExpensiveProductsPerCategory)
        //{
        //    Console.WriteLine($"{item.Category} => {item.ProductName} ({item.Price})");
        //}
        #endregion


        #region 14. Get the average price of each category's products
        //var averagePricePerCategory = ASSLINQ.ListGenerators.ProductList
        //    .GroupBy(p => p.Category)
        //    .Select(g => new
        //    {
        //        Category = g.Key,
        //        AvgPrice = g.Average(p => p.UnitPrice)
        //    });

        //foreach (var item in averagePricePerCategory)
        //{
        //    Console.WriteLine($"{item.Category} => Average Price: {item.AvgPrice:F2}");
        //}
        #endregion

        #region 1. Find the unique Category names from Product List
        //var uniqueCategories = ASSLINQ.ListGenerators.ProductList
        //    .Select(p => p.Category)
        //    .Distinct();

        //Console.WriteLine("✅ Unique Categories:");
        //foreach (var category in uniqueCategories)
        //{
        //    Console.WriteLine(category);
        //}
        #endregion


        #region 2. Produce a Sequence containing the unique first letter from both product and customer names.
        //var uniqueFirstLetters = ASSLINQ.ListGenerators.ProductList
        //    .Select(p => p.ProductName[0])
        //    .Union(ASSLINQ.ListGenerators.CustomerList.Select(c => c.CustomerName[0]));

        //Console.WriteLine("\n✅ Unique First Letters (Products + Customers):");
        //foreach (var letter in uniqueFirstLetters)
        //{
        //    Console.WriteLine(letter);
        //}
        #endregion

        #region 3. Create one sequence that contains the common first letter from both product and customer names.
        //var commonFirstLetters = ASSLINQ.ListGenerators.ProductList
        //    .Select(p => p.ProductName[0])
        //    .Intersect(ASSLINQ.ListGenerators.CustomerList.Select(c => c.CustomerName[0]));

        //Console.WriteLine("\n✅ Common First Letters:");
        //foreach (var letter in commonFirstLetters)
        //{
        //    Console.WriteLine(letter);
        //}
        #endregion


        #region 4. Create one sequence that contains the first letters of product names 

        //var productOnlyFirstLetters = ASSLINQ.ListGenerators.ProductList
        //    .Select(p => p.ProductName[0])
        //    .Except(ASSLINQ.ListGenerators.CustomerList.Select(c => c.CustomerName[0]));

        //Console.WriteLine("\n✅ Product-Only First Letters:");
        //foreach (var letter in productOnlyFirstLetters)
        //{
        //    Console.WriteLine(letter);
        //}
        #endregion

        #region 5. Create one sequence that contains the last Three Characters in each name 
        //// of all customers and products, including any duplicates.
        //var lastThreeChars = ASSLINQ.ListGenerators.ProductList
        //    .Select(p => p.ProductName.Length >= 3
        //                 ? p.ProductName.Substring(p.ProductName.Length - 3)
        //                 : p.ProductName)
        //    .Concat(ASSLINQ.ListGenerators.CustomerList.Select(c => c.CustomerName.Length >= 3
        //                                  ? c.CustomerName.Substring(c.CustomerName.Length - 3)
        //                                  : c.CustomerName));

        //Console.WriteLine("\n✅ Last 3 Characters (Products + Customers):");
        //foreach (var chars in lastThreeChars)
        //{
        //    Console.WriteLine(chars);
        //}
        #endregion



    }
}
