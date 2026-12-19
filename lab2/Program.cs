using ItemLibrary;

namespace lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shop shop = new();

            List<Item> items = new()
            {
                new Item(
                    "Scythe",
                    "Mugen 6",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.88,
                    4899),

                new Item(
                    "Scythe",
                    "Kotetsu Mark 4",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.88,
                    3399),

                new Item(
                    "Scythe",
                    "MAGOROKU",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.88,
                    4399),

                new Item(
                    "Thermalright",
                    "Burst Assassin 120",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    25.6,
                    2299),

                new Item(
                    "Thermalright",
                    "AXP-90 X47 Black",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    92,
                    22.4,
                    2950),

                new Item(
                    "Thermalright",
                    "Frost Tower 140",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    140,
                    36.25,
                    6499),

                new Item(
                    "be quiet!",
                    "SHADOW ROCK 3",
                    SocketType.AM4 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    24.4,
                    7399),

                new Item(
                    "ARCTIC COOLING",
                    "Freezer 7 X CO",
                    SocketType.AM3Plus | SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 |
                    SocketType.LGA1200 | SocketType.LGA1700 | SocketType.LGA1851,
                    92,
                    26,
                    2530),

                new Item(
                    "Cooler Master",
                    "Hyper 212",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    32.8,
                    1950),

                new Item(
                    "MSI",
                    "Mag Corefrozr AA13",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    30.11,
                    1850),

                new Item(
                    "Thermaltake",
                    "Astria 600",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.8,
                    5710),

                new Item(
                    "MONTECH",
                    "NX400",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    34.17,
                    1950),

                new Item(
                    "JONSBO",
                    "HX5230",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700,
                    120,
                    25.2,
                    4900),

                new Item(
                    "JONSBO",
                    "CR-3000",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700,
                    120,
                    32,
                    4960),

                new Item(
                    "JONSBO",
                    "CR 1400 Evo",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700,
                    92,
                    33.85,
                    1510)
            };

            shop.AddItems(items);

            Console.WriteLine("=== Исходный список ===");
            shop.ShowItems();
            Console.WriteLine();

            Console.WriteLine("=== Сортировка по производителю ===");
            shop.SortByManufacturer();
            shop.ShowItems();
            Console.WriteLine();

            Console.WriteLine("=== Сортировка по модели ===");
            shop.SortByModel();
            shop.ShowItems();
            Console.WriteLine();

            Console.WriteLine("=== Сортировка по совместимости ===");
            shop.SortBySockets();
            shop.ShowItems();
            Console.WriteLine();

            Console.WriteLine("=== Сортировка по размеру вентилятора ===");
            shop.SortByFanDiameter();
            shop.ShowItems();
            Console.WriteLine();

            Console.WriteLine("=== Сортировка по уровню шума ===");
            shop.SortByNoiseLevel();
            shop.ShowItems();
            Console.WriteLine();

            Console.WriteLine("=== Сортировка по цене ===");
            shop.SortByPrice();
            shop.ShowItems();
            Console.WriteLine();
        }
    }
}
