using System;
using System.Collections.Generic;
using LinqMastery.Models;

namespace LinqMastery.Data;

public static class SeedData
{
    public static readonly List<Category> Categories = new()
    {
        new(1, "Electronics", "Technology"),
        new(2, "Home & Kitchen", "Appliances"),
        new(3, "Books", "Media"),
        new(4, "Apparel", "Fashion")
    };

    public static readonly List<Product> Products = new()
    {
        new(101, "Ultra HD 4K Monitor", 1, 399.99m, 15, false),
        new(102, "Noise-Cancelling Headphones", 1, 149.50m, 30, false),
        new(103, "Mechanical Keyboard", 1, 89.99m, 0, false), // Out of stock
        new(104, "Vintage Leather Jacket", 4, 199.00m, 8, false),
        new(105, "Stainless Steel Cookware Set", 2, 129.99m, 12, false),
        new(106, "Smart Air Fryer", 2, 85.00m, 22, false),
        new(107, "C# in Depth (4th Edition)", 3, 44.95m, 45, false),
        new(108, "Designing Data-Intensive Apps", 3, 52.00m, 18, false),
        new(109, "Ergonomic Running Shoes", 4, 110.00m, 0, true), // Discontinued & out of stock
        new(110, "Wireless Gaming Mouse", 1, 49.99m, 50, false),
        new(111, "Ceramic Coffee Dripper", 2, 28.50m, 60, false),
        new(112, "Algorithms & Data Structures", 3, 38.00m, 5, false)
    };

    public static readonly List<Customer> Customers = new()
    {
        new(1, "Alice Morgan", "alice@example.com", "USA", "Platinum", new DateTime(2022, 3, 15)),
        new(2, "Bob Smith", "bob@example.com", "UK", "Gold", new DateTime(2023, 1, 20)),
        new(3, "Clara Vance", "clara@example.com", "Germany", "Standard", new DateTime(2023, 6, 10)),
        new(4, "David Tanaka", "david@example.com", "Japan", "Gold", new DateTime(2022, 11, 5)),
        new(5, "Elena Rostova", "elena@example.com", "Canada", "Standard", new DateTime(2024, 2, 1)),
        new(6, "Farhan Khan", "farhan@example.com", "India", "Platinum", new DateTime(2021, 8, 12))
    };

    public static readonly List<Order> Orders = new()
    {
        new(1001, 1, new DateTime(2024, 1, 15), "Delivered", "New York", 549.49m),
        new(1002, 2, new DateTime(2024, 1, 18), "Delivered", "London", 96.95m),
        new(1003, 1, new DateTime(2024, 2, 1), "Delivered", "New York", 199.00m),
        new(1004, 3, new DateTime(2024, 2, 14), "Shipped", "Berlin", 85.00m),
        new(1005, 4, new DateTime(2024, 3, 5), "Delivered", "Tokyo", 449.98m),
        new(1006, 6, new DateTime(2024, 3, 20), "Delivered", "Mumbai", 729.47m),
        new(1007, 2, new DateTime(2024, 4, 10), "Cancelled", "London", 149.50m),
        new(1008, 1, new DateTime(2024, 5, 2), "Processing", "New York", 399.99m),
        new(1009, 5, new DateTime(2024, 5, 12), "Delivered", "Toronto", 52.00m),
        new(1010, 6, new DateTime(2024, 6, 1), "Shipped", "Mumbai", 134.95m)
    };

    public static readonly List<OrderItem> OrderItems = new()
    {
        // Order 1001 (Alice)
        new(1, 1001, 101, 1, 399.99m, 0m),     // Monitor
        new(2, 1001, 102, 1, 149.50m, 0m),     // Headphones

        // Order 1002 (Bob)
        new(3, 1002, 107, 1, 44.95m, 0m),      // C# book
        new(4, 1002, 108, 1, 52.00m, 0m),      // Data-intensive book

        // Order 1003 (Alice)
        new(5, 1003, 104, 1, 199.00m, 0m),     // Leather Jacket

        // Order 1004 (Clara)
        new(6, 1004, 106, 1, 85.00m, 0m),      // Air Fryer

        // Order 1005 (David)
        new(7, 1005, 101, 1, 399.99m, 0m),     // Monitor
        new(8, 1005, 110, 1, 49.99m, 0m),      // Mouse

        // Order 1006 (Farhan)
        new(9, 1006, 101, 1, 399.99m, 0m),     // Monitor
        new(10, 1006, 105, 1, 129.99m, 0m),    // Cookware
        new(11, 1006, 104, 1, 199.00m, 0m),    // Jacket

        // Order 1007 (Bob - Cancelled)
        new(12, 1007, 102, 1, 149.50m, 0m),

        // Order 1008 (Alice)
        new(13, 1008, 101, 1, 399.99m, 0m),

        // Order 1009 (Elena)
        new(14, 1009, 108, 1, 52.00m, 0m),

        // Order 1010 (Farhan)
        new(15, 1010, 107, 1, 44.95m, 0m),
        new(16, 1010, 110, 1, 49.99m, 0m),
        new(17, 1010, 112, 1, 38.00m, 0m)
    };
}
