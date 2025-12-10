using kinkzaprosy;

class Program
{
    static void Main(string[] args)
    {
        List<Product> list = new List<Product>
        {
            new Product{ Id = 1, Name = "notepade lenovo", Category = "gadget", Price = 45000, Stock = -3},
            new Product{ Id = 2, Name = "notepade sumsung", Category = "gadget", Price = 0, Stock = 32},
            new Product{ Id = 3, Name = "computer mouse", Category = "gadget", Price = -4500, Stock =311},
            new Product{ Id = 4, Name = "stul", Category = "furniture", Price = 45000, Stock =31231},
            new Product{ Id = 5, Name = "computer table", Category = "furniture", Price = 40, Stock =31},
            new Product{ Id = 6, Name = "hearphone", Category = "gadget", Price = 500, Stock =1},
            new Product{ Id = 7, Name = "claviature", Category = "gadget", Price = 23000, Stock =12},
            new Product{ Id = 8, Name = "stul gamer", Category = "furniture", Price = 7000, Stock =32},
            new Product{ Id = 9, Name = "monitor", Category = "gadget", Price = 4000, Stock =3},
            new Product{ Id = 10, Name = "flush card", Category = "gadget", Price = 800, Stock =100},

        };
        //var furnitures = list.Where(p => p.Category == "furniture");
        //var moreten = list.Where(p => p.Stock>10);
        //var furnitureOrTooMuchPrice = list.Where(p => p.Price>10000 || p.Category == "furniture");
        //var cheaperFiveFousent = list.Where(p => p.Price <5000 && p.Category == "gadget" && p.Stock >10);

        //Console.WriteLine();
        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("furniture:");
        //Console.ForegroundColor = ConsoleColor.White;
        //Console.WriteLine();
        //foreach (var product in furnitures)
        //{
        //    Console.WriteLine(product);
        //}
        //Console.WriteLine();
        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("cost bigger then ten:");
        //Console.ForegroundColor = ConsoleColor.White;
        //Console.WriteLine();
        //foreach (var product in moreten)
        //{
        //    Console.WriteLine(product);
        //}
        //Console.WriteLine();
        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("cheaper then 10 and gadget:");
        //Console.ForegroundColor = ConsoleColor.White;
        //Console.WriteLine();
        //foreach (var product in cheaperFiveFousent)
        //{
        //    Console.WriteLine(product);
        //}
        //Console.WriteLine();
        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine(" furniture Or Too Much Price:");
        //Console.ForegroundColor = ConsoleColor.White;
        //Console.WriteLine();
        //foreach (var product in furnitureOrTooMuchPrice)
        //{
        //    Console.WriteLine(product);
        //}
        //Console.WriteLine();
        //Console.WriteLine();
        //Console.WriteLine();

        //Console.WriteLine();
        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine(" Catigory Product:");
        //Console.ForegroundColor = ConsoleColor.White;
        //Console.WriteLine();
        //foreach (var product in list.Select(p => p.Category).Distinct())
        //{
        //    Console.WriteLine(product);
        //}
        //var anonymetype = list.Select(p => new
        //{
        //    Name = p.Name,
        //    Category = p.Category,
        //    Price = p.Price * 0.9m,
        //}
        //);


        //foreach (var product in anonymetype)
        //{
        //    Console.WriteLine(product);
        //}

        //Console.WriteLine();
        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine(" nu neznay dazhe caca scazat:");
        //Console.ForegroundColor = ConsoleColor.White;
        //Console.WriteLine();
        //foreach (var product in list
        //    .Where(p => p.Stock < 5)
        //    .Select(p => new { Name = p.Name,Id =  p.Id}))

        //{
        //    Console.WriteLine(product);
        //}

        //Console.WriteLine();
        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine(" Order by alfabete:");
        //Console.ForegroundColor = ConsoleColor.White;
        //Console.WriteLine();
        //foreach (var proguct in list.OrderByDescending(x => x.Name))
        //{
        //    Console.WriteLine(proguct);
        //}

        //Console.WriteLine();
        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine(" Order by Stock and Cost:");
        //Console.ForegroundColor = ConsoleColor.White;
        //Console.WriteLine(); 
        //foreach (var proguct in list.OrderByDescending(x => x.Stock).ThenBy(x => x.Price))
        //{
        //    Console.WriteLine(proguct);
        //}


        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("\n not 3 most expenseve product:\n");
        //Console.ForegroundColor = ConsoleColor.White;
        //foreach (var proguct in list
        //    .Where(x => x.Category == "gadget" && x.Price < 10000m)
        //    .OrderBy(x => x.Price).Select(x => new { Name = x.Name,Cost =  x.Price*0.2m}))
        //{
        //    Console.WriteLine(proguct);
        //}

        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("\n   product have computer:\n");
        //Console.ForegroundColor = ConsoleColor.White;

        //foreach (var proguct in list.Where(x => x.Name is "computer"))
        //{
        //    Console.WriteLine(proguct);
        //}


        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("\n   all product Cost:\n");
        //Console.ForegroundColor = ConsoleColor.White;

        //foreach (var proguct in list.Select(x => x.Price))
        //{
        //    Console.WriteLine(proguct);
        //}

        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("\n    Order By amount:\n");
        //Console.ForegroundColor = ConsoleColor.White;

        //foreach (var proguct in list.OrderByDescending(x => x.Stock))
        //{
        //    Console.WriteLine(proguct);
        //}
        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("\n   aninym :\n");
        //Console.ForegroundColor = ConsoleColor.White;


        //foreach (var proguct in list.Select(x => new {Name = (x.Stock > 0 ) ? "Is Stock":"Isn't Stock"}))
        //{
        //    Console.WriteLine(proguct);
        //}

        //Console.ForegroundColor = ConsoleColor.DarkCyan;
        //Console.WriteLine("\n   all gadget  :\n");
        //Console.ForegroundColor = ConsoleColor.White;

        //foreach (var proguct in list
        //    .Where(x => x.Category == "gadget")
        //    .OrderBy(x => x.Name))
        //{
        //    Console.WriteLine(proguct);
        //}

        //foreach (var product in list.OrderByDescending(x => x.Price).Take(3))
        //{
        //    Console.WriteLine(product);
        //}



    }
}