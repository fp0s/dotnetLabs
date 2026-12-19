using ItemLibrary;

namespace lab3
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

            Console.WriteLine("====== Исходный список ======");
            shop.ShowItems();
            Console.WriteLine();

            (string Name, Shop.Compare Comparer)[] simpleComparers = new (string, Shop.Compare)[]
            {
                ("производителю", Shop.CompareByManufacturer),
                ("модели", Shop.CompareByModel),
                ("диаметру вентилятора", Shop.CompareByFanDiameter),
                ("уровню шума", Shop.CompareByNoiseLevel),
                ("совместимому сокету", Shop.CompareBySockets),
                ("цене", Shop.CompareByPrice)
            };

            foreach (var item in simpleComparers)
            {
                Console.WriteLine("====== Сортировка по " + item.Name + " (простой сравнитель) ======");
                shop.Sort(item.Comparer);
                shop.ShowItems();
                Console.WriteLine();
            }

            Console.WriteLine("====== Сортировка по производителю (обычный метод) ======");
            shop.Sort(Shop.CompareByManufacturer);
            shop.ShowItems();
            Console.WriteLine();

            Func<Item, Item, int> сompareByPrice = Shop.CompareByPrice;
            Console.WriteLine("====== Сортировка по цене (Func<>.Invoke) ======");
            shop.Sort(сompareByPrice.Invoke);
            shop.ShowItems();
            Console.WriteLine();

            Console.WriteLine("====== Сортировка по диаметру вентилятора (анон. делегат) ======");
            shop.Sort(delegate (Item a, Item b)
            {
                return a.GetFanDiameterMm().CompareTo(b.GetFanDiameterMm());
            });
            shop.ShowItems();
            Console.WriteLine();

            Console.WriteLine("====== Сортировка по уровню шума (лямбда) ======");
            shop.Sort((a, b) => a.GetNoiseLevelDb().CompareTo(b.GetNoiseLevelDb()));
            shop.ShowItems();
            Console.WriteLine();

            shop.FinishedEvent += OnSortFinished;
            Console.WriteLine("--- Запуск асинхронной сортировки по модели");
            shop.SortAsync(Shop.CompareByModel);

            Console.WriteLine("Основной поток продолжает работу: ");
            for (int i = 0; i < 15; i++)
            {
                Console.WriteLine(i);
                Thread.Sleep(150);
            }

            Console.ReadKey();
        }

        static void OnSortFinished(Shop sender)
        {
            Console.WriteLine();
            Console.WriteLine("====== Асинхронная сортировка завершена ======");
            sender.ShowItems();
        }
    }
}
