using System;
using System.Collections.Generic;
using System.Text;

namespace LinqAssignmentSystem.Data;

#region Models
//public class Product
//{
//    public int ProductID { get; set; }
//    public string ProductName { get; set; } = null!;
//    public string Category { get; set; } = null!;
//    public decimal UnitPrice { get; set; }
//    public int UnitsInStock { get; set; }
//}

//public class Order
//{
//    public int OrderID { get; set; }
//    public DateTime OrderDate { get; set; }
//    public decimal Total { get; set; }
//}

//public class Customer
//{
//    public string CustomerID { get; set; } = null!;
//    public string CompanyName { get; set; } = null!;
//    public string City { get; set; } = null!;
//    public string Country { get; set; } = null!;
//    public List<Order> Orders { get; set; } = new();
//}
#endregion



#region Sample Data Generator
//public static class ListGenerators
//{
//    public static List<Product> ProductList { get; } = new()
//    {
//        new Product { ProductID = 1, ProductName = "Chai", Category = "Beverages", UnitPrice = 18.00m, UnitsInStock = 39 },
//        new Product { ProductID = 2, ProductName = "Chang", Category = "Beverages", UnitPrice = 19.00m, UnitsInStock = 17 },
//        new Product { ProductID = 3, ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10.00m, UnitsInStock = 13 },
//        new Product { ProductID = 4, ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22.00m, UnitsInStock = 53 },
//        new Product { ProductID = 5, ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.35m, UnitsInStock = 0 },
//        new Product { ProductID = 6, ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25.00m, UnitsInStock = 120 },
//        new Product { ProductID = 7, ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30.00m, UnitsInStock = 15 },
//        new Product { ProductID = 8, ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40.00m, UnitsInStock = 6 },
//        new Product { ProductID = 9, ProductName = "Mishi Kobe Niku", Category = "Meat/Poultry", UnitPrice = 97.00m, UnitsInStock = 29 },
//        new Product { ProductID = 10, ProductName = "Ikura", Category = "Seafood", UnitPrice = 31.00m, UnitsInStock = 31 },
//        new Product { ProductID = 11, ProductName = "Queso Cabrales", Category = "Dairy Products", UnitPrice = 21.00m, UnitsInStock = 22 },
//        new Product { ProductID = 12, ProductName = "Queso Manchego La Pastora", Category = "Dairy Products", UnitPrice = 38.00m, UnitsInStock = 86 },
//        new Product { ProductID = 13, ProductName = "Konbu", Category = "Seafood", UnitPrice = 6.00m, UnitsInStock = 24 },
//        new Product { ProductID = 14, ProductName = "Tofu", Category = "Produce", UnitPrice = 23.25m, UnitsInStock = 35 },
//        new Product { ProductID = 15, ProductName = "Genen Shouyu", Category = "Condiments", UnitPrice = 15.50m, UnitsInStock = 39 },
//        new Product { ProductID = 16, ProductName = "Pavlova", Category = "Confections", UnitPrice = 17.45m, UnitsInStock = 29 },
//        new Product { ProductID = 17, ProductName = "Alice Mutton", Category = "Meat/Poultry", UnitPrice = 39.00m, UnitsInStock = 0 },
//        new Product { ProductID = 18, ProductName = "Carnarvon Tigers", Category = "Seafood", UnitPrice = 62.50m, UnitsInStock = 42 },
//        new Product { ProductID = 19, ProductName = "Teatime Chocolate Biscuits", Category = "Confections", UnitPrice = 9.20m, UnitsInStock = 25 },
//        new Product { ProductID = 20, ProductName = "Sir Rodney's Marmalade", Category = "Confections", UnitPrice = 81.00m, UnitsInStock = 40 },
//        new Product { ProductID = 21, ProductName = "Sir Rodney's Scones", Category = "Confections", UnitPrice = 10.00m, UnitsInStock = 3 },
//        new Product { ProductID = 22, ProductName = "Gustaf's Knackebrod", Category = "Grains/Cereals", UnitPrice = 21.00m, UnitsInStock = 104 },
//        new Product { ProductID = 23, ProductName = "Tunny", Category = "Seafood", UnitPrice = 4.50m, UnitsInStock = 20 },
//        new Product { ProductID = 24, ProductName = "Guaraná Fantástica", Category = "Beverages", UnitPrice = 4.50m, UnitsInStock = 20 }
//    };

//    public static List<Customer> CustomerList { get; } = new()
//    {
//        new Customer
//        {
//            CustomerID = "ALFKI",
//            CompanyName = "Alfreds Futterkiste",
//            City = "Berlin",
//            Country = "Germany",
//            Orders = new List<Order>
//            {
//                new Order { OrderID = 10643, OrderDate = new DateTime(1997, 8, 25), Total = 814.50m },
//                new Order { OrderID = 10692, OrderDate = new DateTime(1997, 10, 3), Total = 878.00m },
//                new Order { OrderID = 10702, OrderDate = new DateTime(1997, 10, 13), Total = 330.00m }
//            }
//        },
//        new Customer
//        {
//            CustomerID = "ANATR",
//            CompanyName = "Ana Trujillo Emparedados y helados",
//            City = "México D.F.",
//            Country = "Mexico",
//            Orders = new List<Order>
//            {
//                new Order { OrderID = 10308, OrderDate = new DateTime(1996, 9, 18), Total = 88.80m },
//                new Order { OrderID = 10625, OrderDate = new DateTime(1997, 8, 8), Total = 479.75m },
//                new Order { OrderID = 10759, OrderDate = new DateTime(1997, 11, 28), Total = 320.00m }
//            }
//        },
//        new Customer
//        {
//            CustomerID = "ANTON",
//            CompanyName = "Antonio Moreno Taquería",
//            City = "México D.F.",
//            Country = "Mexico",
//            Orders = new List<Order>
//            {
//                new Order { OrderID = 10573, OrderDate = new DateTime(1997, 6, 19), Total = 2082.00m },
//                new Order { OrderID = 10856, OrderDate = new DateTime(1998, 1, 28), Total = 660.00m }
//            }
//        },
//        new Customer
//        {
//            CustomerID = "AROUT",
//            CompanyName = "Around the Horn",
//            City = "London",
//            Country = "UK",
//            Orders = new List<Order>
//            {
//                new Order { OrderID = 10355, OrderDate = new DateTime(1996, 11, 15), Total = 480.00m },
//                new Order { OrderID = 10741, OrderDate = new DateTime(1997, 11, 14), Total = 285.00m }
//            }
//        }
//    };
//}
#endregion