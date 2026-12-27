
using System;
using System.Collections.Generic;
using System.IO;

namespace OrderManagement
{
    public class OrderItem
    {
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int AvailableStock { get; set; }
    }

    public class OrderProcessor
    {
        private const string OrderHistoryFile = "order-history.txt";

        private readonly List<string> _orderHistory = new();

        public decimal ProcessOrder(
            List<OrderItem> items,
            string customerName,
            string email,
            string address,
            string paymentMethod,
            string discountCode,
            bool sendEmail,
            bool updateInventory)
        {
            DisplayOrderHeader();

            if (!ValidateOrder(
                items, customerName, email, address, paymentMethod))
            {
                return 0;
            }

            decimal subtotal = CalculateSubtotal(items);
            decimal discount = CalculateDiscount(subtotal, discountCode);
            decimal totalAmount = subtotal - discount;

            DisplayPaymentMethod(paymentMethod);

            string orderId = Guid.NewGuid().ToString();

            DisplayCustomerDetails(
                customerName, email, address, paymentMethod);

            DisplayOrderItems(items, updateInventory);

            DisplayOrderSummary(
                subtotal, discount, totalAmount, orderId);

            SaveOrderHistory(
                orderId, customerName, email, totalAmount);

            if (sendEmail)
            {
                SendConfirmationEmail(email);
            }

            Console.WriteLine("Order processed successfully.");
            Console.WriteLine("================================");

            return totalAmount;
        }

        private static void DisplayOrderHeader()
        {
            Console.WriteLine("================================");
            Console.WriteLine("      ORDER PROCESSING");
            Console.WriteLine("================================");
        }

        private static bool ValidateOrder(
            List<OrderItem> items,
            string customerName,
            string email,
            string address,
            string paymentMethod)
        {
            if (items == null || items.Count == 0)
            {
                Console.WriteLine("Order items cannot be empty.");
                return false;
            }

            if (string.IsNullOrEmpty(customerName))
            {
                Console.WriteLine("Customer name is required.");
                return false;
            }

            if (string.IsNullOrEmpty(email))
            {
                Console.WriteLine("Email is required.");
                return false;
            }

            if (string.IsNullOrEmpty(address))
            {
                Console.WriteLine("Address is required.");
                return false;
            }

            if (!IsValidPaymentMethod(paymentMethod))
            {
                Console.WriteLine("Invalid payment method.");
                return false;
            }

            return ValidateOrderItems(items);
        }

        private static bool IsValidPaymentMethod(string paymentMethod)
        {
            return paymentMethod == "Cash"
                || paymentMethod == "Card"
                || paymentMethod == "UPI";
        }

        private static bool ValidateOrderItems(List<OrderItem> items)
        {
            foreach (OrderItem item in items)
            {
                if (item.Quantity <= 0 || item.Price <= 0)
                {
                    Console.WriteLine("Invalid product details.");
                    return false;
                }

                if (item.Quantity > item.AvailableStock)
                {
                    Console.WriteLine(
                        $"Insufficient stock for {item.ProductName}");

                    return false;
                }
            }

            return true;
        }

        private static decimal CalculateSubtotal(List<OrderItem> items)
        {
            decimal subtotal = 0;

            foreach (OrderItem item in items)
            {
                subtotal += item.Price * item.Quantity;
            }

            return subtotal;
        }

        private static decimal CalculateDiscount(
            decimal subtotal,
            string discountCode)
        {
            decimal discountRate = discountCode switch
            {
                "SAVE10" => 0.10m,
                "SAVE20" => 0.20m,
                "WELCOME" => 0.05m,
                _ => 0m
            };

            return subtotal * discountRate;
        }

        private static void DisplayPaymentMethod(string paymentMethod)
        {
            Console.WriteLine($"{paymentMethod} payment selected.");
        }

        private static void DisplayCustomerDetails(
            string customerName,
            string email,
            string address,
            string paymentMethod)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Customer: {customerName}");
            Console.WriteLine($"Email: {email}");
            Console.WriteLine($"Address: {address}");
            Console.WriteLine($"Payment: {paymentMethod}");
            Console.WriteLine("--------------------------------");
        }

        private static void DisplayOrderItems(
            List<OrderItem> items,
            bool updateInventory)
        {
            foreach (OrderItem item in items)
            {
                decimal itemTotal = item.Price * item.Quantity;

                Console.WriteLine(
                    $"{item.ProductName} | {item.Quantity} | " +
                    $"{item.Price} | {itemTotal}");

                if (updateInventory)
                {
                    UpdateItemInventory(item);
                }
            }
        }

        private static void UpdateItemInventory(OrderItem item)
        {
            item.AvailableStock -= item.Quantity;
        }

        private static void DisplayOrderSummary(
            decimal subtotal,
            decimal discount,
            decimal totalAmount,
            string orderId)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Subtotal: {subtotal}");
            Console.WriteLine($"Discount: {discount}");
            Console.WriteLine($"Final Amount: {totalAmount}");
            Console.WriteLine($"Order ID: {orderId}");
        }

        private void SaveOrderHistory(
            string orderId,
            string customerName,
            string email,
            decimal totalAmount)
        {
            string historyEntry =
                $"{orderId} - {customerName} - {totalAmount}";

            _orderHistory.Add(historyEntry);

            string fileEntry =
                $"{orderId},{customerName},{email},{totalAmount}";

            File.AppendAllText(
                OrderHistoryFile,
                fileEntry + Environment.NewLine);
        }

        private static void SendConfirmationEmail(string email)
        {
            Console.WriteLine(
                $"Sending confirmation email to {email}");

            Console.WriteLine("Email sent successfully.");
        }

        public void ShowOrderHistory()
        {
            Console.WriteLine("ORDER HISTORY");

            foreach (string order in _orderHistory)
            {
                Console.WriteLine(order);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var items = new List<OrderItem>
            {
                new OrderItem
                {
                    ProductName = "Laptop",
                    Price = 50000,
                    Quantity = 1,
                    AvailableStock = 5
                },
                new OrderItem
                {
                    ProductName = "Mouse",
                    Price = 1000,
                    Quantity = 2,
                    AvailableStock = 10
                }
            };

            var processor = new OrderProcessor();

            decimal total = processor.ProcessOrder(
                items,
                "Rahul",
                "rahul@example.com",
                "Patna, Bihar",
                "UPI",
                "SAVE10",
                true,
                true);

            Console.WriteLine($"Returned Total: {total}");

            processor.ShowOrderHistory();

            Console.ReadLine();
        }
    }
}
