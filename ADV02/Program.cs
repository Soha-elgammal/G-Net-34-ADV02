namespace ADV02
{
    internal class Program
    {
        // Q1:
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public string Category { get; set; } = "";
            public double Price { get; set; }
            public int Stock { get; set; }
        }

        // =======================
        // Q1: 
        public delegate bool ProductFilter(Product p);

        public static List<Product> SearchProducts(List<Product> products, ProductFilter filter)
        {
            List<Product> result = new List<Product>();

            foreach (var item in products)
            {
                if (filter(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        public static bool IsElectronics(Product p) => p.Category == "Electronics";
        public static bool IsCheap(Product p) => p.Price < 50;
        public static bool InStock(Product p) => p.Stock > 0;
        public static bool ClothingUnder100(Product p) => p.Category == "Clothing" && p.Price < 100;

        public static void PrintList(string title, List<Product> list)
        {
            Console.WriteLine(title);
            foreach (var p in list)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine();
        }

        // =======================
        // Q3.1: 
        public static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (var p in products)
                action(p);
        }

        public static void ShortReport(Product p)
        {
            Console.WriteLine($"{p.Name} - ${p.Price}");
        }

        public static void DetailedReport(Product p)
        {
            Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
        }

        // =======================
        // Q3.2: 
        public static List<string> TransformProducts(List<Product> products, Func<Product, string> func)
        {
            List<string> result = new List<string>();

            foreach (var p in products)
                result.Add(func(p));

            return result;
        }

        public static string Summary(Product p)
        {
            return $"{p.Name} (${p.Price})";
        }

        public static string PriceLabel(Product p)
        {
            return p.Price > 100 ? $"{p.Name}: Expensive!" : $"{p.Name}: Affordable";
        }

        // =======================
        // Q3.3:
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
        {
            List<Product> result = new List<Product>();

            foreach (var p in products)
                if (predicate(p))
                    result.Add(p);

            return result;
        }

        public static bool LowStock(Product p) => p.Stock < 20;
        static void Main(string[] args)
        {

            List<Product> catalog = new()
            {
                new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
                new Product { Id=2,Name="Phone", Category="Electronics", Price=800, Stock=25 },
                new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
                new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
                new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
                new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
                new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
                new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
                new Product { Id=9,Name="Headphones", Category="Electronics", Price=150, Stock=40 },
                new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
            };

            // =======================
            // Q1
           
            var electronics = SearchProducts(catalog, IsElectronics);
            var cheap = SearchProducts(catalog, IsCheap);

            Console.WriteLine("--- Electronics ---");
            foreach (var p in electronics)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine();

            Console.WriteLine("--- Under $50 ---");
            foreach (var p in cheap)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            // =======================
            // Q3.1
           
            Console.WriteLine("\n--- Short Report ---");
            PrintReport(catalog.GetRange(0, 6), ShortReport);

            Console.WriteLine("\n--- Detailed Report ---");
            PrintReport(catalog.GetRange(0, 6), DetailedReport);

            // =======================
            // Q3.2
           
            var summary = TransformProducts(catalog.GetRange(0, 7), Summary);

            Console.WriteLine("\n--- Summary List ---");
            foreach (var s in summary)
                Console.WriteLine(s);

            var selectedProducts = new List<Product>
            {
                catalog[0], 
                catalog[1], 
                catalog[2], 
                catalog[7], 
                catalog[8], 
                catalog[9]  
            };

            var labels = TransformProducts(selectedProducts, PriceLabel);

            Console.WriteLine("\n--- Price Labels ---");
            foreach (var l in labels)
                Console.WriteLine(l);

            // =======================
            // Q3.3
            
            var lowStock = FilterProducts(catalog, LowStock);

            Console.WriteLine("\n--- Low-Stock Alert ---");
            foreach (var p in lowStock)
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");

            Console.ReadLine();
        }
    }
}
