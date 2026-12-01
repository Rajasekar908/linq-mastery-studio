using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqMastery.Curriculum;

public static class TopicRepository
{
    private static readonly List<Topic> _topics = new()
    {
        // -----------------------------------------------------------------------------------------
        // 1. Where Filtering
        // -----------------------------------------------------------------------------------------
        new(
            Id: "01-where-filtering",
            Category: "1. Filtering & Projection",
            Title: "Filtering Data with Where",
            Difficulty: "Beginner",
            Summary: "Learn how to filter collections using predicates with the Where operator.",
            TheoryMarkdown: @"### What is `.Where()`?
The `.Where()` extension method filters a sequence of values based on a **predicate** (a function returning `bool`).

Only elements for which the predicate returns `true` are included in the resulting sequence.

```csharp
// Method Syntax (most common):
var inStock = products.Where(p => p.UnitsInStock > 0);

// Query Syntax:
var inStock = from p in products
              where p.UnitsInStock > 0
              select p;
```

#### Key Concept: Deferred Execution
LINQ queries are **deferred**. Calling `.Where(...)` does not immediately iterate over the list! The actual filtering happens when you iterate over the result (e.g. using `foreach`, `.ToList()`, or `.Count()`).",
            ProblemMarkdown: @"#### Challenge:
The warehouse team needs an active inventory list.

Write a method that returns all **active products** (where `IsDiscontinued == false`) that have **more than 10 units in stock** (`UnitsInStock > 10`).",
            AvailableDataDescription: "Parameter: `IEnumerable<Product> products`.\nProperties: `Id`, `Name`, `CategoryId`, `UnitPrice`, `UnitsInStock`, `IsDiscontinued`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<Product> Solve(IEnumerable<Product> products)
    {
        // TODO: Filter active products with UnitsInStock > 10
        return products;
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<Product> Solve(IEnumerable<Product> products)
    {
        return products.Where(p => !p.IsDiscontinued && p.UnitsInStock > 10);
    }
}",
            Hints: new()
            {
                "Use the `.Where()` operator on `products`.",
                "Combine conditions with `&&`: `p => !p.IsDiscontinued && p.UnitsInStock > 10`."
            },
            ParameterNames: new() { "products" }
        ),

        // -----------------------------------------------------------------------------------------
        // 2. Select Projection
        // -----------------------------------------------------------------------------------------
        new(
            Id: "02-select-projection",
            Category: "1. Filtering & Projection",
            Title: "Transforming Data with Select",
            Difficulty: "Beginner",
            Summary: "Transform elements from one type to another using the Select operator.",
            TheoryMarkdown: @"### What is `.Select()`?
`.Select()` projects each element of a sequence into a new form. This is also called **mapping** or **transformation**.

Instead of returning entire entity objects with sensitive or unnecessary fields, you can project into a custom DTO (Data Transfer Object) or anonymous type:

```csharp
// Projecting into a DTO:
var summaries = products.Select(p => new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock));

// Projecting into a single property (e.g., list of emails):
var emails = customers.Select(c => c.Email);
```",
            ProblemMarkdown: @"#### Challenge:
The front-end catalog only needs a light summary of products.

Filter all products with `UnitPrice < 100.00m`, and transform them into `ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock)`.",
            AvailableDataDescription: "Parameter: `IEnumerable<Product> products`.\nTarget DTO: `ProductSummaryDto(string Name, decimal Price, int Stock)`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<ProductSummaryDto> Solve(IEnumerable<Product> products)
    {
        // TODO: Filter UnitPrice < 100 and project into ProductSummaryDto
        return Enumerable.Empty<ProductSummaryDto>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<ProductSummaryDto> Solve(IEnumerable<Product> products)
    {
        return products
            .Where(p => p.UnitPrice < 100.00m)
            .Select(p => new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock));
    }
}",
            Hints: new()
            {
                "Chain `.Where(...)` followed by `.Select(...)`.",
                "Inside `.Select(p => new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock))`."
            },
            ParameterNames: new() { "products" }
        ),

        // -----------------------------------------------------------------------------------------
        // 3. Sorting & Ordering
        // -----------------------------------------------------------------------------------------
        new(
            Id: "03-sorting-ordering",
            Category: "2. Sorting & Partitioning",
            Title: "Sorting with OrderBy & ThenBy",
            Difficulty: "Beginner",
            Summary: "Sort sequences ascending or descending, and apply multi-level secondary sorting.",
            TheoryMarkdown: @"### Sorting Operators
- `OrderBy(x => x.Prop)`: Sorts ascending.
- `OrderByDescending(x => x.Prop)`: Sorts descending.
- `ThenBy(x => x.SecondaryProp)`: Subordinate secondary sort ascending.
- `ThenByDescending(x => x.SecondaryProp)`: Subordinate secondary sort descending.

> [!WARNING]
> Never call `OrderBy` twice in a row! Doing `items.OrderBy(x => x.A).OrderBy(x => x.B)` completely wipes out the first sort. Always use `ThenBy` for secondary keys.",
            ProblemMarkdown: @"#### Challenge:
Sort all `Customer` records:
1. First by `Country` in **alphabetical (ascending)** order.
2. Then by `RegisteredAt` in **most recent first (descending)** order.",
            AvailableDataDescription: "Parameter: `IEnumerable<Customer> customers`.\nProperties: `Id`, `Name`, `Email`, `Country`, `Tier`, `RegisteredAt`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<Customer> Solve(IEnumerable<Customer> customers)
    {
        // TODO: Order by Country ascending, then RegisteredAt descending
        return customers;
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<Customer> Solve(IEnumerable<Customer> customers)
    {
        return customers
            .OrderBy(c => c.Country)
            .ThenByDescending(c => c.RegisteredAt);
    }
}",
            Hints: new()
            {
                "Use `.OrderBy(c => c.Country)`.",
                "Chain with `.ThenByDescending(c => c.RegisteredAt)`."
            },
            ParameterNames: new() { "customers" }
        ),

        // -----------------------------------------------------------------------------------------
        // 4. Partitioning: Skip and Take
        // -----------------------------------------------------------------------------------------
        new(
            Id: "04-partitioning-pagination",
            Category: "2. Sorting & Partitioning",
            Title: "Pagination with Skip and Take",
            Difficulty: "Beginner",
            Summary: "Implement data paging by skipping and taking a slice of items.",
            TheoryMarkdown: @"### Pagination in LINQ
- `.Take(count)`: Takes the first `N` elements from the sequence.
- `.Skip(count)`: Bypasses the first `N` elements and returns the rest.

Together, they form the standard pagination pattern in APIs and databases:
```csharp
int pageSize = 10;
int pageNumber = 2; // 1-indexed

var page = items
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize);
```",
            ProblemMarkdown: @"#### Challenge:
Given the list of `orders`:
1. Order all orders by `OrderDate` **descending** (latest orders first).
2. Skip the first **2** orders.
3. Take the next **3** orders.",
            AvailableDataDescription: "Parameter: `IEnumerable<Order> orders`.\nProperties: `Id`, `CustomerId`, `OrderDate`, `Status`, `ShippingCity`, `TotalAmount`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<Order> Solve(IEnumerable<Order> orders)
    {
        // TODO: Sort by OrderDate descending, skip 2, take 3
        return orders;
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<Order> Solve(IEnumerable<Order> orders)
    {
        return orders
            .OrderByDescending(o => o.OrderDate)
            .Skip(2)
            .Take(3);
    }
}",
            Hints: new()
            {
                "Sort first using `.OrderByDescending(o => o.OrderDate)`.",
                "Then append `.Skip(2).Take(3)`."
            },
            ParameterNames: new() { "orders" }
        ),

        // -----------------------------------------------------------------------------------------
        // 5. Element Operators
        // -----------------------------------------------------------------------------------------
        new(
            Id: "05-element-operators",
            Category: "3. Elements & Quantifiers",
            Title: "Element Retrieval (First, Single, Default)",
            Difficulty: "Intermediate",
            Summary: "Safely find single elements with FirstOrDefault and SingleOrDefault.",
            TheoryMarkdown: @"### Element Operators Cheat Sheet
- `First()`: Returns the first item matching a condition. Throws an `InvalidOperationException` if empty!
- `FirstOrDefault()`: Returns the first item, or `null` / `default` if not found.
- `Single()`: Expects **exactly one** element. Throws if 0 items OR more than 1 item!
- `SingleOrDefault()`: Returns the single item, or `default` if empty. Throws if > 1 item!

```csharp
// Find customer by email or null if not registered:
var customer = customers.FirstOrDefault(c => c.Email == targetEmail);
```",
            ProblemMarkdown: @"#### Challenge:
Find the **most expensive product** in the `Electronics` category (`CategoryId == 1`) that is currently in stock (`UnitsInStock > 0`).

Return that single `Product` (or null if none exist).",
            AvailableDataDescription: "Parameter: `IEnumerable<Product> products`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static Product? Solve(IEnumerable<Product> products)
    {
        // TODO: Return the most expensive in-stock electronic product
        return null;
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static Product? Solve(IEnumerable<Product> products)
    {
        return products
            .Where(p => p.CategoryId == 1 && p.UnitsInStock > 0)
            .OrderByDescending(p => p.UnitPrice)
            .FirstOrDefault();
    }
}",
            Hints: new()
            {
                "Filter with `Where(p => p.CategoryId == 1 && p.UnitsInStock > 0)`.",
                "Sort descending by `UnitPrice`.",
                "Take the first element using `.FirstOrDefault()`."
            },
            ParameterNames: new() { "products" }
        ),

        // -----------------------------------------------------------------------------------------
        // 6. Quantifiers (Any, All, Contains)
        // -----------------------------------------------------------------------------------------
        new(
            Id: "06-quantifiers",
            Category: "3. Elements & Quantifiers",
            Title: "Checking Conditions with Any and All",
            Difficulty: "Beginner",
            Summary: "Test whether any or all elements satisfy a condition efficiently.",
            TheoryMarkdown: @"### Quantifier Operators
- `.Any(predicate)`: Returns `true` if **at least one** element matches. Exits early (short-circuits) as soon as it finds a match!
- `.All(predicate)`: Returns `true` if **every single** element matches. Short-circuits on the first non-match.
- `.Contains(value)`: Checks if a specific item exists in the collection.

```csharp
// Prefer Any() over Count() > 0!
// Bad: iterates entire list
if (orders.Where(o => o.Status == ""Pending"").Count() > 0) { ... }

// Good: stops immediately at first match!
if (orders.Any(o => o.Status == ""Pending"")) { ... }
```",
            ProblemMarkdown: @"#### Challenge:
Find all `Customer` records who have placed **at least one order with a `TotalAmount >= 500.00m`**.

Order the resulting customers by `Name` ascending.",
            AvailableDataDescription: "Parameters: `IEnumerable<Customer> customers`, `IEnumerable<Order> orders`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<Customer> Solve(
        IEnumerable<Customer> customers, 
        IEnumerable<Order> orders)
    {
        // TODO: Return customers with at least one order >= 500.00
        return customers;
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<Customer> Solve(
        IEnumerable<Customer> customers, 
        IEnumerable<Order> orders)
    {
        return customers
            .Where(c => orders.Any(o => o.CustomerId == c.Id && o.TotalAmount >= 500.00m))
            .OrderBy(c => c.Name);
    }
}",
            Hints: new()
            {
                "Filter `customers` with `.Where(c => orders.Any(...))`.",
                "Inside `Any`, match `o.CustomerId == c.Id && o.TotalAmount >= 500.00m`."
            },
            ParameterNames: new() { "customers", "orders" }
        ),

        // -----------------------------------------------------------------------------------------
        // 7. Aggregations
        // -----------------------------------------------------------------------------------------
        new(
            Id: "07-aggregations",
            Category: "4. Aggregations & Grouping",
            Title: "Calculating Totals, Averages, and Metrics",
            Difficulty: "Beginner",
            Summary: "Compute summary statistics using Count, Sum, Average, Min, and Max.",
            TheoryMarkdown: @"### Aggregate Methods
Aggregation methods execute immediately and return a single scalar value:
- `Count()`: Total elements matching a condition.
- `Sum(x => x.Amount)`: Sum of numeric values.
- `Average(x => x.Price)`: Mean of numeric values.
- `Min(x => x.Date)` / `Max(x => x.Total)`: Extremes.",
            ProblemMarkdown: @"#### Challenge:
The sales department needs financial metrics for delivered orders.

Calculate the **total revenue** (sum of `TotalAmount`) of all orders where `Status == ""Delivered""`.",
            AvailableDataDescription: "Parameter: `IEnumerable<Order> orders`.\nReturn type: `decimal`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static decimal Solve(IEnumerable<Order> orders)
    {
        // TODO: Sum TotalAmount for delivered orders
        return 0m;
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static decimal Solve(IEnumerable<Order> orders)
    {
        return orders
            .Where(o => o.Status == ""Delivered"")
            .Sum(o => o.TotalAmount);
    }
}",
            Hints: new()
            {
                "Filter with `.Where(o => o.Status == \"Delivered\")`.",
                "Calculate total with `.Sum(o => o.TotalAmount)`."
            },
            ParameterNames: new() { "orders" }
        ),

        // -----------------------------------------------------------------------------------------
        // 8. GroupBy
        // -----------------------------------------------------------------------------------------
        new(
            Id: "08-group-by",
            Category: "4. Aggregations & Grouping",
            Title: "Grouping with GroupBy",
            Difficulty: "Intermediate",
            Summary: "Organize items into buckets sharing a common key and aggregate per bucket.",
            TheoryMarkdown: @"### How `GroupBy` Works
`GroupBy(x => x.Key)` partitions elements into an `IEnumerable<IGrouping<TKey, TElement>>`. Each group has a `.Key` property and acts as an `IEnumerable` of the grouped elements.

```csharp
var ordersByCustomer = orders
    .GroupBy(o => o.CustomerId)
    .Select(g => new {
        CustomerId = g.Key,
        TotalOrders = g.Count(),
        TotalSpend = g.Sum(o => o.TotalAmount)
    });
```",
            ProblemMarkdown: @"#### Challenge:
Group all `Order` records by their `Status` (""Delivered"", ""Shipped"", etc.).

Return an `IEnumerable<KeyValuePair<string, int>>` where:
- Key is the `Status` string.
- Value is the count of orders in that status.
- Sorted by count descending.",
            AvailableDataDescription: "Parameter: `IEnumerable<Order> orders`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<KeyValuePair<string, int>> Solve(IEnumerable<Order> orders)
    {
        // TODO: Group by Status, count orders per status, order by count descending
        return Enumerable.Empty<KeyValuePair<string, int>>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<KeyValuePair<string, int>> Solve(IEnumerable<Order> orders)
    {
        return orders
            .GroupBy(o => o.Status)
            .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
            .OrderByDescending(kv => kv.Value);
    }
}",
            Hints: new()
            {
                "Call `.GroupBy(o => o.Status)`.",
                "Project with `.Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))`.",
                "Sort descending by `kv => kv.Value`."
            },
            ParameterNames: new() { "orders" }
        ),

        // -----------------------------------------------------------------------------------------
        // 9. Relational Joins
        // -----------------------------------------------------------------------------------------
        new(
            Id: "09-relational-join",
            Category: "5. Joins & Flattening",
            Title: "Inner Join Across Related Collections",
            Difficulty: "Intermediate",
            Summary: "Correlate elements from two collections based on matching keys.",
            TheoryMarkdown: @"### Inner Join in LINQ
The `.Join()` method correlates two collections using matching keys:

```csharp
var query = outer.Join(
    inner,
    outerKeySelector: o => o.KeyId,
    innerKeySelector: i => i.KeyId,
    resultSelector: (o, i) => new { o.Name, i.Detail }
);
```

#### Query Syntax vs Method Syntax for Joins:
Many developers find Query Syntax more readable for joins:
```csharp
var query = from p in products
            join c in categories on p.CategoryId equals c.Id
            select new { p.Name, CategoryName = c.Name };
```",
            ProblemMarkdown: @"#### Challenge:
Join `products` with `categories` on `CategoryId == Id`.

Filter for products with `UnitsInStock > 0`.

Project the result into an `IEnumerable<KeyValuePair<string, string>>` where:
- Key is `Product.Name`
- Value is `Category.Name`
- Sorted alphabetically by product name.",
            AvailableDataDescription: "Parameters: `IEnumerable<Product> products`, `IEnumerable<Category> categories`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<KeyValuePair<string, string>> Solve(
        IEnumerable<Product> products, 
        IEnumerable<Category> categories)
    {
        // TODO: Join products with categories, filter in-stock, sort by product name
        return Enumerable.Empty<KeyValuePair<string, string>>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<KeyValuePair<string, string>> Solve(
        IEnumerable<Product> products, 
        IEnumerable<Category> categories)
    {
        return products
            .Where(p => p.UnitsInStock > 0)
            .Join(
                categories,
                p => p.CategoryId,
                c => c.Id,
                (p, c) => new KeyValuePair<string, string>(p.Name, c.Name)
            )
            .OrderBy(kv => kv.Key);
    }
}",
            Hints: new()
            {
                "Filter `products` where `UnitsInStock > 0`.",
                "Use `.Join(categories, p => p.CategoryId, c => c.Id, (p, c) => new KeyValuePair<string, string>(p.Name, c.Name))`.",
                "Finish with `.OrderBy(kv => kv.Key)`."
            },
            ParameterNames: new() { "products", "categories" }
        ),

        // -----------------------------------------------------------------------------------------
        // 10. SelectMany
        // -----------------------------------------------------------------------------------------
        new(
            Id: "10-flattening-selectmany",
            Category: "5. Joins & Flattening",
            Title: "Flattening Lists with SelectMany",
            Difficulty: "Advanced",
            Summary: "Flatten sequences of sequences (one-to-many relationships) into a single sequence.",
            TheoryMarkdown: @"### What is `.SelectMany()`?
While `.Select()` projects 1 input item into 1 output item, `.SelectMany()` projects each element to an `IEnumerable<T>` and **flattens** the resulting sequences into one continuous stream.

Think of it like `flatMap` in other languages:
```csharp
// If each Customer has a List<Order> Orders:
var allOrders = customers.SelectMany(c => c.Orders);
```",
            ProblemMarkdown: @"#### Challenge:
Given the list of all `orderItems` across the store:
1. Find all distinct `ProductId`s that have been ordered with a `Quantity >= 2` in a single line item.
2. Return those Product IDs in ascending order as an `IEnumerable<int>`.",
            AvailableDataDescription: "Parameter: `IEnumerable<OrderItem> orderItems`.\nProperties: `Id`, `OrderId`, `ProductId`, `Quantity`, `UnitPrice`, `Discount`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<int> Solve(IEnumerable<OrderItem> orderItems)
    {
        // TODO: Find distinct ProductIds where Quantity >= 2, sorted ascending
        return Enumerable.Empty<int>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<int> Solve(IEnumerable<OrderItem> orderItems)
    {
        return orderItems
            .Where(oi => oi.Quantity >= 2)
            .Select(oi => oi.ProductId)
            .Distinct()
            .OrderBy(id => id);
    }
}",
            Hints: new()
            {
                "Filter with `Where(oi => oi.Quantity >= 2)`.",
                "Project to the ID with `Select(oi => oi.ProductId)`.",
                "Use `.Distinct()` to remove duplicates and `.OrderBy(id => id)`."
            },
            ParameterNames: new() { "orderItems" }
        ),

        // -----------------------------------------------------------------------------------------
        // 11. Complex Real-World Report
        // -----------------------------------------------------------------------------------------
        new(
            Id: "11-customer-spending-report",
            Category: "6. Real-World Business Reports",
            Title: "Master Challenge: Customer Spending Analytics",
            Difficulty: "Advanced",
            Summary: "Combine joins, grouping, and aggregations to construct a customer loyalty summary.",
            TheoryMarkdown: @"### Combining Multiple LINQ Operators
In real-world applications, reports combine multiple concepts:
1. Grouping orders by customer
2. Calculating aggregate totals
3. Joining with customer profiles
4. Formatting into DTOs
5. Sorting by top performers",
            ProblemMarkdown: @"#### Challenge:
Generate a customer spending report for delivered orders.

For each customer:
- Count how many orders have `Status == ""Delivered""`
- Sum their total spending on those delivered orders
- Return only customers who have placed **at least one delivered order**
- Project into `CustomerSpendingDto(c.Name, c.Tier, totalSpent, orderCount)`
- Sort by `totalSpent` **descending**.",
            AvailableDataDescription: "Parameters: `IEnumerable<Customer> customers`, `IEnumerable<Order> orders`.\nTarget DTO: `CustomerSpendingDto(string CustomerName, string Tier, decimal TotalSpent, int OrderCount)`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<CustomerSpendingDto> Solve(
        IEnumerable<Customer> customers, 
        IEnumerable<Order> orders)
    {
        // TODO: Build CustomerSpendingDto report for delivered orders sorted by TotalSpent descending
        return Enumerable.Empty<CustomerSpendingDto>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<CustomerSpendingDto> Solve(
        IEnumerable<Customer> customers, 
        IEnumerable<Order> orders)
    {
        var deliveredOrders = orders.Where(o => o.Status == ""Delivered"");

        return customers
            .Select(c =>
            {
                var custOrders = deliveredOrders.Where(o => o.CustomerId == c.Id).ToList();
                return new
                {
                    Customer = c,
                    Count = custOrders.Count,
                    Total = custOrders.Sum(o => o.TotalAmount)
                };
            })
            .Where(x => x.Count > 0)
            .OrderByDescending(x => x.Total)
            .Select(x => new CustomerSpendingDto(x.Customer.Name, x.Customer.Tier, x.Total, x.Count));
    }
}",
            Hints: new()
            {
                "Pre-filter delivered orders: `orders.Where(o => o.Status == \"Delivered\")`.",
                "For each customer, calculate `custOrders = delivered.Where(o => o.CustomerId == c.Id)`.",
                "Filter out customers where `orderCount == 0` and order by `TotalSpent` descending."
            },
            ParameterNames: new() { "customers", "orders" }
        )
    };

    public static IReadOnlyList<Topic> GetAll() => _topics;

    public static Topic? GetById(string id) =>
        _topics.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase));
}
