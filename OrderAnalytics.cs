using System;
using System.Collections.Generic;
using System.Linq;

namespace Module2;

public class OrderAnalytics
    {
        public static void GenerateReport(List<Order> orders)
        {
           
            var deliveredOrders = orders
                .Where(o => o.IsDelivered)
                .ToList();

            
            var pendingOrders = orders
                .Where(o => !o.IsDelivered)
                .ToList();

            
            var highValueOrders = orders
                .Where(o => o.TotalAmount > 500)
                .OrderByDescending(o => o.TotalAmount)
                .ToList();

           
            decimal totalSales = orders
                .Sum(o => o.TotalAmount);

            
            decimal averageOrder = orders
                .Average(o => o.TotalAmount);

            
            var highestOrder = orders
                .OrderByDescending(o => o.TotalAmount)
                .FirstOrDefault();

            
            int deliveredCount = orders
                .Count(o => o.IsDelivered);

            
            int pendingCount = orders
                .Count(o => !o.IsDelivered);

            
            decimal deliveredSales = deliveredOrders
                .Sum(o => o.TotalAmount);

           
            var categorySummary = orders
                .GroupBy(o => o.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    OrderCount = g.Count(),
                    TotalSales = g.Sum(o => o.TotalAmount),
                    AverageSales = g.Average(o => o.TotalAmount)
                })
                .OrderByDescending(g => g.TotalSales)
                .ToList();


            // Display report

            Console.WriteLine("\n===== E-COMMERCE SALES ANALYTICS =====");

            Console.WriteLine($"\nTotal Orders: {orders.Count}");

            Console.WriteLine($"Total Sales: ₹{totalSales:N2}");

            Console.WriteLine($"Average Order: ₹{averageOrder:N2}");

            Console.WriteLine($"Delivered Orders: {deliveredCount}");

            Console.WriteLine($"Pending Orders: {pendingCount}");

            Console.WriteLine($"Delivered Sales: ₹{deliveredSales:N2}");


            
            Console.WriteLine("\n--- Highest Order ---");

            Console.WriteLine(
                $"{highestOrder?.CustomerName ?? "N/A"} - " +
                $"₹{(highestOrder?.TotalAmount ?? 0m):N2}"
            );


            
            Console.WriteLine("\n--- Delivered Orders ---");

            Console.WriteLine(string.Join(Environment.NewLine,
                deliveredOrders.Select(o =>
                    $"Order ID: {o.OrderId}, Customer: {o.CustomerName}, Amount: ₹{o.TotalAmount:N2}"
                )));


            
            Console.WriteLine("\n--- Pending Orders ---");

            Console.WriteLine(string.Join(Environment.NewLine,
                pendingOrders.Select(o =>
                    $"Order ID: {o.OrderId}, Customer: {o.CustomerName}, Amount: ₹{o.TotalAmount:N2}"
                )));


            
            Console.WriteLine("\n--- High Value Orders (Above ₹500) ---");

            Console.WriteLine(string.Join(Environment.NewLine,
                highValueOrders.Select(o =>
                    $"{o.CustomerName} - ₹{o.TotalAmount:N2}"
                )));


            
            Console.WriteLine("\n--- Category Wise Sales ---");

            Console.WriteLine(string.Join(Environment.NewLine,
                categorySummary.Select(g =>
                    $"{g.Category}: Orders = {g.OrderCount}, " +
                    $"Sales = ₹{g.TotalSales:N2}, " +
                    $"Average = ₹{g.AverageSales:N2}"
                )));

            Console.WriteLine("\n===== REPORT COMPLETED =====");
        }
    }