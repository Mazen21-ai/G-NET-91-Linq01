using LINQ.DataSources;
using LINQ.Models;

        var products = Source.ProductList;
        var customers = Source.CustomerList;

        //1
        var seafoodProducts = products.Where(p => p.Category == "Seafood");
        foreach (var p in seafoodProducts)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

        //2
        var productNames = products.Select(p => p.ProductName);
        foreach (var name in productNames)
            Console.WriteLine(name);

        //3
        var sortedProducts = products.OrderBy(p => p.UnitPrice);
        foreach (var p in sortedProducts)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

        //4
        var productsBetween = products.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
        foreach (var p in productsBetween)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

        //5
        var availableCondiments = products.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
        foreach (var p in availableCondiments)
            Console.WriteLine(p.ProductName);

        //6
        var productInfo = products.Select(p => new
        {
            Name = p.ProductName,
            Price = p.UnitPrice,
            StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
        });

        foreach (var p in productInfo)
            Console.WriteLine($"{p.Name} - {p.Price} - {p.StockStatus}");

        //7
        var productsWithPosition = products.Select((p, index) => new
        {
            Position = index + 1,
            Name = p.ProductName
        });

        foreach (var p in productsWithPosition)
            Console.WriteLine($"{p.Position}. {p.Name}");

        //8
        var sortedByCategoryAndPrice = products
            .OrderBy(p => p.Category)
            .ThenByDescending(p => p.UnitPrice);

        foreach (var p in sortedByCategoryAndPrice)
            Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");

        //9
        var beverages = products
            .Where(p => p.Category == "Beverages")
            .OrderByDescending(p => p.UnitsInStock);

        foreach (var p in beverages)
            Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");

        //10
        var ordersSince1997 =
            from c in customers
            from o in c.Orders
            where o.OrderDate.Year >= 1997
            select new
            {
                c.CustomerID,
                o.OrderDate
            };

        foreach (var order in ordersSince1997)
            Console.WriteLine($"{order.CustomerID} - {order.OrderDate}");

        //11
        var productPositions = products.Select((p, index) => new
        {
            Position = index + 1,
            ProductName = p.ProductName
        });

        foreach (var p in productPositions)
            Console.WriteLine($"{p.Position} - {p.ProductName}");

        //12
        string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

        var sortedWords = Arr
            .OrderBy(s => s.Length)
            .ThenBy(s => s, StringComparer.OrdinalIgnoreCase);

        foreach (var word in sortedWords)
            Console.WriteLine(word);

        //13
        var filteredWords = Arr
            .Where(s => s.Length > 1 && char.ToLower(s[1]) == 'i')
            .Reverse();

        foreach (var word in filteredWords)
            Console.WriteLine(word);
    



