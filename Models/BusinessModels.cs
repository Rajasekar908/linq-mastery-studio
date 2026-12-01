using System;
using System.Collections.Generic;

namespace LinqMastery.Models;

public record Customer(
    int Id,
    string Name,
    string Email,
    string Country,
    string Tier, // "Standard", "Gold", "Platinum"
    DateTime RegisteredAt
);

public record Category(
    int Id,
    string Name,
    string Department
);

public record Product(
    int Id,
    string Name,
    int CategoryId,
    decimal UnitPrice,
    int UnitsInStock,
    bool IsDiscontinued
);

public record OrderItem(
    int Id,
    int OrderId,
    int ProductId,
    int Quantity,
    decimal UnitPrice,
    decimal Discount
);

public record Order(
    int Id,
    int CustomerId,
    DateTime OrderDate,
    string Status, // "Pending", "Processing", "Shipped", "Delivered", "Cancelled"
    string ShippingCity,
    decimal TotalAmount
);

// Standard DTOs for common challenge outputs
public record ProductSummaryDto(string Name, decimal Price, int Stock);
public record CategoryRevenueDto(string CategoryName, decimal TotalRevenue);
public record CustomerSpendingDto(string CustomerName, string Tier, decimal TotalSpent, int OrderCount);
public record OrderDetailDto(int OrderId, string CustomerName, DateTime OrderDate, int ItemCount, decimal TotalAmount);
