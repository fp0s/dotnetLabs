namespace lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IWarehouse warehouse = new Warehouse();
            IShop shop = new Shop();

            List<IItem> incomingItems = new()
            {
                new CoolerItem(
                    "Scythe",
                    "Mugen 6",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.88,
                    4899),

                new CoolerItem(
                    "Scythe",
                    "Kotetsu Mark 4",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.88,
                    3399),

                new CoolerItem(
                    "Scythe",
                    "MAGOROKU",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.88,
                    4399),

                new CoolerItem(
                    "Thermalright",
                    "Burst Assassin 120",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    25.6,
                    2299),

                new CoolerItem(
                    "Thermalright",
                    "AXP-90 X47 Black",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    92,
                    22.4,
                    2950),

                new CoolerItem(
                    "Thermalright",
                    "Frost Tower 140",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    140,
                    36.25,
                    6499),

                new CoolerItem(
                    "be quiet!",
                    "SHADOW ROCK 3",
                    SocketType.AM4 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    24.4,
                    7399),

                new CoolerItem(
                    "ARCTIC COOLING",
                    "Freezer 7 X CO",
                    SocketType.AM3Plus | SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 |
                    SocketType.LGA1200 | SocketType.LGA1700 | SocketType.LGA1851,
                    92,
                    26,
                    2530),

                new CoolerItem(
                    "Cooler Master",
                    "Hyper 212",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    32.8,
                    1950),

                new CoolerItem(
                    "MSI",
                    "Mag Corefrozr AA13",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    30.11,
                    1850),

                new CoolerItem(
                    "Thermaltake",
                    "Astria 600",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    26.8,
                    5710),

                new CoolerItem(
                    "MONTECH",
                    "NX400",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700 | SocketType.LGA1851,
                    120,
                    34.17,
                    1950),

                new CoolerItem(
                    "JONSBO",
                    "HX5230",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700,
                    120,
                    25.2,
                    4900),

                new CoolerItem(
                    "JONSBO",
                    "CR-3000",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700,
                    120,
                    32,
                    4960),

                new CoolerItem(
                    "JONSBO",
                    "CR 1400 Evo",
                    SocketType.AM4 | SocketType.AM5 | SocketType.LGA1151 | SocketType.LGA1151v2 | SocketType.LGA1200 | SocketType.LGA1700,
                    92,
                    33.85,
                    1510),

                new ThermalPasteItem("Arctic", "MX-4", 4.0, 8.5, 450)
            };

            foreach (IItem item in incomingItems)
            {
                warehouse.Accept(item);
            }

            Console.WriteLine("=== Склад (складской номер: товар) ===");
            foreach (IItem item in warehouse.GetItems())
            {
                Console.WriteLine("№{0,3}: {1}", warehouse.GetInventoryNumber(item), item);
            }
            Console.WriteLine();

            IList<IItem> stock = (IList<IItem>)warehouse;
            Console.WriteLine("Товаров на складе: " + stock.Count);
            Console.WriteLine("Первый товар: " + stock[0]);
            Console.WriteLine();

            foreach (IItem item in warehouse.GetItems())
            {
                shop.AddItem(item);
            }

            Console.WriteLine("=== Магазин: исходный список ===");
            shop.ShowItems();

            Console.WriteLine("=== Сортировка по производителю ===");
            shop.SortByManufacturer();
            shop.ShowItems();

            Console.WriteLine("=== Сортировка по модели ===");
            shop.SortByModel();
            shop.ShowItems();

            Console.WriteLine("=== Сортировка по цене ===");
            shop.SortByPrice();
            shop.ShowItems();

            decimal total = 0;
            foreach (IItem item in shop)
            {
                total += item.Price;
            }
            Console.WriteLine("Суммарная стоимость товаров в магазине: {0:F2} руб.", total);
            Console.WriteLine();

            IItem original = stock[0];
            IItem copy = (IItem)((ICloneable)original).Clone();
            Console.WriteLine("Копия — другой объект: " + !ReferenceEquals(original, copy));
            Console.WriteLine("Копия описывается так же: " + (original.ToString() == copy.ToString()));

            IComparable first = (IComparable)stock[0];
            Console.WriteLine("Сравнение по цене (1-й и 2-й товар): " + first.CompareTo(stock[1]));
            Console.WriteLine();

            Console.ReadKey();
        }
    }
}
