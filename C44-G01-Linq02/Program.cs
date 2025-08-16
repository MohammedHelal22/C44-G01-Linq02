using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Day_01_G03;

namespace LinqAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, LINQ!");

            // Load data from ListGenerator
            var products = ListGenerator.ProductsList;
            var customers = ListGenerator.CustomersList;

            // LINQ - Element Operators
            #region Element Operators

            // 1. Get first Product out of Stock
            Console.WriteLine("\n--- Element Operators ---");
            Console.WriteLine("1. First Product out of Stock:");
            var firstOutOfStockProduct = products.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(firstOutOfStockProduct != null ? firstOutOfStockProduct.ToString() : "No product out of stock.");

            // 2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            Console.WriteLine("\n2. First product with Price > 1000 (or null if none):");
            var productExpensive = products.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(productExpensive != null ? productExpensive.ToString() : "No product found with price > 1000.");

            // 3. Retrieve the second number greater than 5
            Console.WriteLine("\n3. Second number greater than 5:");
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var secondNumberGreaterThanFive = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine(secondNumberGreaterThanFive != 0 ? secondNumberGreaterThanFive.ToString() : "No second number greater than 5 found.");

            #endregion

            // LINQ - Aggregate Operators
            #region Aggregate Operators

            // 1. Uses Count to get the number of odd numbers in the array
            Console.WriteLine("\n--- Aggregate Operators ---");
            Console.WriteLine("1. Count of odd numbers:");
            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var oddNumbersCount = Arr2.Count(n => n % 2 != 0);
            Console.WriteLine($"Number of odd numbers: {oddNumbersCount}");

            // 2. Return a list of customers and how many orders each has.
            Console.WriteLine("\n2. Customers and their order counts:");
            var customerOrderCounts = customers.Select(c => new { CustomerName = c.CustomerName, OrderCount = c.Orders.Length });
            foreach (var customer in customerOrderCounts)
            {
                Console.WriteLine($"Customer: {customer.CustomerName}, Orders: {customer.OrderCount}");
            }

            // 3. Return a list of categories and how many products each has
            Console.WriteLine("\n3. Categories and their product counts:");
            var categoryProductCounts = products.GroupBy(p => p.Category).Select(g => new { Category = g.Key, ProductCount = g.Count() });
            foreach (var category in categoryProductCounts)
            {
                Console.WriteLine($"Category: {category.Category}, Products: {category.ProductCount}");
            }

            // 4. Get the total of the numbers in an array.
            Console.WriteLine("\n4. Total of numbers in array:");
            int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var sumOfNumbers = Arr3.Sum();
            Console.WriteLine($"Sum of numbers: {sumOfNumbers}");

            // 5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            Console.WriteLine("\n5. Total characters in dictionary_english.txt:");
            var dictionaryWords = System.IO.File.ReadAllLines("dictionary_english.txt");
            var totalCharacters = dictionaryWords.Sum(word => word.Length);
            Console.WriteLine($"Total characters: {totalCharacters}");

            // 6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            Console.WriteLine("\n6. Length of the shortest word:");
            var shortestWordLength = dictionaryWords.Min(word => word.Length);
            Console.WriteLine($"Shortest word length: {shortestWordLength}");

            // 7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            Console.WriteLine("\n7. Length of the longest word:");
            var longestWordLength = dictionaryWords.Max(word => word.Length);
            Console.WriteLine($"Longest word length: {longestWordLength}");

            // 8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            Console.WriteLine("\n8. Average length of words:");
            var averageWordLength = dictionaryWords.Average(word => word.Length);
            Console.WriteLine($"Average word length: {averageWordLength:F2}");

            #endregion

            // LINQ - Ordering Operators
            #region Ordering Operators

            // 1. Sort a list of products by name
            Console.WriteLine("\n--- Ordering Operators ---");
            Console.WriteLine("1. Products sorted by name:");
            var productsSortedByName = products.OrderBy(p => p.ProductName);
            foreach (var p in productsSortedByName)
            {
                Console.WriteLine(p.ProductName);
            }

            // 2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            Console.WriteLine("\n2. Case-insensitive sort of words:");
            string[] wordsArr = { "APPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRrY" };
            var sortedWordsCaseInsensitive = wordsArr.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var word in sortedWordsCaseInsensitive)
            {
                Console.WriteLine(word);
            }

            // 3. Sort a list of products by units in stock from highest to lowest.
            Console.WriteLine("\n3. Products sorted by units in stock (highest to lowest):");
            var productsSortedByUnitsInStock = products.OrderByDescending(p => p.UnitsInStock);
            foreach (var p in productsSortedByUnitsInStock)
            {
                Console.WriteLine($"{p.ProductName} - Units in Stock: {p.UnitsInStock}");
            }

            // 4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            Console.WriteLine("\n4. Digits sorted by name length then alphabetically:");
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var sortedDigits = digits.OrderBy(d => d.Length).ThenBy(d => d);
            foreach (var digit in sortedDigits)
            {
                Console.WriteLine(digit);
            }

            // 5. Sort first by-word length and then by a case-insensitive sort of the words in an array.
            Console.WriteLine("\n5. Words sorted by length then case-insensitive:");
            string[] wordsArr2 = { "APPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRrY" };
            var sortedWordsByLengthThenCaseInsensitive = wordsArr2.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var word in sortedWordsByLengthThenCaseInsensitive)
            {
                Console.WriteLine(word);
            }

            // 6. Sort a list of products, first by category, and then by unit price, from highest to lowest.
            Console.WriteLine("\n6. Products sorted by category then unit price (highest to lowest):");
            var productsSortedByCategoryThenPrice = products.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            foreach (var p in productsSortedByCategoryThenPrice)
            {
                Console.WriteLine($"Category: {p.Category}, Product: {p.ProductName}, Price: {p.UnitPrice}");
            }

            // 7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            Console.WriteLine("\n7. Words sorted by length then case-insensitive descending:");
            string[] wordsArr3 = { "APPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRrY" };
            var sortedWordsByLengthThenCaseInsInsensitiveDescending = wordsArr3.OrderBy(w => w.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            foreach (var word in sortedWordsByLengthThenCaseInsInsensitiveDescending)
            {
                Console.WriteLine(word);
            }

            // 8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            Console.WriteLine("\n8. Digits with second letter 'i', reversed:");
            string[] digits2 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var digitsWithSecondLetterIReversed = digits2.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
            foreach (var digit in digitsWithSecondLetterIReversed)
            {
                Console.WriteLine(digit);
            }

            #endregion

            // LINQ - Transformation Operators
            #region Transformation Operators

            // 1. Return a sequence of just the names of a list of products.
            Console.WriteLine("\n--- Transformation Operators ---");
            Console.WriteLine("1. Product Names:");
            var productNames = products.Select(p => p.ProductName);
            foreach (var name in productNames)
            {
                Console.WriteLine(name);
            }

            // 2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            Console.WriteLine("\n2. Uppercase and Lowercase words:");
            string[] words = { "APPLE", "BlUeBeRrY", "cHeRrY" };
            var caseTransformedWords = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
            foreach (var item in caseTransformedWords)
            {
                Console.WriteLine($"Original: {item.Lower}, Upper: {item.Upper}");
            }

            // 3. Produce a sequence containing some properties of Products, including UnitPrice renamed to Price in the resulting type.
            Console.WriteLine("\n3. Product properties with renamed UnitPrice:");
            var productProjection = products.Select(p => new { p.ProductName, p.Category, Price = p.UnitPrice });
            foreach (var item in productProjection)
            {
                Console.WriteLine($"Name: {item.ProductName}, Category: {item.Category}, Price: {item.Price}");
            }

            // 4. Determine if the value of int in an array matches their position in the array.
            Console.WriteLine("\n4. Value matches position:");
            int[] intArr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var valueMatchesPosition = intArr.Select((value, index) => new { Value = value, Index = index, Matches = (value == index) });
            foreach (var item in valueMatchesPosition)
            {
                Console.WriteLine($"Value: {item.Value}, Index: {item.Index}, Matches: {item.Matches}");
            }

            // 5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            Console.WriteLine("\n5. Pairs where numbersA < numbersB:");
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var pairs = numbersA.SelectMany(a => numbersB.Where(b => a < b).Select(b => new { A = a, B = b }));
            foreach (var pair in pairs)
            {
                Console.WriteLine($"{pair.A} is less than {pair.B}");
            }

            // 6. Select all orders where the order total is less than 500.00.
            Console.WriteLine("\n6. Orders with total less than 500.00:");
            var ordersLessThan500 = customers.SelectMany(c => c.Orders.Where(o => o.Total < 500.00M));
            foreach (var order in ordersLessThan500)
            {
                Console.WriteLine(order);
            }

            // 7. Select all orders where the order was made in 1998 or later.
            Console.WriteLine("\n7. Orders made in 1998 or later:");
            var ordersFrom1998OrLater = customers.SelectMany(c => c.Orders.Where(o => o.OrderDate.Year >= 1998));
            foreach (var order in ordersFrom1998OrLater)
            {
                Console.WriteLine(order);
            }

            #endregion
        }
    }
}

