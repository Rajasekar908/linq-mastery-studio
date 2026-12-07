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
            ParameterNames: new() { "products" },
            SummaryThanglish: "Where operator use panni oru collection-la irukkura items-a condition base panni filter panna kathukkonga.",
            TheoryMarkdownThanglish: @"### `.Where()` na enna?
`.Where()` method oru list-la irukkura items-a namakku thevaiyana condition (`bool` return panra predicate) base panni **filter** panna use aagum.

Endha element-ku indha condition `true` aagudho, adhu mattum dhaan output sequence-la varum.

```csharp
// Method Syntax (romba common-a use panradhu):
var inStock = products.Where(p => p.UnitsInStock > 0);

// Query Syntax:
var inStock = from p in products
              where p.UnitsInStock > 0
              select p;
```

#### Mukkiyamana Concept: Deferred Execution
LINQ queries **deferred** execution follow pannum. Adhavadhu `.Where(...)` call pannum bodhe list full-a loop aagadhu! Neenga eppo result-a iterate panreengalo (like `foreach`, `.ToList()`, or `.Count()`), appo dhaan actual filtering nadakkum.",
            ProblemMarkdownThanglish: @"#### Challenge:
Warehouse team-ku ippo active inventory list venum.

Oru method ezhudhunga — adhu **active products** (`IsDiscontinued == false`) AND **10-ku mela stock irukkura** (`UnitsInStock > 10`) products mattum return pannanum.",
            HintsThanglish: new()
            {
                "`products` mela `.Where()` operator use pannunga.",
                "`&&` use panni rendu condition-ayum join pannunga: `p => !p.IsDiscontinued && p.UnitsInStock > 10`."
            }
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
// Method Syntax:
var summaries = products.Select(p => new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock));
var emails = customers.Select(c => c.Email);

// Query Syntax:
var summaries = from p in products
                select new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock);
var emails = from c in customers
             select c.Email;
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
            ParameterNames: new() { "products" },
            SummaryThanglish: "Select operator use panni oru type-la irukkura data-va vera oru type/format-ku maatha kathukkonga.",
            TheoryMarkdownThanglish: @"### `.Select()` na enna?
`.Select()` oru sequence-la irukkura ovvoru element-ayum pudhu form-ku **project (transform / map)** pannum.

Full entity object-a ella fields-odayum anuppuradhukku badhila, namakku thevaiyana fields mattum eduthu oru **DTO (Data Transfer Object)** alladhu single property-a maathalam:

```csharp
// Method Syntax:
var summaries = products.Select(p => new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock));
var emails = customers.Select(c => c.Email);

// Query Syntax:
var summaries = from p in products
                select new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock);
var emails = from c in customers
             select c.Email;
```",
            ProblemMarkdownThanglish: @"#### Challenge:
Front-end catalog-ku products-oda light summary mattum podhum.

`UnitPrice < 100.00m` irukkura products-a filter panni, adha `ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock)`-a transform panni return pannunga.",
            HintsThanglish: new()
            {
                "Modhalla `.Where(...)` podunga, adhukkapparam `.Select(...)` chain pannunga.",
                "`.Select` ulla `p => new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock)` nu ezhudhunga."
            }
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
> Never call `OrderBy` twice in a row! Doing `items.OrderBy(x => x.A).OrderBy(x => x.B)` completely wipes out the first sort. Always use `ThenBy` for secondary keys.

```csharp
// Method Syntax:
var sorted = customers
    .OrderBy(c => c.Country)
    .ThenByDescending(c => c.RegisteredAt);

// Query Syntax:
var sorted = from c in customers
             orderby c.Country ascending, c.RegisteredAt descending
             select c;
```",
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
            ParameterNames: new() { "customers" },
            SummaryThanglish: "OrderBy, OrderByDescending, ThenBy use panni data-va ascending/descending and multi-level sort panna kathukkonga.",
            TheoryMarkdownThanglish: @"### Sorting Operators
- `OrderBy(x => x.Prop)`: Ascending order (A-Z, chinna number-la irundhu periya number) sort pannum.
- `OrderByDescending(x => x.Prop)`: Descending order (Z-A, periya number-la irundhu chinna number) sort pannum.
- `ThenBy(x => x.SecondaryProp)`: Modhal sort same-a irundha, second level ascending sort pannum.
- `ThenByDescending(x => x.SecondaryProp)`: Second level descending sort pannum.

> [!WARNING]
> Thappiyum `OrderBy`-a rendu thadava continuous-a call pannadheenga! `items.OrderBy(x => x.A).OrderBy(x => x.B)` potta, first sort totally overwrite aayidum. Secondary sort-ku eppovum `ThenBy` / `ThenByDescending` dhaan use pannanum!

```csharp
// Method Syntax:
var sorted = customers
    .OrderBy(c => c.Country)
    .ThenByDescending(c => c.RegisteredAt);

// Query Syntax:
var sorted = from c in customers
             orderby c.Country ascending, c.RegisteredAt descending
             select c;
```",
            ProblemMarkdownThanglish: @"#### Challenge:
Ella `Customer` records-ayum sort pannunga:
1. Modhalla `Country` padi **alphabetical (ascending)** order-la sort pannunga.
2. Adhukkapparam `RegisteredAt` padi **pudhu date modhalla varra maadhiri (descending)** sort pannunga.",
            HintsThanglish: new()
            {
                "Modhalla `.OrderBy(c => c.Country)` use pannunga.",
                "Adhukku apparam `.ThenByDescending(c => c.RegisteredAt)` chain pannunga."
            }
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
            ParameterNames: new() { "orders" },
            SummaryThanglish: "Skip and Take use panni list-la irundhu oru specific slice/page mattum edukka (pagination) kathukkonga.",
            TheoryMarkdownThanglish: @"### LINQ-la Pagination
- `.Take(count)`: Sequence-oda modhal `N` elements mattum eduthukkum.
- `.Skip(count)`: Modhal `N` elements-a vittuttu (skip panni), meedhi irukkaradha return pannum.

Rendum serndhu APIs and websites-la **pagination** (Page 1, Page 2...) panna standard-a use aagum:
```csharp
int pageSize = 10;
int pageNumber = 2; // 2nd page

var page = items
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize);
```",
            ProblemMarkdownThanglish: @"#### Challenge:
Kuduthurukkura `orders` list-la irundhu:
1. Modhalla `OrderDate` **descending** (latest orders first) order-la sort pannunga.
2. First **2** orders-a skip pannunga.
3. Adhukku apparam varra **3** orders-a mattum edunga (`Take`).",
            HintsThanglish: new()
            {
                "First `.OrderByDescending(o => o.OrderDate)` use panni sort pannunga.",
                "Adhukku apparam `.Skip(2).Take(3)` append pannunga."
            }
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
            ParameterNames: new() { "products" },
            SummaryThanglish: "FirstOrDefault and SingleOrDefault use panni safe-a oru single element-a kandupudikka kathukkonga.",
            TheoryMarkdownThanglish: @"### Element Operators Quick Guide
- `First()`: Condition match aagura modhal item-a tharum. Aana oru item kooda illana **Exception** throw pannidum!
- `FirstOrDefault()`: Modhal matching item-a tharum; edhuvume illana safe-a `null` / `default` tharum.
- `Single()`: **Correct-a ore oru** item mattum dhaan irukkanum nu expect pannum. 0 items irundhalum, 1-ku mela irundhalum Exception varum!
- `SingleOrDefault()`: Ore item irundha adha tharum, illana `default` tharum. Aana 1-ku mela irundha Exception varum!

```csharp
// Email vechu customer-a thedurom, illana null:
var customer = customers.FirstOrDefault(c => c.Email == targetEmail);
```",
            ProblemMarkdownThanglish: @"#### Challenge:
`Electronics` category-la (`CategoryId == 1`), ippo stock-la irukkura (`UnitsInStock > 0`) **most expensive product** (adhigamana vilai) enna nu kandupudinga.

Andha ore oru `Product`-a return pannunga (edhuvum illana `null`).",
            HintsThanglish: new()
            {
                "`Where(p => p.CategoryId == 1 && p.UnitsInStock > 0)` pottu filter pannunga.",
                "`UnitPrice` padi descending sort pannunga.",
                "Modhal element-a edukka `.FirstOrDefault()` use pannunga."
            }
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
            ParameterNames: new() { "customers", "orders" },
            SummaryThanglish: "Any and All use panni list-la onnaavadhu alladhu ella items-um condition match aagudha nu fast-a check panna kathukkonga.",
            TheoryMarkdownThanglish: @"### Quantifier Operators
- `.Any(predicate)`: List-la **kammiyaachum oru** item condition match aanaalum `true` tharum. Modhal match kidaichadhum udane stop aayidum (fast!).
- `.All(predicate)`: List-la irukkura **ella** items-um match aana mattum dhaan `true` tharum. Oru item fail aanaalum udane `false` nu stop aayidum.
- `.Contains(value)`: Oru particular value list-la irukka nu check pannum.

```csharp
// Count() > 0 vida Any() dhaan best!
// Bad: list full-a count pannum
if (orders.Where(o => o.Status == ""Pending"").Count() > 0) { ... }

// Good: modhal match kidaichadhum ninnudum!
if (orders.Any(o => o.Status == ""Pending"")) { ... }
```",
            ProblemMarkdownThanglish: @"#### Challenge:
**Kammiyaachum oru order-la `TotalAmount >= 500.00m`** place panna ella `Customer` records-ayum kandupudinga.

Kidaikkura customers-a `Name` padi ascending order-la sort pannunga.",
            HintsThanglish: new()
            {
                "`customers` mela `.Where(c => orders.Any(...))` pottu filter pannunga.",
                "`Any` ulla `o.CustomerId == c.Id && o.TotalAmount >= 500.00m` nu check pannunga."
            }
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
            ParameterNames: new() { "orders" },
            SummaryThanglish: "Count, Sum, Average, Min, Max use panni total and summary calculations panna kathukkonga.",
            TheoryMarkdownThanglish: @"### Aggregate Methods
Aggregation methods immediately run aagi **ore oru single value** return pannum:
- `Count()`: Condition match aagura total items ennikkai.
- `Sum(x => x.Amount)`: Numbers ellathayum add (total) pannum.
- `Average(x => x.Price)`: Average (mean) value calculate pannum.
- `Min(x => x.Date)` / `Max(x => x.Total)`: Chinna / Periya value-a kandupudikkum.",
            ProblemMarkdownThanglish: @"#### Challenge:
Sales department-ku delivered orders-oda financial total venum.

`Status == ""Delivered""` irukkura ella orders-oda **total revenue** (`TotalAmount` ellathoda Sum) calculate panni return pannunga.",
            HintsThanglish: new()
            {
                "Modhalla `.Where(o => o.Status == \"Delivered\")` pottu filter pannunga.",
                "Adhukku apparam `.Sum(o => o.TotalAmount)` use panni total calculate pannunga."
            }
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
// Method Syntax:
var ordersByCustomer = orders
    .GroupBy(o => o.CustomerId)
    .Select(g => new {
        CustomerId = g.Key,
        TotalOrders = g.Count(),
        TotalSpend = g.Sum(o => o.TotalAmount)
    });

// Query Syntax:
var ordersByCustomer = from o in orders
                       group o by o.CustomerId into g
                       select new {
                           CustomerId = g.Key,
                           TotalOrders = g.Count(),
                           TotalSpend = g.Sum(o => o.TotalAmount)
                       };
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
            ParameterNames: new() { "orders" },
            SummaryThanglish: "GroupBy use panni ore maadhiri key irukkura items-a buckets-a pirichu ovvoru group-kum count/sum edukka kathukkonga.",
            TheoryMarkdownThanglish: @"### `GroupBy` eppadi work aagudhu?
`GroupBy(x => x.Key)` oru list-la irukkura items-a common key base panni thani thani **buckets (groups)**-a pirikkum (`IEnumerable<IGrouping<TKey, TElement>>`).

Ovvoru group `g`-kum:
- `g.Key` -> Andha group-oda key value (e.g., CustomerId or Status).
- `g` -> Andha group ulla irukkura items list (so `g.Count()`, `g.Sum(...)` ellam use pannalam).

```csharp
// Method Syntax:
var ordersByCustomer = orders
    .GroupBy(o => o.CustomerId)
    .Select(g => new {
        CustomerId = g.Key,
        TotalOrders = g.Count(),
        TotalSpend = g.Sum(o => o.TotalAmount)
    });

// Query Syntax:
var ordersByCustomer = from o in orders
                       group o by o.CustomerId into g
                       select new {
                           CustomerId = g.Key,
                           TotalOrders = g.Count(),
                           TotalSpend = g.Sum(o => o.TotalAmount)
                       };
```",
            ProblemMarkdownThanglish: @"#### Challenge:
Ella `Order` records-ayum avangaloda `Status` (""Delivered"", ""Shipped"", etc.) padi group pannunga.

`IEnumerable<KeyValuePair<string, int>>` return pannunga, adhula:
- Key -> `Status` string.
- Value -> Andha status-la irukkura orders count.
- Count padi **descending** order-la sort panni irukkanum.",
            HintsThanglish: new()
            {
                "`.GroupBy(o => o.Status)` call pannunga.",
                "`.Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))` use panni transform pannunga.",
                "`kv => kv.Value` padi descending sort pannunga."
            }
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
            ParameterNames: new() { "products", "categories" },
            SummaryThanglish: "Join use panni rendu different collections-a common ID/key vechu SQL maadhiri connect panna kathukkonga.",
            TheoryMarkdownThanglish: @"### LINQ-la Inner Join
SQL-la rendu tables-a join panra maadhiri, `.Join()` method matching key vechu rendu collections-a connect pannum:

```csharp
var query = outer.Join(
    inner,
    outerKeySelector: o => o.KeyId,
    innerKeySelector: i => i.KeyId,
    resultSelector: (o, i) => new { o.Name, i.Detail }
);
```

#### Join-ku Query Syntax vs Method Syntax:
Join ezhudhum bodhu neraya developers-ku Query Syntax romba readable-a irukkum:
```csharp
var query = from p in products
            join c in categories on p.CategoryId equals c.Id
            select new { p.Name, CategoryName = c.Name };
```",
            ProblemMarkdownThanglish: @"#### Challenge:
`products` and `categories`-a `CategoryId == Id` vechu join pannunga.

Stock-la irukkura (`UnitsInStock > 0`) products mattum filter pannunga.

Result-a `IEnumerable<KeyValuePair<string, string>>`-a return pannunga:
- Key -> `Product.Name`
- Value -> `Category.Name`
- Product name padi alphabetical order-la sort panni irukkanum.",
            HintsThanglish: new()
            {
                "First `products`-la `UnitsInStock > 0` filter pannunga.",
                "`.Join(categories, p => p.CategoryId, c => c.Id, (p, c) => new KeyValuePair<string, string>(p.Name, c.Name))` use pannunga.",
                "Last-la `.OrderBy(kv => kv.Key)` podunga."
            }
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
// Method Syntax:
var allOrders = customers.SelectMany(c => c.Orders);

// Query Syntax (multiple 'from' clauses):
var allOrders = from c in customers
                from o in c.Orders
                select o;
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
            ParameterNames: new() { "orderItems" },
            SummaryThanglish: "SelectMany and Distinct use panni nested lists-a flatten pannavum duplicate-free unique values edukkavum kathukkonga.",
            TheoryMarkdownThanglish: @"### `.SelectMany()` na enna?
`.Select()` 1 input-ku 1 output kudukkum. Aana `.SelectMany()` ovvoru element-kullayum irukkura inner list-a (`IEnumerable<T>`) eduthu, ellathayum **ore single flat list-a (flatten)** maathidum!

Mattha languages-la idha `flatMap` nu solluvanga:
```csharp
// Method Syntax:
var allOrders = customers.SelectMany(c => c.Orders);

// Query Syntax (rendu 'from' clauses):
var allOrders = from c in customers
                from o in c.Orders
                select o;
```
*(Note: Already flattened `orderItems` list kaila irundha, `Where` + `Select` + `Distinct` use panni unique items edukkalm!)*",
            ProblemMarkdownThanglish: @"#### Challenge:
Store-la irukkura ella `orderItems` list-la irundhu:
1. Oru single line item-la `Quantity >= 2` order pannirukkura ella **distinct (duplicate illadha) `ProductId`s**-a kandupudinga.
2. Andha Product IDs-a ascending order-la `IEnumerable<int>`-a return pannunga.",
            HintsThanglish: new()
            {
                "`Where(oi => oi.Quantity >= 2)` pottu filter pannunga.",
                "`Select(oi => oi.ProductId)` use panni ID mattum edunga.",
                "Duplicates remove panna `.Distinct()` pottu, `.OrderBy(id => id)` panni sort pannunga."
            }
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
            ParameterNames: new() { "customers", "orders" },
            SummaryThanglish: "Filtering, grouping, aggregations, and DTO projection ellathayum combine panni oru real-world customer spending report build pannunga.",
            TheoryMarkdownThanglish: @"### Multiple LINQ Operators-a Combine Panradhu
Real-world projects-la reports build pannum bodhu neraya LINQ concepts serndhu varum:
1. Orders-a filter / group panradhu
2. Customer-wise count and total spend calculate panradhu
3. Customer details kooda combine panradhu
4. Clean-a oru DTO-va project panradhu
5. Top spenders modhalla varra maadhiri sort panradhu",
            ProblemMarkdownThanglish: @"#### Challenge:
Delivered orders-ku oru customer spending report generate pannunga.

Ovvoru customer-kum:
- `Status == ""Delivered""` irukkura orders ethana nu count pannunga
- Andha delivered orders-la avanga spend panna total amount-a sum pannunga
- **Kammiyaachum oru delivered order** place panna customers-a mattum return pannunga
- Result-a `CustomerSpendingDto(c.Name, c.Tier, totalSpent, orderCount)`-a project pannunga
- `totalSpent` padi **descending** order-la sort pannunga.",
            HintsThanglish: new()
            {
                "Modhalla delivered orders-a filter pannikonga: `orders.Where(o => o.Status == \"Delivered\")`.",
                "Ovvoru customer-kum `custOrders = deliveredOrders.Where(o => o.CustomerId == c.Id).ToList()` calculate pannunga.",
                "`Count > 0` irukkura customers-a mattum eduthu `Total` descending sort pannunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 12. Set Operations
        // -----------------------------------------------------------------------------------------
        new(
            Id: "12-set-operations",
            Category: "7. Sets, Dictionaries & Pairing",
            Title: "Set Operations: DistinctBy, Union, Intersect & Except",
            Difficulty: "Intermediate",
            Summary: "Remove duplicates by key and compare two collections using Union, Intersect, and Except.",
            TheoryMarkdown: @"### Set Operators in LINQ
Set operators work on unique elements across one or two sequences:
- `.Distinct()` / `.DistinctBy(x => x.Key)`: Removes duplicates (`.DistinctBy` added in .NET 6+).
- `.Union(other)` / `.UnionBy(other, x => x.Key)`: Combines both sequences **without duplicates**.
- `.Intersect(other)`: Returns only elements present in **both** sequences.
- `.Except(other)`: Returns elements in the first sequence that are **NOT** in the second sequence.

```csharp
// Example: One product per category (DistinctBy)
var onePerCategory = products.DistinctBy(p => p.CategoryId);

// Example: VIP customer IDs who haven't placed any order yet
var inactiveVipIds = vipIds.Except(orderedCustomerIds);
```",
            ProblemMarkdown: @"#### Challenge:
Find all **Gold or Platinum** customer IDs (`Tier == ""Gold"" || Tier == ""Platinum""`) who have **NOT** placed any `""Delivered""` order yet.

Return those customer IDs (`IEnumerable<int>`) sorted in ascending order using `.Except(...)`.",
            AvailableDataDescription: "Parameters: `IEnumerable<Customer> customers`, `IEnumerable<Order> orders`.\nReturn type: `IEnumerable<int>`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<int> Solve(
        IEnumerable<Customer> customers,
        IEnumerable<Order> orders)
    {
        // TODO: Find Gold/Platinum customer IDs EXCEPT those with Delivered orders
        return Enumerable.Empty<int>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<int> Solve(
        IEnumerable<Customer> customers,
        IEnumerable<Order> orders)
    {
        var vipIds = customers
            .Where(c => c.Tier == ""Gold"" || c.Tier == ""Platinum"")
            .Select(c => c.Id);

        var deliveredCustomerIds = orders
            .Where(o => o.Status == ""Delivered"")
            .Select(o => o.CustomerId);

        return vipIds
            .Except(deliveredCustomerIds)
            .OrderBy(id => id);
    }
}",
            Hints: new()
            {
                "First get `vipIds` using `customers.Where(c => c.Tier == \"Gold\" || c.Tier == \"Platinum\").Select(c => c.Id)`.",
                "Get `deliveredCustomerIds` from `orders.Where(o => o.Status == \"Delivered\").Select(o => o.CustomerId)`.",
                "Subtract them with `vipIds.Except(deliveredCustomerIds).OrderBy(id => id)`."
            },
            ParameterNames: new() { "customers", "orders" },
            SummaryThanglish: "DistinctBy, Union, Intersect and Except use panni duplicates remove pannavum rendu lists-a compare pannavum kathukkonga.",
            TheoryMarkdownThanglish: @"### LINQ-la Set Operators
Rendu lists-a compare pannavum duplicates thookkavum set operators use aagum:
- `.Distinct()` / `.DistinctBy(x => x.Key)`: Duplicates remove pannum (`.DistinctBy` .NET 6+ la vandhadhu — oru property vechu unique items edukka!).
- `.Union(other)`: Rendu lists-ayum join pannum, aana **duplicates illama**.
- `.Intersect(other)`: Rendu lists-layum **common-a irukkura** items mattum tharum.
- `.Except(other)`: First list-la irundhu second list-la irukkura items-a **minus (subtract)** panni meedhi irukkaradha tharum.

```csharp
// Ovvoru category-layum oru product mattum edukka:
var onePerCategory = products.DistinctBy(p => p.CategoryId);

// Order podadha VIP customer IDs:
var inactiveVipIds = vipIds.Except(orderedCustomerIds);
```",
            ProblemMarkdownThanglish: @"#### Challenge:
**Gold alladhu Platinum** tier customers-la (`Tier == ""Gold"" || Tier == ""Platinum""`), idhuvaraikkum oru `""Delivered""` order kooda podadha customer IDs-a kandupudinga.

`.Except(...)` use panni andha customer IDs-a (`IEnumerable<int>`) ascending order-la return pannunga.",
            HintsThanglish: new()
            {
                "First `vipIds = customers.Where(c => c.Tier == \"Gold\" || c.Tier == \"Platinum\").Select(c => c.Id)` edunga.",
                "Next `deliveredCustomerIds = orders.Where(o => o.Status == \"Delivered\").Select(o => o.CustomerId)` edunga.",
                "Ippo `vipIds.Except(deliveredCustomerIds).OrderBy(id => id)` return pannunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 13. Left Outer Join with GroupJoin & SelectMany
        // -----------------------------------------------------------------------------------------
        new(
            Id: "13-left-join-groupjoin",
            Category: "5. Joins & Flattening",
            Title: "Left Outer Join with GroupJoin & SelectMany",
            Difficulty: "Intermediate",
            Summary: "Keep unmatched items (like SQL LEFT JOIN) using GroupJoin, SelectMany, and DefaultIfEmpty.",
            TheoryMarkdown: @"### Inner Join vs Left Outer Join
Normal `.Join()` drops items that have no match on the other side!
When you want **all items from the left collection** even if they have **0 matches** on the right (like a SQL `LEFT JOIN`), use `.GroupJoin()`:

```csharp
// Method Syntax (GroupJoin):
var result = products.GroupJoin(
    orderItems,
    p => p.Id,
    oi => oi.ProductId,
    (p, items) => new { ProductName = p.Name, TotalQty = items.Sum(i => i.Quantity) }
);

// Query Syntax (join ... into ...):
var resultQuery = from p in products
                  join oi in orderItems on p.Id equals oi.ProductId into items
                  select new { ProductName = p.Name, TotalQty = items.Sum(i => i.Quantity) };

// Flat SQL-style Left Outer Join (Method Syntax):
var flatLeftJoin = products
    .GroupJoin(orderItems, p => p.Id, oi => oi.ProductId, (p, items) => new { p, items })
    .SelectMany(x => x.items.DefaultIfEmpty(), (x, oi) => new { x.p.Name, Qty = oi?.Quantity ?? 0 });

// Flat SQL-style Left Outer Join (Query Syntax):
var flatLeftJoinQuery = from p in products
                        join oi in orderItems on p.Id equals oi.ProductId into items
                        from oi in items.DefaultIfEmpty()
                        select new { p.Name, Qty = oi?.Quantity ?? 0 };
```",
            ProblemMarkdown: @"#### Challenge:
For **every** `Product` in the catalog (even products that have **never been ordered**!), calculate the total `Quantity` sold across `orderItems`.

Return `IEnumerable<KeyValuePair<string, int>>` where:
- Key = `Product.Name`
- Value = Total quantity ordered (`0` if never ordered)
- Sorted by quantity **descending**, then by product name **ascending**.",
            AvailableDataDescription: "Parameters: `IEnumerable<Product> products`, `IEnumerable<OrderItem> orderItems`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<KeyValuePair<string, int>> Solve(
        IEnumerable<Product> products,
        IEnumerable<OrderItem> orderItems)
    {
        // TODO: GroupJoin products with orderItems so products with 0 orders appear with 0
        return Enumerable.Empty<KeyValuePair<string, int>>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<KeyValuePair<string, int>> Solve(
        IEnumerable<Product> products,
        IEnumerable<OrderItem> orderItems)
    {
        return products
            .GroupJoin(
                orderItems,
                p => p.Id,
                oi => oi.ProductId,
                (p, items) => new KeyValuePair<string, int>(p.Name, items.Sum(i => i.Quantity))
            )
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key);
    }
}",
            Hints: new()
            {
                "Use `products.GroupJoin(orderItems, p => p.Id, oi => oi.ProductId, (p, items) => ...)`.",
                "Inside the result selector, `items` is empty (`Sum` gives `0`) for products never ordered!",
                "Finish with `.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key)`."
            },
            ParameterNames: new() { "products", "orderItems" },
            SummaryThanglish: "GroupJoin, SelectMany, DefaultIfEmpty use panni match aagadha items-ayum serthu edukka (SQL LEFT JOIN maadhiri) kathukkonga.",
            TheoryMarkdownThanglish: @"### Inner Join vs Left Outer Join
Normal `.Join()` potta, right side-la match illadha items automatically drop aayidum.
Aana **left side-la irukkura ella items-um venum (0 matches irundhalum)** — adhavadhu SQL `LEFT JOIN` maadhiri — appo `.GroupJoin()` use pannanum!

```csharp
// Method Syntax (GroupJoin):
var result = products.GroupJoin(
    orderItems,
    p => p.Id,
    oi => oi.ProductId,
    (p, items) => new { ProductName = p.Name, TotalQty = items.Sum(i => i.Quantity) }
);

// Query Syntax (join ... into ...):
var resultQuery = from p in products
                  join oi in orderItems on p.Id equals oi.ProductId into items
                  select new { ProductName = p.Name, TotalQty = items.Sum(i => i.Quantity) };

// Flat Left Join (Method Syntax):
var flatLeftJoin = products
    .GroupJoin(orderItems, p => p.Id, oi => oi.ProductId, (p, items) => new { p, items })
    .SelectMany(x => x.items.DefaultIfEmpty(), (x, oi) => new { x.p.Name, Qty = oi?.Quantity ?? 0 });

// Flat Left Join (Query Syntax):
var flatLeftJoinQuery = from p in products
                        join oi in orderItems on p.Id equals oi.ProductId into items
                        from oi in items.DefaultIfEmpty()
                        select new { p.Name, Qty = oi?.Quantity ?? 0 };
```",
            ProblemMarkdownThanglish: @"#### Challenge:
Catalog-la irukkura **ovvoru `Product`-kum** (oru thadava kooda order aagadha products-um serthu!), `orderItems`-la irundhu total `Quantity` ethana sold aachu nu calculate pannunga.

`IEnumerable<KeyValuePair<string, int>>` return pannunga:
- Key = `Product.Name`
- Value = Total quantity ordered (order aagalana `0`)
- Quantity padi **descending**, adhe quantity irundha Product name padi **ascending** sort pannunga.",
            HintsThanglish: new()
            {
                "`products.GroupJoin(orderItems, p => p.Id, oi => oi.ProductId, (p, items) => ...)` use pannunga.",
                "Order aagadha product-ku `items` empty-a irukkum, so `items.Sum(i => i.Quantity)` automatically `0` tharum.",
                "Last-la `.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key)` podunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 14. MinBy, MaxBy & Custom Aggregate
        // -----------------------------------------------------------------------------------------
        new(
            Id: "14-minby-maxby-aggregate",
            Category: "4. Aggregations & Grouping",
            Title: "MinBy, MaxBy & Custom Aggregate",
            Difficulty: "Intermediate",
            Summary: "Find extreme objects directly with MinBy/MaxBy and build custom accumulations with Aggregate.",
            TheoryMarkdown: @"### `MinBy` & `MaxBy` (.NET 6+)
Before .NET 6, finding the most expensive `Product` required `.OrderByDescending(p => p.UnitPrice).FirstOrDefault()`, which sorts the whole list (`O(N log N)`).
Now you can do it in a single `O(N)` pass:
```csharp
var priciest = products.MaxBy(p => p.UnitPrice);
var cheapest = products.MinBy(p => p.UnitPrice);
```

### Custom `.Aggregate()`
`.Aggregate(seed, (accumulator, item) => ...)` lets you write **any** custom accumulation logic (like `reduce` in JavaScript):
```csharp
// Example: Multiply numbers or build custom totals
decimal totalStockValue = products.Aggregate(
    0m,
    (runningTotal, p) => runningTotal + (p.UnitPrice * p.UnitsInStock)
);
```",
            ProblemMarkdown: @"#### Challenge:
Calculate the **total inventory value** (`UnitPrice * UnitsInStock`) across all **active** products (`!IsDiscontinued`) using `.Aggregate(...)`.

Return the total `decimal` value.",
            AvailableDataDescription: "Parameter: `IEnumerable<Product> products`.\nReturn type: `decimal`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static decimal Solve(IEnumerable<Product> products)
    {
        // TODO: Filter active products and compute sum(UnitPrice * UnitsInStock) with Aggregate
        return 0m;
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static decimal Solve(IEnumerable<Product> products)
    {
        return products
            .Where(p => !p.IsDiscontinued)
            .Aggregate(0m, (total, p) => total + (p.UnitPrice * p.UnitsInStock));
    }
}",
            Hints: new()
            {
                "Filter first with `.Where(p => !p.IsDiscontinued)`.",
                "Use `.Aggregate(0m, (total, p) => total + (p.UnitPrice * p.UnitsInStock))`."
            },
            ParameterNames: new() { "products" },
            SummaryThanglish: "MinBy/MaxBy vechu extreme object-a directly edukka & Aggregate vechu custom calculations ezhudha kathukkonga.",
            TheoryMarkdownThanglish: @"### `MinBy` & `MaxBy` (.NET 6+)
Munnaadi most expensive `Product` edukka `.OrderByDescending(...).FirstOrDefault()` poduvom (full list-a sort pannum).
Ippo `.MaxBy()` / `.MinBy()` potta ore pass-la (`O(N)`) fast-a full object-ave kidaichidum:
```csharp
var priciest = products.MaxBy(p => p.UnitPrice);
var cheapest = products.MinBy(p => p.UnitPrice);
```

### Custom `.Aggregate()`
`.Aggregate(seed, (accumulator, item) => ...)` use panni namakku thevaiyana **endha custom calculation-um** (`reduce` maadhiri) loop panni compute pannalam:
```csharp
// Example: Ovvoru product-oda (Price * Stock) add panni total inventory value edukkuroam
decimal totalStockValue = products.Aggregate(
    0m,
    (runningTotal, p) => runningTotal + (p.UnitPrice * p.UnitsInStock)
);
```",
            ProblemMarkdownThanglish: @"#### Challenge:
Active-a irukkura (`!IsDiscontinued`) ella products-oda **total inventory value** (`UnitPrice * UnitsInStock`) enna nu `.Aggregate(...)` use panni calculate pannunga.

Total `decimal` value-a return pannunga.",
            HintsThanglish: new()
            {
                "First `.Where(p => !p.IsDiscontinued)` pottu active products edunga.",
                "Adhukku apparam `.Aggregate(0m, (total, p) => total + (p.UnitPrice * p.UnitsInStock))` use pannunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 15. ToDictionary, ToLookup & OfType
        // -----------------------------------------------------------------------------------------
        new(
            Id: "15-dictionaries-lookups",
            Category: "7. Sets, Dictionaries & Pairing",
            Title: "Fast Indexing: ToDictionary, ToLookup & OfType",
            Difficulty: "Intermediate",
            Summary: "Convert sequences into O(1) dictionaries/lookups and safely filter by runtime type with OfType.",
            TheoryMarkdown: @"### Conversion & Type Operators
- `.ToDictionary(k => k.Id, v => v.Name)`: Builds an immediate `Dictionary<TKey, TValue>` for `O(1)` lookups. **Note:** Keys MUST be unique (throws on duplicate keys!).
- `.ToLookup(k => k.CategoryId)`: Builds a 1-to-many `ILookup<TKey, TElement>` (like a dictionary of lists!). Never throws on duplicate keys or missing keys (returns empty sequence for missing keys!).
- `.OfType<T>()`: Filters an `IEnumerable` keeping only items of type `T` (safe; ignores non-matching types, unlike `.Cast<T>()` which throws!).

```csharp
var productById = products.ToDictionary(p => p.Id);
var productsByCategory = products.ToLookup(p => p.CategoryId);
var electronics = productsByCategory[1]; // Safe even if key 999 doesn't exist!
```",
            ProblemMarkdown: @"#### Challenge:
Create a fast lookup dictionary mapping `Product.Id` → `Product.Name` for all **active** products (`!IsDiscontinued`).

Sort by `Id` ascending first, then call `.ToDictionary(p => p.Id, p => p.Name)` and return the `Dictionary<int, string>`.",
            AvailableDataDescription: "Parameter: `IEnumerable<Product> products`.\nReturn type: `Dictionary<int, string>`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static Dictionary<int, string> Solve(IEnumerable<Product> products)
    {
        // TODO: Filter active products, order by Id, convert to Dictionary<int, string>
        return new Dictionary<int, string>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static Dictionary<int, string> Solve(IEnumerable<Product> products)
    {
        return products
            .Where(p => !p.IsDiscontinued)
            .OrderBy(p => p.Id)
            .ToDictionary(p => p.Id, p => p.Name);
    }
}",
            Hints: new()
            {
                "Filter with `.Where(p => !p.IsDiscontinued)` and `.OrderBy(p => p.Id)`.",
                "Convert with `.ToDictionary(p => p.Id, p => p.Name)`."
            },
            ParameterNames: new() { "products" },
            SummaryThanglish: "ToDictionary, ToLookup and OfType use panni fast key-lookup structures and type filtering panna kathukkonga.",
            TheoryMarkdownThanglish: @"### Conversion & Type Operators
- `.ToDictionary(k => k.Id, v => v.Name)`: Fast `O(1)` lookup-ku immediate-a `Dictionary<TKey, TValue>` create pannum. **Careful:** Keys unique-a irukkanum, duplicate key irundha Exception varum!
- `.ToLookup(k => k.CategoryId)`: Oru key-ku multiple items irukkura `ILookup<TKey, TElement>` create pannum (GroupBy + Dictionary maadhiri). Duplicate keys or missing keys irundhalum crash aagadhu!
- `.OfType<T>()`: Mixed collection-la irundhu specific type `T` items mattum safe-a filter pannum (`.Cast<T>()` maadhiri crash aagadhu).

```csharp
var productById = products.ToDictionary(p => p.Id);
var productsByCategory = products.ToLookup(p => p.CategoryId);
var electronics = productsByCategory[1]; // Key illanalum empty sequence varum, crash aagadhu!
```",
            ProblemMarkdownThanglish: @"#### Challenge:
Active-a irukkura (`!IsDiscontinued`) ella products-kum `Product.Id` → `Product.Name` map panra oru fast `Dictionary<int, string>` build pannunga.

Modhalla `Id` ascending order-la sort pannitu, `.ToDictionary(p => p.Id, p => p.Name)` return pannunga.",
            HintsThanglish: new()
            {
                "`.Where(p => !p.IsDiscontinued).OrderBy(p => p.Id)` podunga.",
                "Last-la `.ToDictionary(p => p.Id, p => p.Name)` call pannunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 16. Chunk, TakeWhile & SkipWhile
        // -----------------------------------------------------------------------------------------
        new(
            Id: "16-partitioning-batching",
            Category: "2. Sorting & Partitioning",
            Title: "Batching & Conditional Slicing: Chunk, TakeWhile, SkipWhile",
            Difficulty: "Intermediate",
            Summary: "Split collections into fixed-size batches with Chunk and slice conditionally with TakeWhile/SkipWhile.",
            TheoryMarkdown: @"### Batching & Conditional Partitioning
- `.Chunk(size)` (.NET 6+): Splits a sequence into batches (arrays) of at most `size` elements — super useful for batch database inserts or API rate-limiting!
- `.TakeWhile(predicate)`: Takes items **as long as** the condition is `true`, and **stops permanently** at the first `false`!
- `.SkipWhile(predicate)`: Skips items while the condition is `true`, then yields everything remaining.

> [!IMPORTANT]
> Unlike `.Where()`, `.TakeWhile()` stops immediately at the first element that fails the condition — so sorting your sequence first is critical!",
            ProblemMarkdown: @"#### Challenge:
Sort all `products` by `UnitPrice` **ascending** (cheapest first).

Then use `.TakeWhile(...)` to collect products while `UnitPrice < 100.00m`, and return their `Name`s (`IEnumerable<string>`).",
            AvailableDataDescription: "Parameter: `IEnumerable<Product> products`.\nReturn type: `IEnumerable<string>`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<string> Solve(IEnumerable<Product> products)
    {
        // TODO: Order by UnitPrice ascending, TakeWhile UnitPrice < 100, select Name
        return Enumerable.Empty<string>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<string> Solve(IEnumerable<Product> products)
    {
        return products
            .OrderBy(p => p.UnitPrice)
            .TakeWhile(p => p.UnitPrice < 100.00m)
            .Select(p => p.Name);
    }
}",
            Hints: new()
            {
                "Sort first using `.OrderBy(p => p.UnitPrice)`.",
                "Use `.TakeWhile(p => p.UnitPrice < 100.00m)` followed by `.Select(p => p.Name)`."
            },
            ParameterNames: new() { "products" },
            SummaryThanglish: "Chunk vechu data-va batches-a pirikkavum TakeWhile/SkipWhile vechu condition base-la slice pannavum kathukkonga.",
            TheoryMarkdownThanglish: @"### Batching & Conditional Slicing
- `.Chunk(size)` (.NET 6+): Periya list-a fixed size batches-a (`T[]`) pirikkum — bulk DB insert or API batching-ku romba useful!
- `.TakeWhile(predicate)`: Condition `true`-a irukkura varaikkum items eduthutte pogum; **modhal `false` vandhadhum permanently stop aayidum**!
- `.SkipWhile(predicate)`: Condition `true`-a irukkura varaikkum skip pannum, apparam meedhi ellathayum return pannum.

> [!IMPORTANT]
> `.Where()` full list-a check pannum, aana `.TakeWhile()` modhal `false`-la stop aayidum! Adhanala `.TakeWhile()` use panradhukku munnaadi `.OrderBy()` pottu sort panradhu romba mukkiyam.",
            ProblemMarkdownThanglish: @"#### Challenge:
Ella `products`-ayum `UnitPrice` **ascending** (kammi vilai modhalla) sort pannunga.

Adhukkapparam `.TakeWhile(...)` use panni `UnitPrice < 100.00m` irukkura varaikkum products eduthu, avangaloda `Name`s (`IEnumerable<string>`) return pannunga.",
            HintsThanglish: new()
            {
                "First `.OrderBy(p => p.UnitPrice)` pottu sort pannunga.",
                "Next `.TakeWhile(p => p.UnitPrice < 100.00m).Select(p => p.Name)` podunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 17. Concat, Zip, SequenceEqual & Range
        // -----------------------------------------------------------------------------------------
        new(
            Id: "17-sequence-pairing-concat",
            Category: "7. Sets, Dictionaries & Pairing",
            Title: "Pairing & Generating: Concat, Zip, SequenceEqual & Range",
            Difficulty: "Intermediate",
            Summary: "Generate number sequences with Range, combine with Concat, and pair lists side-by-side with Zip.",
            TheoryMarkdown: @"### Sequence Generation & Combining
- `Enumerable.Range(start, count)`: Generates consecutive integers (e.g., `Enumerable.Range(1, 3)` → `1, 2, 3`).
- `.Concat(second)`: Appends `second` after the first sequence (**keeps** duplicates, unlike `.Union()`).
- `.Zip(second, (a, b) => ...)`: Pairs elements from two sequences index-by-index (`(a[0], b[0])`, `(a[1], b[1])`, ...).
- `.SequenceEqual(second)`: Returns `true` only if both sequences have the exact same elements in the exact same order.

```csharp
var ranks = Enumerable.Range(1, 3);
var topFormatted = ranks.Zip(topProducts, (r, p) => $""#{r}: {p.Name}"");
```",
            ProblemMarkdown: @"#### Challenge:
Find the **top 3 most expensive products** (`OrderByDescending(p => p.UnitPrice).Take(3)`).

Pair them with `Enumerable.Range(1, 3)` using `.Zip(...)` to return `IEnumerable<string>` formatted exactly as:
`""#1: Ultra HD 4K Monitor""`, `""#2: ...""`, `""#3: ...""`.",
            AvailableDataDescription: "Parameter: `IEnumerable<Product> products`.\nReturn type: `IEnumerable<string>`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<string> Solve(IEnumerable<Product> products)
    {
        // TODO: Zip Enumerable.Range(1, 3) with top 3 priciest products
        return Enumerable.Empty<string>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<string> Solve(IEnumerable<Product> products)
    {
        var top3 = products
            .OrderByDescending(p => p.UnitPrice)
            .Take(3);

        return Enumerable.Range(1, 3)
            .Zip(top3, (rank, p) => $""#{rank}: {p.Name}"");
    }
}",
            Hints: new()
            {
                "Get the top 3 products: `products.OrderByDescending(p => p.UnitPrice).Take(3)`.",
                "Use `Enumerable.Range(1, 3).Zip(top3, (rank, p) => $\"#{rank}: {p.Name}\")`."
            },
            ParameterNames: new() { "products" },
            SummaryThanglish: "Enumerable.Range, Concat, Zip and SequenceEqual use panni sequences generate, pair and compare panna kathukkonga.",
            TheoryMarkdownThanglish: @"### Sequence Generation & Combining
- `Enumerable.Range(start, count)`: Continuous-a integers generate pannum (e.g., `Enumerable.Range(1, 3)` → `1, 2, 3`).
- `.Concat(second)`: Rendu lists-a join pannum (**duplicates irundhalum vachukkum**, `.Union()` maadhiri remove pannaadhu).
- `.Zip(second, (a, b) => ...)`: Rendu lists-a position-by-position pair pannum (`0` with `0`, `1` with `1`...).
- `.SequenceEqual(second)`: Rendu lists-layum ore items ore order-la irukka nu check pannum.

```csharp
var ranks = Enumerable.Range(1, 3);
var topFormatted = ranks.Zip(topProducts, (r, p) => $""#{r}: {p.Name}"");
```",
            ProblemMarkdownThanglish: @"#### Challenge:
**Top 3 most expensive products** (`OrderByDescending(p => p.UnitPrice).Take(3)`) edunga.

`Enumerable.Range(1, 3)` kooda `.Zip(...)` panni indha format-la `IEnumerable<string>` return pannunga:
`""#1: Ultra HD 4K Monitor""`, `""#2: ...""`, `""#3: ...""`.",
            HintsThanglish: new()
            {
                "Modhalla `top3 = products.OrderByDescending(p => p.UnitPrice).Take(3)` edunga.",
                "Adhukku apparam `Enumerable.Range(1, 3).Zip(top3, (rank, p) => $\"#{rank}: {p.Name}\")` return pannunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 18. Modern .NET 9 LINQ (CountBy, AggregateBy, Index)
        // -----------------------------------------------------------------------------------------
        new(
            Id: "18-dotnet9-modern-linq",
            Category: "8. Modern .NET 9 LINQ",
            Title: ".NET 9 Operators: CountBy, AggregateBy & Index",
            Difficulty: "Intermediate",
            Summary: "Use brand-new .NET 9 LINQ methods (CountBy, AggregateBy, Index) for cleaner, faster grouping.",
            TheoryMarkdown: @"### Brand-New in .NET 9!
Before .NET 9, counting or summing by a key required `.GroupBy(x => x.Key).Select(g => ...)`, which allocates intermediate `IGrouping` objects.

**.NET 9** introduced three super-clean methods:
1. **`.CountBy(keySelector)`**: Counts elements per key directly!
   ```csharp
   // Old way:
   orders.GroupBy(o => o.Status).Select(g => new KeyValuePair<string, int>(g.Key, g.Count()));
   // .NET 9 way:
   orders.CountBy(o => o.Status);
   ```
2. **`.AggregateBy(keySelector, seed, func)`**: Aggregates values per key without creating group objects!
   ```csharp
   var spendByCustomer = orders.AggregateBy(o => o.CustomerId, 0m, (sum, o) => sum + o.TotalAmount);
   ```
3. **`.Index()`**: Pairs every element with its 0-based index `(int Index, T Item)`!
   ```csharp
   foreach (var (index, product) in products.Index()) { ... }
   ```",
            ProblemMarkdown: @"#### Challenge:
Using the new .NET 9 `.CountBy(...)` method on `customers`:
1. Count how many customers belong to each `Tier` (`""Platinum""`, `""Gold""`, `""Standard""`).
2. Sort by count **descending**, then by `Tier` name (`Key`) **ascending**.
3. Return `IEnumerable<KeyValuePair<string, int>>`.",
            AvailableDataDescription: "Parameter: `IEnumerable<Customer> customers`.\nReturn type: `IEnumerable<KeyValuePair<string, int>>`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IEnumerable<KeyValuePair<string, int>> Solve(IEnumerable<Customer> customers)
    {
        // TODO: Use .NET 9 CountBy(c => c.Tier) and sort by count desc, then key asc
        return Enumerable.Empty<KeyValuePair<string, int>>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IEnumerable<KeyValuePair<string, int>> Solve(IEnumerable<Customer> customers)
    {
        return customers
            .CountBy(c => c.Tier)
            .OrderByDescending(kv => kv.Value)
            .ThenBy(kv => kv.Key);
    }
}",
            Hints: new()
            {
                "Call `customers.CountBy(c => c.Tier)` — it already returns `IEnumerable<KeyValuePair<string, int>>`!",
                "Chain `.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key)`."
            },
            ParameterNames: new() { "customers" },
            SummaryThanglish: ".NET 9-la pudhusa vandha CountBy, AggregateBy, and Index operators use panni fast & clean code ezhudha kathukkonga.",
            TheoryMarkdownThanglish: @"### .NET 9-la Pudhusa Vandha LINQ Operators!
.NET 9-ku munnaadi key vechu count or sum panna `.GroupBy(...).Select(...)` nu periya code ezhudhanum (memory allocation-um adhigam).

Ippo **.NET 9**-la 3 super methods vandhurukku:
1. **`.CountBy(keySelector)`**: GroupBy illama direct-a key-wise count kudukkum!
   ```csharp
   // Pazhaya method:
   orders.GroupBy(o => o.Status).Select(g => new KeyValuePair<string, int>(g.Key, g.Count()));
   // Pudhu .NET 9 method:
   orders.CountBy(o => o.Status);
   ```
2. **`.AggregateBy(keySelector, seed, func)`**: Direct-a key-wise sum/aggregation pannum!
   ```csharp
   var spendByCustomer = orders.AggregateBy(o => o.CustomerId, 0m, (sum, o) => sum + o.TotalAmount);
   ```
3. **`.Index()`**: Ovvoru item koodayum adhoda 0-based index-a `(int Index, T Item)` tuple-a tharum!",
            ProblemMarkdownThanglish: @"#### Challenge:
`customers` mela pudhu .NET 9 `.CountBy(...)` method use pannunga:
1. Ovvoru `Tier` (`""Platinum""`, `""Gold""`, `""Standard""`) la ethana customers irukkanga nu count pannunga.
2. Count padi **descending**, same count irundha Tier name (`Key`) padi **ascending** sort pannunga.
3. `IEnumerable<KeyValuePair<string, int>>` return pannunga.",
            HintsThanglish: new()
            {
                "`customers.CountBy(c => c.Tier)` call pannunga — adhu direct-a `IEnumerable<KeyValuePair<string, int>>` tharum!",
                "Adhukku apparam `.OrderByDescending(kv => kv.Value).ThenBy(kv => kv.Key)` chain pannunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 19. Deferred vs Immediate Execution
        // -----------------------------------------------------------------------------------------
        new(
            Id: "19-deferred-vs-immediate",
            Category: "9. LINQ Internals & Performance",
            Title: "Deferred vs Immediate Execution (When Queries Run)",
            Difficulty: "Advanced",
            Summary: "Understand exactly which LINQ operators wait (deferred) and which execute immediately.",
            TheoryMarkdown: @"### Which Operators Are Deferred vs Immediate?

#### 1. Deferred Execution (Lazy — does NOT run yet!)
These only build a **query recipe** and wait until you iterate:
- **Filtering / Mapping:** `Where`, `Select`, `SelectMany`, `OfType`, `Cast`
- **Sorting / Grouping:** `OrderBy`, `ThenBy`, `GroupBy`, `Reverse` *(still deferred, though buffered once started)*
- **Joining / Sets / Partitioning:** `Join`, `GroupJoin`, `Skip`, `Take`, `TakeWhile`, `Distinct`, `Union`, `Except`, `Concat`, `Zip`, `Chunk`

#### 2. Immediate Execution (Eager — runs RIGHT NOW!)
These force the query to execute immediately and produce a concrete value or collection:
- **Conversions:** `.ToList()`, `.ToArray()`, `.ToDictionary()`, `.ToHashSet()`, `.ToLookup()`
- **Element Operators:** `.First()`, `.FirstOrDefault()`, `.Single()`, `.SingleOrDefault()`, `.Last()`, `.ElementAt()`
- **Aggregations:** `.Count()`, `.LongCount()`, `.Sum()`, `.Average()`, `.Min()`, `.Max()`, `.MinBy()`, `.MaxBy()`, `.Aggregate()`, `.CountBy()`, `.AggregateBy()`
- **Quantifiers:** `.Any()`, `.All()`, `.Contains()`, `.SequenceEqual()`
- **`foreach` loop**

> [!WARNING]
> **Multiple Enumeration Trap:** If you keep a deferred query `var q = products.Where(...)` and call `q.Count()` AND `foreach (var p in q)`, the `Where` filter runs **twice**!",
            ProblemMarkdown: @"#### Challenge:
Build a query on `products` that:
1. Keeps only active (`!IsDiscontinued`), in-stock (`UnitsInStock > 0`) products.
2. Orders by `UnitPrice` **descending**, and takes the top **5**.
3. Projects into `ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock)`.
4. **Immediately materializes** the result into a `List<ProductSummaryDto>` with `.ToList()`.",
            AvailableDataDescription: "Parameter: `IEnumerable<Product> products`.\nReturn type: `List<ProductSummaryDto>`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static List<ProductSummaryDto> Solve(IEnumerable<Product> products)
    {
        // TODO: Filter, sort, take 5, project to ProductSummaryDto, and materialize with .ToList()
        return new List<ProductSummaryDto>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static List<ProductSummaryDto> Solve(IEnumerable<Product> products)
    {
        return products
            .Where(p => !p.IsDiscontinued && p.UnitsInStock > 0)
            .OrderByDescending(p => p.UnitPrice)
            .Take(5)
            .Select(p => new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock))
            .ToList();
    }
}",
            Hints: new()
            {
                "Chain `.Where(p => !p.IsDiscontinued && p.UnitsInStock > 0)` and `.OrderByDescending(p => p.UnitPrice)`.",
                "Add `.Take(5)`, `.Select(p => new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock))`, and `.ToList()` at the end."
            },
            ParameterNames: new() { "products" },
            SummaryThanglish: "Endha LINQ methods udane run aagum (Immediate) & endha methods wait pannum (Deferred) nu clear-a therinjukkonga.",
            TheoryMarkdownThanglish: @"### Endha LINQ Operators Deferred vs Immediate?

#### 1. Deferred Execution (Lazy — Udane run AAGADHU!)
Indha methods call panna, just oru **query plan** mattum dhaan create aagum. `foreach` or `.ToList()` call panra varaikkum data-va touch kooda pannaadhu:
- **Filter / Transform:** `Where`, `Select`, `SelectMany`, `OfType`, `Cast`
- **Sort / Group:** `OrderBy`, `ThenBy`, `GroupBy`, `Reverse` *(idhum deferred dhaan, aana iterate aagum bodhu buffer pannum)*
- **Join / Set / Slice:** `Join`, `GroupJoin`, `Skip`, `Take`, `TakeWhile`, `Distinct`, `Union`, `Except`, `Concat`, `Zip`, `Chunk`

#### 2. Immediate Execution (Eager — UDANE run aagum!)
Indha methods call panna udane query execute aagi result kaila kidaichidum:
- **Conversions:** `.ToList()`, `.ToArray()`, `.ToDictionary()`, `.ToHashSet()`, `.ToLookup()`
- **Element Operators:** `.First()`, `.FirstOrDefault()`, `.Single()`, `.SingleOrDefault()`, `.Last()`, `.ElementAt()`
- **Aggregations:** `.Count()`, `.Sum()`, `.Average()`, `.Min()`, `.Max()`, `.MinBy()`, `.MaxBy()`, `.Aggregate()`, `.CountBy()`, `.AggregateBy()`
- **Quantifiers:** `.Any()`, `.All()`, `.Contains()`, `.SequenceEqual()`
- **`foreach` loop**

> [!WARNING]
> **Multiple Enumeration Trap:** Deferred query-a (`var q = products.Where(...)`) `.ToList()` pannama `q.Count()` AND `foreach (var p in q)` nu rendu thadava use panna, query **rendu thadava run aagum**!",
            ProblemMarkdownThanglish: @"#### Challenge:
`products` mela oru query ezhudhunga:
1. Active (`!IsDiscontinued`) AND in-stock (`UnitsInStock > 0`) products mattum edunga.
2. `UnitPrice` padi **descending** sort panni, top **5** edunga.
3. `ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock)`-a project pannunga.
4. Last-la `.ToList()` pottu **immediately materialize** panni `List<ProductSummaryDto>` return pannunga.",
            HintsThanglish: new()
            {
                "`.Where(p => !p.IsDiscontinued && p.UnitsInStock > 0).OrderByDescending(p => p.UnitPrice)` podunga.",
                "Adhukku apparam `.Take(5).Select(p => new ProductSummaryDto(p.Name, p.UnitPrice, p.UnitsInStock)).ToList()` podunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 20. When to Use .ToList() and When NOT To
        // -----------------------------------------------------------------------------------------
        new(
            Id: "20-when-to-use-tolist",
            Category: "9. LINQ Internals & Performance",
            Title: "When to Put .ToList() at the End (And When NOT To)",
            Difficulty: "Advanced",
            Summary: "Master the practical rules for calling .ToList() at the right place for speed and safety.",
            TheoryMarkdown: @"### When SHOULD You Put `.ToList()` at the End?
1. **Multiple iterations:** You need `.Count`, `.Any()`, or multiple `foreach` loops on the same result — `.ToList()` runs the query once and caches the list in RAM.
2. **Database / `DbContext` lifetime:** In EF Core, execute the query with `.ToList()` / `.ToListAsync()` **before** the `DbContext` is disposed.
3. **Returning results from a method/API:** Returning a materialized list prevents callers from accidentally re-running an expensive query or hitting a closed DB connection.
4. **Snapshot before modifying:** If you modify or remove items from the source list while looping.

### When Should You NOT Put `.ToList()`?
1. **NEVER in the middle of a query!**
   ```csharp
   // BAD: Copies ALL products into a new List in RAM before filtering!
   var top = products.ToList().Where(p => p.UnitPrice > 100).Take(3);
   // GOOD: Filters and takes 3 first, allocates list once at the very end!
   var top = products.Where(p => p.UnitPrice > 100).Take(3).ToList();
   ```
2. **Before `.Any()` or `.FirstOrDefault()`:** Calling `.ToList().Any()` builds a full list just to check 1 item! Just call `.Any()`.
3. **Before `.Where()` on a database `IQueryable`:** `.ToList()` pulls the entire database table into memory first!
4. **When passing a pipeline to another helper:** Keep it deferred so the caller can add `.Take(10)` or `.Where(...)` before executing.",
            ProblemMarkdown: @"#### Challenge:
Write a clean, single-pass query on `orders` (with **no** intermediate `.ToList()`!) that:
1. Filters orders where `Status == ""Delivered""`.
2. Orders by `TotalAmount` **descending**.
3. Takes the top **3** orders.
4. Calls `.ToList()` **only at the very end** to return `List<Order>`.",
            AvailableDataDescription: "Parameter: `IEnumerable<Order> orders`.\nReturn type: `List<Order>`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static List<Order> Solve(IEnumerable<Order> orders)
    {
        // TODO: Filter Delivered, order by TotalAmount desc, Take(3), ToList() at the end
        return new List<Order>();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static List<Order> Solve(IEnumerable<Order> orders)
    {
        return orders
            .Where(o => o.Status == ""Delivered"")
            .OrderByDescending(o => o.TotalAmount)
            .Take(3)
            .ToList();
    }
}",
            Hints: new()
            {
                "Filter first with `.Where(o => o.Status == \"Delivered\")`.",
                "Sort with `.OrderByDescending(o => o.TotalAmount)`, slice with `.Take(3)`, and finish with `.ToList()`."
            },
            ParameterNames: new() { "orders" },
            SummaryThanglish: "LINQ query last-la eppo .ToList() podanum, eppo podakoodadhu nu real-world performance rules kathukkonga.",
            TheoryMarkdownThanglish: @"### Eppo `.ToList()` Last-la PODANUM?
1. **Multiple times use panna porom na:** Same result-a `Count`, `Any`, `foreach` nu pala thadava use panna, `.ToList()` potta ore thadava run aagi RAM-la store aayidum.
2. **Database (`DbContext`) close aaguradhukku munnaadi:** EF Core-la `DbContext` dispose aaguradhukku munnaadi `.ToList()` / `.ToListAsync()` pottu data-va fetch pannidanum.
3. **Method / API-la irundhu return panra bodhu:** Caller thirumba thirumba query-a re-run pannama irukka materialized list return panradhu safe.
4. **Loop panra bodhe list-a modify panna:** Snapshot edukka `.ToList()` podanum.

### Eppo `.ToList()` PODAKOODADHU?
1. **Query naduvula THAPPIYUM podadheenga!**
   ```csharp
   // BAD: Ella products-ayum modhalla pudhu List-a copy panni apparam filter pannudhu!
   var top = products.ToList().Where(p => p.UnitPrice > 100).Take(3);
   // GOOD: First filter + Take(3) mudichittu, kadasiya ore thadava .ToList()!
   var top = products.Where(p => p.UnitPrice > 100).Take(3).ToList();
   ```
2. **`.Any()` or `.FirstOrDefault()` munnaadi:** `.ToList().Any()` potta full list build aagum! Direct-a `.Any()` podunga.
3. **Database `IQueryable`-la filter panradhukku munnaadi:** `.Where()` munnaadi `.ToList()` potta, full DB table-um RAM-ku vandhudum!
4. **Innoru method-ku composable query pass pannum bodhu:** Last caller `.Take()` / `.Where()` add panna deferred-ave vekkalam.",
            ProblemMarkdownThanglish: @"#### Challenge:
`orders` mela clean-a oru query ezhudhunga (naduvula `.ToList()` podama!):
1. `Status == ""Delivered""` irukkura orders-a filter pannunga.
2. `TotalAmount` padi **descending** sort pannunga.
3. Top **3** orders mattum edunga (`.Take(3)`).
4. **Kadasiya mattum** `.ToList()` pottu `List<Order>` return pannunga.",
            HintsThanglish: new()
            {
                "First `.Where(o => o.Status == \"Delivered\")` podunga.",
                "Apparam `.OrderByDescending(o => o.TotalAmount).Take(3).ToList()` chain pannunga."
            }
        ),

        // -----------------------------------------------------------------------------------------
        // 21. IEnumerable<T> vs IQueryable<T>
        // -----------------------------------------------------------------------------------------
        new(
            Id: "21-ienumerable-vs-iqueryable",
            Category: "9. LINQ Internals & Performance",
            Title: "IEnumerable<T> vs IQueryable<T> (In-Memory vs Database)",
            Difficulty: "Advanced",
            Summary: "Learn the difference between Func<T> (IEnumerable) and Expression Trees (IQueryable), and where each is used.",
            TheoryMarkdown: @"### `IEnumerable<T>` vs `IQueryable<T>`

| Feature | `IEnumerable<T>` | `IQueryable<T>` |
| :--- | :--- | :--- |
| **Namespace** | `System.Collections.Generic` + `System.Linq.Enumerable` | `System.Linq` + `System.Linq.Queryable` |
| **Lambda Type** | `Func<T, bool>` (compiled C# delegate) | `Expression<Func<T, bool>>` (**Expression Tree** data!) |
| **Where It Runs** | **In-Memory** (LINQ-to-Objects: `List`, `Array`) | **Remote Provider** (translates into **SQL** in EF Core!) |
| **Custom C# Methods** | Allowed anywhere in `.Where(...)` | Cannot translate custom C# methods to SQL (throws!) |

#### Why Does This Matter in Real Apps (and Our App)?
- **In a Database App (EF Core):** `db.Orders` is `IQueryable<Order>`. Chaining `.Where(...).OrderBy(...).Take(10)` builds an Expression Tree, and EF Core sends **one optimized SQL query**: `SELECT TOP(10) ... WHERE ... ORDER BY ...`.
  - ⚠️ If you assign `IEnumerable<Order> q = db.Orders;` and *then* call `.Where(...)`, SQL runs `SELECT * FROM Orders` (fetches the entire table!) and filters in C# memory!
- **In Our LINQ Mastery App:** Our `SeedData` collections (`Products`, `Customers`, `Orders`) are already in-memory `List<T>`, so we use `IEnumerable<T>` (and `.AsQueryable()` lets you test `IQueryable<T>` APIs directly!).",
            ProblemMarkdown: @"#### Challenge:
Practice working with `IQueryable<Order>`:
1. Convert `orders` into an `IQueryable<Order>` using `.AsQueryable()`.
2. Filter where `Status == ""Delivered"" && TotalAmount >= 100.00m`.
3. Order by `OrderDate` **descending**.
4. Return the `IQueryable<Order>` directly (keeping it deferred — do **not** call `.ToList()`!).",
            AvailableDataDescription: "Parameter: `IEnumerable<Order> orders`.\nReturn type: `IQueryable<Order>`.",
            StarterCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class UserSolution
{
    public static IQueryable<Order> Solve(IEnumerable<Order> orders)
    {
        // TODO: Convert to IQueryable with .AsQueryable(), filter, sort, and return IQueryable<Order>
        return orders.AsQueryable();
    }
}",
            SolutionCode: @"using System;
using System.Collections.Generic;
using System.Linq;
using LinqMastery.Models;

public static class ReferenceSolution
{
    public static IQueryable<Order> Solve(IEnumerable<Order> orders)
    {
        return orders
            .AsQueryable()
            .Where(o => o.Status == ""Delivered"" && o.TotalAmount >= 100.00m)
            .OrderByDescending(o => o.OrderDate);
    }
}",
            Hints: new()
            {
                "Start with `orders.AsQueryable()` so subsequent calls bind to `Queryable.Where` (`Expression<Func<Order, bool>>`).",
                "Chain `.Where(o => o.Status == \"Delivered\" && o.TotalAmount >= 100.00m).OrderByDescending(o => o.OrderDate)`."
            },
            ParameterNames: new() { "orders" },
            SummaryThanglish: "IEnumerable<T> vs IQueryable<T> difference enna, eppo edha use pannanum, SQL translation eppadi nadakkudhu nu kathukkonga.",
            TheoryMarkdownThanglish: @"### `IEnumerable<T>` vs `IQueryable<T>`

| Feature | `IEnumerable<T>` | `IQueryable<T>` |
| :--- | :--- | :--- |
| **Lambda Type** | `Func<T, bool>` (direct C# code) | `Expression<Func<T, bool>>` (**Expression Tree** — code-oda structure!) |
| **Enga Run Aagum?** | **In-Memory** (RAM-la irukkura `List`, `Array`) | **Database / Remote Server** (EF Core adha **SQL query**-a maathum!) |
| **Custom C# Functions** | `.Where(...)` ulla endha C# method-um podalam | SQL-a maatha mudiyadha custom C# method potta error varum! |

#### Real Projects-layum Namma App-layum Idhu Eppadi Use Aagudhu?
- **Database Apps (EF Core):** `db.Orders` oru `IQueryable<Order>`. Adhula `.Where(...).OrderBy(...).Take(10)` potta, EF Core adha `SELECT TOP(10) ... WHERE ... ORDER BY ...` nu **SQL-a convert panni** DB-la run pannum — so thevaiyana 10 rows mattum network vazhiya varum!
  - ⚠️ Thavara `IEnumerable<Order> q = db.Orders;` nu maathittu `.Where(...)` potta, full DB table (`SELECT * FROM Orders`) RAM-ku vandhudum!
- **Namma LINQ Mastery App-la:** Namma `SeedData` (`Products`, `Customers`, `Orders`) ellame already memory-la irukkura `List<T>`, adhanala `IEnumerable<T>` use panrom. (Aana `.AsQueryable()` use panni `IQueryable<T>` practice pannalam!)",
            ProblemMarkdownThanglish: @"#### Challenge:
`IQueryable<Order>` vechu practice pannunga:
1. `orders`-a `.AsQueryable()` pottu `IQueryable<Order>`-a maathunga.
2. `Status == ""Delivered"" && TotalAmount >= 100.00m` irukkura orders-a filter pannunga.
3. `OrderDate` padi **descending** sort pannunga.
4. `.ToList()` podama direct-a `IQueryable<Order>`-ave return pannunga!",
            HintsThanglish: new()
            {
                "First `orders.AsQueryable()` call pannunga (adhukku apparam vara `.Where` Expression Tree build pannum).",
                "Next `.Where(o => o.Status == \"Delivered\" && o.TotalAmount >= 100.00m).OrderByDescending(o => o.OrderDate)` chain pannunga."
            }
        )
    };

    public static IReadOnlyList<Topic> GetAll() => _topics;

    public static Topic? GetById(string id) =>
        _topics.FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase));
}
