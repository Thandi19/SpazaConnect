using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace SpazaConnect
{
    // Represents one product sold in the spaza shop.
    public class Product
    {
        // Text for the name, decimal for money (avoids rounding errors),
        // int for a whole number of items in stock.
        public string Name { get; }
        public decimal UnitPrice { get; }
        public int QuantityInStock { get; }

        public Product(string name, decimal unitPrice, int quantityInStock)
        {
            Name = name;
            UnitPrice = unitPrice;
            QuantityInStock = quantityInStock;
        }

        // Calculates the stock value: unit price x quantity in stock.
        // The result is RETURNED so other code can use it.
        public decimal CalculateStockValue()
        {
            return UnitPrice * QuantityInStock;
        }
    }

    // A simple logger that records time-stamped messages both on screen and in a log file
    // so another developer can see what the program did and what went wrong.
    public static class Logger
    {
        private const string LogFileName = "spazaconnect.log";

        public static void Info(string message)
        {
            Write("INFO", message, ConsoleColor.Green);
        }

        public static void Warning(string message)
        {
            Write("WARNING", message, ConsoleColor.Yellow);
        }

        public static void Error(string message)
        {
            Write("ERROR", message, ConsoleColor.Red);
        }

        private static void Write(string level, string message, ConsoleColor colour)
        {
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";

            Console.ForegroundColor = colour;
            Console.WriteLine(line);
            Console.ResetColor();

            // Logging must never crash the application, so file problems are caught.
            try
            {
                File.AppendAllText(LogFileName, line + Environment.NewLine);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                Console.WriteLine("[WARNING] Could not write to the log file.");
            }
        }
    }

    public class Program
    {
        private const int RequiredProducts = 5;   // minimum products captured at start-up
        private const int MaxNameLength = 22;     // keeps the table columns neat

        // Collection that stores every captured product.
        private static readonly List<Product> _products = new List<Product>();

        public static void Main()
        {
            Logger.Info("SpazaConnect started.");
            Console.WriteLine("=== SpazaConnect Stock & Sales Manager ===");
            Console.WriteLine($"Please capture {RequiredProducts} products to begin.");
            Console.WriteLine();

            // Iteration: capture the required number of products.
            for (int i = 1; i <= RequiredProducts; i++)
            {
                Console.WriteLine($"--- Product {i} of {RequiredProducts} ---");
                _products.Add(ReadProduct());
            }

            Logger.Info($"{_products.Count} products captured successfully.");

            RunMenu();

            Logger.Info("SpazaConnect closed normally. Goodbye!");
        }

        
        // MENU (selection + iteration)
       
        private static void RunMenu()
        {
            bool keepRunning = true;

            // The loop repeats until the user chooses Exit.
            while (keepRunning)
            {
                Console.WriteLine();
                Console.WriteLine("============ MAIN MENU ============");
                Console.WriteLine("1. Display all products");
                Console.WriteLine("2. Calculate total stock value");
                Console.WriteLine("3. Display highest-value stock item");
                Console.WriteLine("4. Add another product");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option (1-5): ");

                string choice = (Console.ReadLine() ?? string.Empty).Trim();

                // Selection: run the operation the user chose.
                switch (choice)
                {
                    case "1":
                        DisplayProducts();
                        break;
                    case "2":
                        DisplayTotalStockValue();
                        break;
                    case "3":
                        DisplayHighestValueProduct();
                        break;
                    case "4":
                        _products.Add(ReadProduct());
                        break;
                    case "5":
                        Logger.Info("User selected Exit.");
                        keepRunning = false;
                        break;
                    default:
                        Logger.Warning($"'{choice}' is not a valid menu option. Please enter a number from 1 to 5.");
                        break;
                }
            }
        }

        
        // CAPTURING AND VALIDATING INPUT
        
        private static Product ReadProduct()
        {
            string name = ReadProductName("Product name: ");
            decimal price = ReadPrice("Unit price (R): ");
            int quantity = ReadQuantity("Quantity in stock: ");

            Product product = new Product(name, price, quantity);
            Logger.Info($"Product captured: {product.Name} (stock value {FormatMoney(product.CalculateStockValue())}).");
            return product;
        }

        // Keeps asking until the name is not blank and not too long.
        private static string ReadProductName(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();

                if (input.Length == 0)
                {
                    Logger.Error("Invalid name: the product name cannot be empty.");
                    continue;
                }

                if (input.Length > MaxNameLength)
                {
                    Logger.Error($"Invalid name: please use {MaxNameLength} characters or fewer.");
                    continue;
                }

                return input;
            }
        }

        // Keeps asking until a positive number is entered.
        private static decimal ReadPrice(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                // Accept a comma as a decimal separator too (common in South Africa).
                string input = (Console.ReadLine() ?? string.Empty).Trim().Replace(',', '.');

                // TryParse never crashes: it returns false for text such as "abc".
                if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                                      CultureInfo.InvariantCulture, out decimal price))
                {
                    Logger.Error("Invalid price: please enter a number such as 19.99.");
                    continue;
                }

                if (price < 0)
                {
                    Logger.Error("Invalid price: the price cannot be negative.");
                    continue;
                }

                if (price == 0)
                {
                    Logger.Error("Invalid price: the price must be greater than zero.");
                    continue;
                }

                return price;
            }
        }

        // Keeps asking until a whole number of 0 or more is entered.
        private static int ReadQuantity(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();

                if (!int.TryParse(input, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int quantity))
                {
                    Logger.Error("Invalid quantity: please enter a whole number such as 25.");
                    continue;
                }

                if (quantity < 0)
                {
                    Logger.Error("Invalid quantity: the quantity cannot be negative.");
                    continue;
                }

                return quantity;
            }
        }

        // DISPLAYING AND CALCULATING
       
        private static void DisplayProducts()
        {
            if (_products.Count == 0)
            {
                Logger.Warning("There are no products to display.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine("{0,-4}{1,-24}{2,14}{3,8}{4,16}", "#", "Product", "Unit Price", "Qty", "Stock Value");
            Console.WriteLine(new string('-', 66));

            for (int i = 0; i < _products.Count; i++)
            {
                Product p = _products[i];
                Console.WriteLine("{0,-4}{1,-24}{2,14}{3,8}{4,16}",
                    i + 1, p.Name, FormatMoney(p.UnitPrice), p.QuantityInStock, FormatMoney(p.CalculateStockValue()));
            }

            Logger.Info($"Displayed {_products.Count} products.");
        }

        // Adds up the stock value of every product using iteration.
        private static decimal CalculateTotalStockValue()
        {
            decimal total = 0m;

            foreach (Product product in _products)
            {
                total += product.CalculateStockValue();   // Add up the value of each product
            }

            return total;
        }

        private static void DisplayTotalStockValue()
        {
            if (_products.Count == 0)
            {
                Logger.Warning("No products captured, so the total stock value is R0.00.");
                return;
            }

            decimal total = CalculateTotalStockValue();
            Console.WriteLine();
            Console.WriteLine($"Total value of all stock: {FormatMoney(total)}");
            Logger.Info($"Total stock value calculated: {FormatMoney(total)}.");
        }

        // Finds the highest-value product WITHOUT sorting: start with the first
        // product as the maximum, then compare every other product against it.
        
        private static Product FindHighestValueProduct()
        {
            Product highest = _products[0];

            for (int i = 1; i < _products.Count; i++)
            {
                if (_products[i].CalculateStockValue() > highest.CalculateStockValue())
                {
                    highest = _products[i];   // new leader found
                }
            }

            return highest;
        }

        private static void DisplayHighestValueProduct()
        {
            if (_products.Count == 0)
            {
                Logger.Warning("No products captured, so there is no highest-value item.");
                return;
            }

            Product best = FindHighestValueProduct();
            Console.WriteLine();
            Console.WriteLine("Highest-value stock item:");
            Console.WriteLine($"  Product     : {best.Name}");
            Console.WriteLine($"  Unit price  : {FormatMoney(best.UnitPrice)}");
            Console.WriteLine($"  Quantity    : {best.QuantityInStock}");
            Console.WriteLine($"  Stock value : {FormatMoney(best.CalculateStockValue())}");
            Logger.Info($"Highest-value item identified: {best.Name}.");
        }

        // Formats a decimal as rand, e.g. R1,349.85
        private static string FormatMoney(decimal amount)
        {
            return "R" + amount.ToString("N2", CultureInfo.InvariantCulture);
        }
    }
}