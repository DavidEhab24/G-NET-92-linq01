using LinqAssignmentSystem.Data;

var products = ListGenerators.ProductList;
var customers = ListGenerators.CustomerList;

#region Question 1 - Seafood Products (Name & Price)
//Console.WriteLine("=== Q1: Seafood Products ===");
//var q1 = products
//    .Where(p => p.Category == "Seafood")
//    .Select(p => new { p.ProductName, p.UnitPrice });

//foreach (var item in q1)
//{
//    Console.WriteLine($"{item.ProductName} - {item.UnitPrice:C}");
//}
#endregion

#region Question 2 - Only Product Names
//Console.WriteLine("\n=== Q2: Product Names ===");
//var q2 = products.Select(p => p.ProductName);

//foreach (var name in q2)
//{
//    Console.WriteLine(name);
//}
#endregion

#region Question 3 - Sort Products by UnitPrice (Ascending)
//Console.WriteLine("\n=== Q3: Products Sorted by UnitPrice (Ascending) ===");
//var q3 = products
//    .OrderBy(p => p.UnitPrice)
//    .Select(p => new { p.ProductName, p.UnitPrice });

//foreach (var item in q3)
//{
//    Console.WriteLine($"{item.ProductName} - {item.UnitPrice:C}");
//}
#endregion

#region Question 4 - UnitPrice Between 10 and 30
//Console.WriteLine("\n=== Q4: Products with UnitPrice Between 10 and 30 ===");
//var q4 = products
//    .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

//foreach (var p in q4)
//{
//    Console.WriteLine($"{p.ProductName} - {p.UnitPrice:C}");
//}
#endregion

#region Question 5 - In Stock & Condiments
//Console.WriteLine("\n=== Q5: In-Stock Condiments ===");
//var q5 = products
//    .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

//foreach (var p in q5)
//{
//    Console.WriteLine($"{p.ProductName} | Stock: {p.UnitsInStock} | Price: {p.UnitPrice:C}");
//}
#endregion

#region Question 6 - Anonymous Type (Name, Price, StockStatus)
//Console.WriteLine("\n=== Q6: Anonymous Type with StockStatus ===");
//var q6 = products.Select(p => new
//{
//    Name = p.ProductName,
//    Price = p.UnitPrice,
//    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
//});

//foreach (var item in q6)
//{
//    Console.WriteLine($"Name: {item.Name} | Price: {item.Price:C} | Status: {item.StockStatus}");
//}
#endregion

#region Question 7 - 1-Based Position with ProductName
//Console.WriteLine("\n=== Q7: 1-Based Position & ProductName ===");
//var q7 = products.Select((p, index) => $"{index + 1}. {p.ProductName}");

//foreach (var line in q7)
//{
//    Console.WriteLine(line);
//}
#endregion

#region Question 8 - Sort by Category Asc, then UnitPrice Desc
//Console.WriteLine("\n=== Q8: Sort by Category (Asc), then UnitPrice (Desc) ===");
//var q8 = products
//    .OrderBy(p => p.Category)
//    .ThenByDescending(p => p.UnitPrice);

//foreach (var p in q8)
//{
//    Console.WriteLine($"[{p.Category}] {p.ProductName} - {p.UnitPrice:C}");
//}
#endregion

#region Question 9 - Beverages Sorted by UnitsInStock Desc
//Console.WriteLine("\n=== Q9: Beverages Sorted by UnitsInStock (Desc) ===");
//var q9 = products
//    .Where(p => p.Category == "Beverages")
//    .OrderByDescending(p => p.UnitsInStock)
//    .Select(p => new { p.ProductName, p.UnitsInStock });

//foreach (var item in q9)
//{
//    Console.WriteLine($"{item.ProductName} | Stock: {item.UnitsInStock}");
//}
#endregion

#region Question 10 - Query Syntax with Compound From (Orders >= 1997)
//Console.WriteLine("\n=== Q10: Orders Placed in 1997 or Later (Query Syntax) ===");
//var q10 = from c in customers
//          from o in c.Orders
//          where o.OrderDate.Year >= 1997
//          select new { c.CustomerID, o.OrderDate };

//foreach (var order in q10)
//{
//    Console.WriteLine($"CustomerID: {order.CustomerID} | OrderDate: {order.OrderDate:yyyy-MM-dd}");
//}
#endregion

#region Question 11 - Position Number Alongside ProductName
//Console.WriteLine("\n=== Q11: Position Alongside ProductName ===");
//var q11 = products.Select((p, index) => new
//{
//    Position = index,
//    p.ProductName
//});

//foreach (var item in q11)
//{
//    Console.WriteLine($"Position: {item.Position} | ProductName: {item.ProductName}");
//}
#endregion

#region Question 12 - Sort by Word Length, then Case-Insensitive
//Console.WriteLine("\n=== Q12: Sort by Length, then Case-Insensitive ===");
//string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BIUeBeRrY", "ClOvEr", "cHeRry" };

//var q12 = arr
//    .OrderBy(w => w.Length)
//    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

//foreach (var word in q12)
//{
//    Console.WriteLine(word);
//}
#endregion

#region Question 13 - Digits Whose 2nd Letter is 'i', Reversed
//Console.WriteLine("\n=== Q13: Digits with 2nd Letter 'i' (Reversed) ===");
//string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

//var q13 = digits
//    .Where(d => d.Length > 1 && char.ToLower(d[1]) == 'i')
//    .Reverse()
//    .ToList();

//foreach (var digit in q13)
//{
//    Console.WriteLine(digit);
//}
#endregion